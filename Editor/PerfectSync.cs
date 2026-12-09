// SPDX-FileCopyrightText: 2026 motoki317
// SPDX-License-Identifier: MPL-2.0

#if NVE_HAS_NDMF
#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using com.github.hkrn.nve.runtime;
using UnityEditor;
using UnityEngine;
using ShapeLookup = System.Linq.ILookup<string, (UnityEngine.SkinnedMeshRenderer Renderer, string Shape)>;

namespace com.github.hkrn.nve.editor
{
    internal static class PerfectSync
    {
        private static readonly StringComparer Names = StringComparer.OrdinalIgnoreCase;
        private static readonly string[] Channels =
        {
            "EyeBlinkLeft",
            "EyeBlinkRight",
            "EyeLookDownLeft",
            "EyeLookDownRight",
            "EyeLookInLeft",
            "EyeLookInRight",
            "EyeLookOutLeft",
            "EyeLookOutRight",
            "EyeLookUpLeft",
            "EyeLookUpRight",
            "EyeSquintLeft",
            "EyeSquintRight",
            "EyeWideLeft",
            "EyeWideRight",
            "JawForward",
            "JawLeft",
            "JawRight",
            "JawOpen",
            "MouthClose",
            "MouthFunnel",
            "MouthPucker",
            "MouthLeft",
            "MouthRight",
            "MouthSmileLeft",
            "MouthSmileRight",
            "MouthFrownLeft",
            "MouthFrownRight",
            "MouthDimpleLeft",
            "MouthDimpleRight",
            "MouthStretchLeft",
            "MouthStretchRight",
            "MouthRollLower",
            "MouthRollUpper",
            "MouthShrugLower",
            "MouthShrugUpper",
            "MouthPressLeft",
            "MouthPressRight",
            "MouthLowerDownLeft",
            "MouthLowerDownRight",
            "MouthUpperUpLeft",
            "MouthUpperUpRight",
            "BrowDownLeft",
            "BrowDownRight",
            "BrowInnerUp",
            "BrowOuterUpLeft",
            "BrowOuterUpRight",
            "CheekPuff",
            "CheekSquintLeft",
            "CheekSquintRight",
            "NoseSneerLeft",
            "NoseSneerRight",
            "TongueOut",
        };

        private static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>
        {
            ["EyeBlinkLeft"] = "EyeClosedLeft",
            ["EyeBlinkRight"] = "EyeClosedRight",
            ["MouthClose"] = "MouthClosed",
            ["MouthFunnel"] = "LipFunnel",
            ["MouthPucker"] = "LipPucker",
            ["MouthRollUpper"] = "LipSuckUpper",
            ["MouthRollLower"] = "LipSuckLower",
            ["MouthShrugUpper"] = "MouthRaiserUpper",
            ["MouthShrugLower"] = "MouthRaiserLower"
        };

        internal enum State
        {
            Matched,
            AlreadySet,
            NotFound,
            Inactive,
            Ambiguous
        }

        internal sealed class Row
        {
            internal readonly string Channel;
            internal readonly State Status;
            internal readonly SkinnedMeshRenderer? Renderer;
            internal readonly string? Shape;
            internal readonly float Weight;
            internal string WeightLabel => Weight.ToString("0%", CultureInfo.InvariantCulture);
            internal bool RequiresClip => Weight < 1;
            internal bool Selected;

            internal Row(string channel, State status, SkinnedMeshRenderer? renderer = null, string? shape = null, float weight = 0)
            {
                Channel = channel;
                Status = status;
                Renderer = renderer;
                Shape = shape;
                Weight = weight;
                Selected = status == State.Matched;
            }
        }

        internal static Row[] Plan(NdmfVrmExporterComponent component)
        {
            var shapes = FindBlendShapes(component).ToLookup(target => target.Shape, Names);
            var reserved = CollectReservedNames(component);
            var rows = Channels.ToDictionary(channel => channel, channel => MatchChannel(channel, shapes, reserved));

            SplitCombinedShape("MouthPress", shapes, rows);
            SplitCombinedShape("NoseSneer", shapes, rows);
            return Channels.Select(channel => rows[channel]).ToArray();
        }

        private static IEnumerable<(SkinnedMeshRenderer Renderer, string Shape)> FindBlendShapes(NdmfVrmExporterComponent component)
        {
            foreach (var renderer in component.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = renderer.sharedMesh;
                if (renderer.gameObject == component.gameObject || !mesh)
                {
                    continue;
                }

                for (var i = 0; i < mesh.blendShapeCount; i++)
                {
                    yield return (renderer, mesh.GetBlendShapeName(i));
                }
            }
        }

        private static HashSet<string> CollectReservedNames(NdmfVrmExporterComponent component)
        {
            var reserved = new HashSet<string>(Names);
            foreach (var entry in component.expressionCustomBlendShapes)
            {
                if (entry.IsValid || !string.IsNullOrEmpty(entry.expressionName))
                {
                    reserved.Add(entry.CanonicalExpressionName);
                }
            }

            return reserved;
        }

