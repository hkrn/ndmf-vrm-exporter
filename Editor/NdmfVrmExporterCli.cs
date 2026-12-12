// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

#if NVE_HAS_UNITY_PIPELINE
#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using com.github.hkrn.nve.runtime;
using nadena.dev.ndmf;
using nadena.dev.ndmf.platform;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Editor.Authoring;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.editor
{
    // ReSharper disable once UnusedType.Global
    internal class NdmfVrmExporterCli
    {
        // ReSharper disable once UnusedMember.Global
        [CliGroupCommand("ndmf.vrm_exporter", "Export the avatar as VRM file in current scene",
            MainThreadRequired = true,
            Effect = CommandEffect.Destructive)]
        internal static ExitCode Export(CommandContext context,
            [CliArg("name", "Name to export the avatar")]
            string avatarName,
            [CliArg("directory", "Directory path from `ProjectPaths.AuthoringRoot` to export the avatar")]
            string directoryPath)
        {
            var originAvatarRoot = FindAvatarRoot(context, avatarName);
            if (!originAvatarRoot)
            {
                context.Log.Error("Exporting avatar is not found");
                return ExitCode.NotFound;
            }

            GameObject? avatarRoot = null;
            try
            {
                avatarRoot = UnityEngine.Object.Instantiate(originAvatarRoot);
                avatarRoot.name = avatarRoot.name[..^"(clone)".Length];
                var exportPath = GetExportVrmFilePath(avatarRoot, directoryPath);
                ExportVrmFile(avatarRoot, exportPath, context);
                var exportAsset = LoadExportedAsset(context, exportPath);
                context.Result.Write(ObjectResolver.Describe(exportAsset));
                return ExitCode.Success;
            }
            catch (NdmfVrmExporterPlugin.ValidationException e)
            {
                context.Log.Error(e.ToString());
                return ExitCode.InvalidUsage;
            }
            catch (Exception e)
            {
                context.Log.Error(e.ToString());
                return ExitCode.Failed;
            }
            finally
            {
                if (avatarRoot)
                {
                    UnityEngine.Object.DestroyImmediate(avatarRoot);
                    // ReSharper disable once RedundantAssignment
                    avatarRoot = null;
                }
            }
        }

        // ReSharper disable once UnusedMember.Global
        [CliGroupCommand("ndmf.vrm_exporter", "Writes glTF JSON only from exporting avatar in current scene",
            MainThreadRequired = true,
            Effect = CommandEffect.Idempotent)]
        internal static ExitCode ExportJson(CommandContext context,
            [CliArg("name", "Name to export the avatar")]
            string avatarName)
        {
            var originAvatarRoot = FindAvatarRoot(context, avatarName);
            if (!originAvatarRoot)
            {
                context.Log.Error("Exporting avatar is not found");
                return ExitCode.NotFound;
            }

            GameObject? avatarRoot = null;
            try
            {
                var logger = new PipelineLogger(context.Log);
                var platform = new NdmfVrmExporterPlatform(logger);
                avatarRoot = UnityEngine.Object.Instantiate(originAvatarRoot);
                avatarRoot.name = avatarRoot.name[..^"(clone)".Length];
                platform.SkipExportingVrmFile = true;
                using var scope = new OverrideTemporaryDirectoryScope(null);
                var buildContext = AvatarProcessor.ProcessAvatar(avatarRoot, platform);
                var ro = buildContext.AvatarRootObject;
                var variants = buildContext.GetState<List<NdmfVrmExporter.MaterialVariant>>().AsReadOnly();
                using var stream = new MemoryStream();
                using var exporter = new NdmfVrmExporter(ro, buildContext.AssetSaver, variants, logger);
                var json = exporter.Export(stream);
                context.Std.Out.Write(json);
                return ExitCode.Success;
            }
            catch (NdmfVrmExporterPlugin.ValidationException e)
            {
                context.Log.Error(e.ToString());
                return ExitCode.InvalidUsage;
            }
            catch (Exception e)
            {
                context.Log.Error(e.ToString());
                return ExitCode.Failed;
            }
            finally
            {
                if (avatarRoot)
                {
                    UnityEngine.Object.DestroyImmediate(avatarRoot);
                    // ReSharper disable once RedundantAssignment
                    avatarRoot = null;
                }
            }
        }

        // ReSharper disable once UnusedMember.Global
        [CliGroupCommand("ndmf.vrm_exporter", "Export all animation clips as its VRMA files",
            MainThreadRequired = true,
            Effect = CommandEffect.Destructive)]
        internal static ExitCode ExportAllAnimations(CommandContext context,
            [CliArg("name", "Name to export the avatar")]
            string avatarName,
            [CliArg("directory", "Directory path from `ProjectPaths.AuthoringRoot` to export the avatar")]
            string directoryPath)
        {
            var originAvatarRoot = FindAvatarRoot(context, avatarName);
            if (!originAvatarRoot)
            {
                context.Log.Error("Exporting avatar is not found");
                return ExitCode.NotFound;
            }

            GameObject? avatarRoot = null;
            try
            {
                var logger = new PipelineLogger(context.Log);
                var platform = new NdmfVrmExporterPlatform(logger);
                avatarRoot = UnityEngine.Object.Instantiate(originAvatarRoot);
                avatarRoot.name = avatarRoot.name[..^"(clone)".Length];
                platform.SkipExportingVrmFile = true;
                using var scope = new OverrideTemporaryDirectoryScope(null);
                var buildContext = AvatarProcessor.ProcessAvatar(avatarRoot, platform);
                var component = avatarRoot.GetComponent<NdmfVrmExporterComponent>();
                var outputDirectoryPath = GetExportVrmAnimationDirectory(avatarRoot, directoryPath);
                Directory.CreateDirectory(outputDirectoryPath);
                var numProceededAnimationClips = 0;
                var numTotalAnimationClips = component.humanoidAnimations.Count;
                foreach (var animation in component.humanoidAnimations)
                {
                    if (!animation)
                    {
                        numProceededAnimationClips++;
                        logger.Debug("The animation is null and will be skipped");
                        continue;
                    }

                    if (!animation.humanMotion)
                    {
                        numProceededAnimationClips++;
                        logger.Warning(
                            $"The animation clip {animation.name} is not human motion and will be skipped");
                        continue;
                    }

                    AnimationExporter.Export(buildContext.AvatarRootObject, animation, outputDirectoryPath);
                    var exportPath = $"{outputDirectoryPath}/{animation.name}.vrma";
                    var exportAsset = LoadExportedAsset(context, exportPath);
                    context.Result.WriteRecord(ObjectResolver.Describe(exportAsset));
                    numProceededAnimationClips++;
                    logger.Info(
                        $"The animation clip {animation.name} is exported as {exportPath} ({numProceededAnimationClips}/{numTotalAnimationClips})");
                    context.CancellationToken.ThrowIfCancellationRequested();
                }

                logger.Info($"{numTotalAnimationClips} animations has been exported");
                return ExitCode.Success;
            }
            catch (NdmfVrmExporterPlugin.ValidationException e)
            {
                context.Log.Error(e.ToString());
                return ExitCode.InvalidUsage;
            }
            catch (Exception e)
            {
                context.Log.Error(e.ToString());
                return ExitCode.Failed;
            }
            finally
            {
                if (avatarRoot)
                {
                    UnityEngine.Object.DestroyImmediate(avatarRoot);
                    // ReSharper disable once RedundantAssignment
                    avatarRoot = null;
                }
            }
        }

        // ReSharper disable once UnusedMember.Global
        [CliGroupCommand("ndmf.vrm_exporter", "Set VRM preview option with UniVRM",
            MainThreadRequired = true,
            Effect = CommandEffect.Idempotent)]
        internal static ExitCode SetPreview(CommandContext context,
            [CliArg("enabled", "value to be enabled to preview", Required = true)]
            bool enabled)
        {
#if NVE_HAS_UNIVRM
            VrmPreview.EnableNode.IsEnabled.Value = enabled;
            context.Log.Info($"VRM preview is {(enabled ? "enabled" : "disabled")}");
            return ExitCode.Success;
#else
            context.Log.Error("UniVRM >= 0.131.0 is required to call `set-preview` properly");
            return ExitCode.Failed;
#endif // NVE_HAS_UNIVRM
        }

        private static GameObject? FindAvatarRoot(CommandContext context, string avatarName)
        {
            GameObject? avatarRoot = null;
            foreach (var item in UnityEngine.Object.FindObjectsByType<NdmfVrmExporterComponent>(
                         FindObjectsSortMode.None))
            {
                if (!item.gameObject.activeInHierarchy ||
                    (!string.IsNullOrEmpty(avatarName) && !item.gameObject.name.Equals(avatarName)))
                {
                    context.Log.Debug($"Found avatar {item.gameObject.name} will be skipped due to inactive or not matched");
                    continue;
                }

                if (!avatarRoot)
                {
                    avatarRoot = item.gameObject;
                    context.Log.Info($"Exporting avatar will be {avatarRoot.name}");
                }
                else if (avatarRoot)
                {
                    context.Log.Warning($"Duplicated avatar {item.gameObject.name} will be ignored");
                }
            }

            return avatarRoot;
        }

        private static void ExportVrmFile(GameObject avatarRoot, string exportPath, CommandContext context)
        {
            var platform = new NdmfVrmExporterPlatform(new PipelineLogger(context.Log));
            using var scope = new AmbientPlatform.Scope(platform);
            using var scope2 = new OverrideTemporaryDirectoryScope(null);
            var buildContext = AvatarProcessor.ProcessAvatar(avatarRoot, platform);
            var component = avatarRoot.GetComponent<NdmfVrmExporterComponent>();
            var outputDirectory = Path.GetDirectoryName(exportPath) ?? string.Empty;
            var outputFileNameWithoutExtension = Path.GetFileNameWithoutExtension(exportPath) ?? string.Empty;
            var baseOutputPath = Path.Join(outputDirectory, outputFileNameWithoutExtension);
            var workingDirectoryPath =
                AssetPathUtils.GetBasePath(avatarRoot, FileUtil.GetUniqueTempPathInProject());
            Directory.CreateDirectory(outputDirectory);
            NdmfVrmExporterPlugin.ExportVrmFile(component, buildContext, baseOutputPath,
                workingDirectoryPath);
        }

        private static string GetExportVrmFilePath(GameObject avatarRoot, string directoryPath)
        {
            var filename = $"{avatarRoot.name}.vrm";
            if (!string.IsNullOrEmpty(directoryPath))
            {
                return string.Join('/', ProjectPaths.AuthoringRoot, directoryPath, filename);
            }

            return string.Join('/', ProjectPaths.AuthoringRoot, "NDMF VRM Exporter", "CliArtifacts",
                SceneManager.GetActiveScene().name, avatarRoot.name, filename);
        }

        private static string GetExportVrmAnimationDirectory(GameObject avatarRoot, string directoryPath)
        {
            if (!string.IsNullOrEmpty(directoryPath))
            {
                return string.Join('/', ProjectPaths.AuthoringRoot, directoryPath);
            }

            return string.Join('/', ProjectPaths.AuthoringRoot, "NDMF VRM Exporter", "CliArtifacts",
                SceneManager.GetActiveScene().name, avatarRoot.name, "Animations");
        }

        private static GameObject LoadExportedAsset(CommandContext context, string exportPath)
        {
            const ImportAssetOptions options = ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport;
            AssetDatabase.ImportAsset(exportPath, options);
            var exportAsset = AssetDatabase.LoadMainAssetAtPath(exportPath);
            if (!exportAsset)
            {
                context.Log.Warning("Cannot import asset and will retry again...");
                AssetDatabase.ImportAsset(exportPath, options);
                exportAsset = AssetDatabase.LoadMainAssetAtPath(exportPath);
            }

            return exportAsset
                ? (GameObject)exportAsset
                : throw new UnityException("Cannot import asset");
        }

    }
}
#endif // NVE_HAS_UNITY_PIPELINE
