// SPDX-FileCopyrightText: 2026 motoki317
// SPDX-License-Identifier: MPL-2.0

using System;
using System.Linq;
using com.github.hkrn.nve.editor;
using com.github.hkrn.nve.editor.ui;
using com.github.hkrn.nve.runtime;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace com.github.hkrn.nve.tests
{
    internal sealed class PerfectSyncTest
    {
        private GameObject _root;
        private NdmfVrmExporterComponent _component;
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject();
            _component = _root.AddComponent<NdmfVrmExporterComponent>();
            _folder = "Assets/PerfectSyncTest-" + Guid.NewGuid().ToString("N");
        }

        private SkinnedMeshRenderer Mesh(string name, params string[] shapes)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform);
            return Mesh(go, shapes);
        }

        private static SkinnedMeshRenderer Mesh(GameObject go, params string[] shapes)
        {
            var renderer = go.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh = new Mesh();
            foreach (var shape in shapes)
            {
                renderer.sharedMesh.AddBlendShapeFrame(shape, 100, Array.Empty<Vector3>(), null, null);
            }

            return renderer;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var renderer in _root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Object.DestroyImmediate(renderer.sharedMesh);
            }

            Object.DestroyImmediate(_root);
            AssetDatabase.DeleteAsset(_folder);
        }

        [Test]
        public void PlanIgnoresRootRenderer()
        {
            Mesh(_root, "JawOpen", "TongueOut");
            var body = Mesh("Body", "JawOpen");
            var rows = PerfectSync.Plan(_component).ToDictionary(r => r.Channel);
            Assert.That(rows["JawOpen"].Status, Is.EqualTo(PerfectSync.State.Matched));
            Assert.That(rows["JawOpen"].Renderer, Is.EqualTo(body));
            Assert.That(rows["TongueOut"].Status, Is.EqualTo(PerfectSync.State.NotFound));
        }

        [Test]
        public void Plan()
        {
            Mesh("Body", "eyeBLINKLeft", "EyeClosedLeft", "EyeClosedRight", "JawOpen", "NoseSneer", "NoseSneerLeft", "MouthPress", "MouthLeft");
            Mesh("Hidden", "jawOPEN", "TongueOut").gameObject.SetActive(false);
            _component.expressionCustomBlendShapes.Add(new VrmExpressionProperty { blendShapeName = "MouthPressRight" });
            _component.expressionCustomBlendShapes.Add(new VrmExpressionProperty { expressionName = "blendShape.MOUTHLEFT" });
            var rows = PerfectSync.Plan(_component).ToDictionary(r => r.Channel);
            Assert.That(rows.Count, Is.EqualTo(52));
            Assert.That(rows["EyeBlinkLeft"].Shape, Is.EqualTo("eyeBLINKLeft"));
            Assert.That(rows["EyeBlinkRight"].Shape, Is.EqualTo("EyeClosedRight"));
            Assert.That(rows["JawOpen"].Status, Is.EqualTo(PerfectSync.State.Ambiguous));
            Assert.That(rows["TongueOut"].Status, Is.EqualTo(PerfectSync.State.Inactive));
            Assert.That(rows["TongueOut"].Selected, Is.False);
            Assert.That(rows["JawLeft"].Status, Is.EqualTo(PerfectSync.State.NotFound));
            Assert.That(rows["MouthLeft"].Status, Is.EqualTo(PerfectSync.State.Matched));
            Assert.That(rows["MouthPressRight"].Status, Is.EqualTo(PerfectSync.State.AlreadySet));
            Assert.That(rows["MouthPressLeft"].Selected, Is.False);
            Assert.That(rows["NoseSneerRight"].Selected, Is.False);
        }

        [Test]
        public void FailedClipCreationLeavesNoEntriesOrClips()
        {
            Mesh("Body", "JawOpen", "MouthPress");
            var missing = Mesh("Nose", "NoseSneer");
            var rows = PerfectSync.Plan(_component);
            Object.DestroyImmediate(missing.sharedMesh);
            Object.DestroyImmediate(missing);

            var error = Assert.Throws<InvalidOperationException>(() => PerfectSync.Apply(_component, rows, _folder));
            Assert.That(error.Message, Does.Contain(_folder));
            Assert.That(_component.expressionCustomBlendShapes, Is.Empty);
            Assert.That(AssetDatabase.FindAssets("t:AnimationClip", new[] { _folder }), Is.Empty);
        }

        [TestCase(PerfectSync.State.AlreadySet, "already set")]
        [TestCase(PerfectSync.State.NotFound, "not found")]
        [TestCase(PerfectSync.State.Inactive, "on an inactive mesh")]
        [TestCase(PerfectSync.State.Ambiguous, "on multiple meshes")]
        public void UnmatchedStatusLabel(PerfectSync.State status, string label)
        {
            Assert.That(PerfectSyncWindow.StatusLabel(status), Is.EqualTo(label));
        }

        [Test, SetCulture("fr-FR")]
        public void WeightLabels()
        {
            Mesh("Body", "JawOpen", "MouthPress");
            var rows = PerfectSync.Plan(_component).ToDictionary(r => r.Channel);
            Assert.That(rows["JawOpen"].WeightLabel, Is.EqualTo("100%"));
            Assert.That(rows["MouthPressLeft"].WeightLabel, Is.EqualTo("50%"));
        }

        [Test]
        public void Apply()
        {
            var renderer = Mesh("Body", "EyeClosedLeft", "MouthPress", "TongueOut");
            var rows = PerfectSync.Plan(_component);
            rows.Single(r => r.Channel == "TongueOut").Selected = false;
            PerfectSync.Apply(_component, rows, _folder);
            var entries = _component.expressionCustomBlendShapes;
            Assert.That(entries.Count, Is.EqualTo(3));
            Assert.That(entries[0].skinnedMeshRenderer, Is.EqualTo(renderer));
            Assert.That(entries[0].blendShapeName, Is.EqualTo("EyeClosedLeft"));
            var clip = entries[1].blendShapeAnimationClip;
            Assert.That(AssetDatabase.GetAssetPath(clip), Is.EqualTo(_folder + "/MouthPress 50%.anim"));
            Assert.That(entries[2].blendShapeAnimationClip, Is.EqualTo(clip));
            var binding = AnimationUtility.GetCurveBindings(clip).Single();
            Assert.That(binding.path, Is.EqualTo("Body"));
            Assert.That(binding.propertyName, Is.EqualTo("blendShape.MouthPress"));
            Assert.That(AnimationUtility.GetEditorCurve(clip, binding).Evaluate(0), Is.EqualTo(50));
            Assert.That(PerfectSync.Plan(_component).Where(r => r.Selected).Select(r => r.Channel), Is.EqualTo(new[] { "TongueOut" }));
            Assert.That(_component.expressionPresetBlinkLeftBlendShape.IsValid, Is.False);
            var clipPath = AssetDatabase.GetAssetPath(clip);
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            Assert.That(_component.expressionCustomBlendShapes, Is.Empty);
            Assert.That(AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath), Is.EqualTo(clip));
        }
    }
}