        private static Row MatchChannel(string channel, ShapeLookup shapes, HashSet<string> reserved)
        {
            if (reserved.Contains(channel))
            {
                return new Row(channel, State.AlreadySet);
            }

            var exact = MatchShape(channel, channel, 1, shapes);
            if (exact.Status == State.Matched || !Aliases.TryGetValue(channel, out var alias))
            {
                return exact;
            }

            var alternative = MatchShape(channel, alias, 1, shapes);
            return alternative.Status == State.NotFound ? exact : alternative;
        }

        private static Row MatchShape(string channel, string name, float weight, ShapeLookup shapes)
        {
            var candidates = shapes[name].ToArray();
            if (candidates.Length == 0)
            {
                return new Row(channel, State.NotFound);
            }

            if (candidates.Length > 1)
            {
                return new Row(channel, State.Ambiguous, shape: name);
            }

            var (renderer, shape) = candidates[0];
            return renderer.gameObject.activeInHierarchy
                ? new Row(channel, State.Matched, renderer, shape, weight)
                : new Row(channel, State.Inactive, shape: shape);
        }

        private static void SplitCombinedShape(string name, ShapeLookup shapes, Dictionary<string, Row> rows)
        {
            var sides = new[] { name + "Left", name + "Right" };
            if (sides.Any(side => rows[side].Status is State.Matched or State.AlreadySet))
            {
                return;
            }

            foreach (var side in sides)
            {
                var combined = MatchShape(side, name, 0.5f, shapes);
                if (combined.Status != State.NotFound)
                {
                    rows[side] = combined;
                }
            }
        }

        internal static void Apply(NdmfVrmExporterComponent component, IEnumerable<Row> rows, string clipFolder)
        {
            var selected = rows.Where(row => row.Selected).ToArray();
            var clips = PrepareClips(component, selected, clipFolder);

            using var serialized = new SerializedObject(component);
            var entries = serialized.FindProperty(nameof(component.expressionCustomBlendShapes));
            foreach (var row in selected)
            {
                entries.GetArrayElementAtIndex(entries.arraySize++).boxedValue = CreateEntry(row, clips);
            }

            serialized.ApplyModifiedProperties();
        }

        private static Dictionary<string, AnimationClip> PrepareClips(NdmfVrmExporterComponent component, Row[] selected,
            string clipFolder)
        {
            var clips = new Dictionary<string, AnimationClip>();
            try
            {
                foreach (var row in selected.Where(row => row.RequiresClip))
                {
                    if (clips.ContainsKey(row.Shape!))
                    {
                        continue;
                    }

                    EnsureClipFolder(clipFolder);
                    clips.Add(row.Shape!, CreateClip(component, row, clipFolder));
                }
            }
            catch (Exception ex)
            {
                foreach (var clip in clips.Values)
                {
                    AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(clip));
                }

                var message = Translator._("component.expression.perfect-sync.clip-error");
                throw new InvalidOperationException(string.Format(message, clipFolder), ex);
            }

            return clips;
        }

        private static VrmExpressionProperty CreateEntry(Row row, Dictionary<string, AnimationClip> clips)
        {
            var entry = new VrmExpressionProperty { expressionName = row.Channel };
            if (!row.RequiresClip)
            {
                entry.skinnedMeshRenderer = row.Renderer;
                entry.blendShapeName = row.Shape;
                return entry;
            }

            entry.baseType = VrmExpressionProperty.BaseType.AnimationClip;
            entry.blendShapeAnimationClip = clips[row.Shape!];
            return entry;
        }

        private static void EnsureClipFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            if (File.Exists(folder))
            {
                throw new IOException(folder);
            }

            var guid = AssetDatabase.CreateFolder(Path.GetDirectoryName(folder), Path.GetFileName(folder));
            if (AssetDatabase.GUIDToAssetPath(guid) != folder)
            {
                throw new IOException(folder);
            }
        }

        private static AnimationClip CreateClip(NdmfVrmExporterComponent component, Row row, string folder)
        {
            var path = AnimationUtility.CalculateTransformPath(row.Renderer!.transform, component.transform);
            var binding = EditorCurveBinding.FloatCurve(path, typeof(SkinnedMeshRenderer),
                VrmExpressionProperty.BlendShapeNamePrefix + row.Shape);
            var clip = new AnimationClip();
            AnimationUtility.SetEditorCurve(clip, binding, new AnimationCurve(new Keyframe(0, 100 * row.Weight)));

            var assetPath = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{row.Shape} {row.WeightLabel}.anim");
            AssetDatabase.CreateAsset(clip, assetPath);
            if (!AssetDatabase.Contains(clip))
            {
                throw new IOException(assetPath);
            }

            return clip;
        }
    }
}
#endif
