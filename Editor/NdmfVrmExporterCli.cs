// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

#nullable enable

using System;
using System.IO;
using nadena.dev.ndmf;
using nadena.dev.ndmf.platform;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Editor.Authoring;
using Unity.Pipeline.Models;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn
{
    internal class NdmfVrmExporterCli
    {
        [CliGroupCommand("com.github.hkrn.ndmf-vrm-exporter", "Export an avatar to VRM in current scene", MainThreadRequired = true,
            Effect = CommandEffect.Destructive)]
        internal static ExitCode Export(CommandContext context,
            [CliArg("name", "name to export an avatar")] string avatarName,
            [CliArg("directory", "directory to export an avatar")] string directory)
        {
            var platform = NdmfVrmExporterPlatform.Instance;
            GameObject? originAvatarRoot = null;
            foreach (var item in UnityEngine.Object.FindObjectsByType<NdmfVrmExporterComponent>(
                         FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(avatarName) && !item.gameObject.name.Equals(avatarName))
                {
                    continue;
                }

                if (!originAvatarRoot)
                {
                    originAvatarRoot = item.gameObject;
                    context.Log.Info($"Exporting avatar will be {originAvatarRoot.name}");
                }
                else
                {
                    context.Log.Warning($"Duplicated avatar {item.gameObject.name} will be ignored");
                }
            }

            if (!originAvatarRoot)
            {
                context.Log.Error($"Exporting avatar is not found");
                return ExitCode.NotFound;
            }

            GameObject? avatarRoot = null;
            try
            {
                avatarRoot = UnityEngine.Object.Instantiate(originAvatarRoot);
                avatarRoot.name = avatarRoot.name[..^"(clone)".Length];
                using var scope = new AmbientPlatform.Scope(platform);
                using var scope2 = new OverrideTemporaryDirectoryScope(null);
                var buildContext = AvatarProcessor.ProcessAvatar(avatarRoot, platform);
                var component = avatarRoot.GetComponent<NdmfVrmExporterComponent>();
                var exportPath = GetExportPath(avatarRoot, directory);
                var outputDirectory = Path.GetDirectoryName(exportPath) ?? string.Empty;
                var outputFileNameWithoutExtension = Path.GetFileNameWithoutExtension(exportPath) ?? string.Empty;
                var baseOutputPath = Path.Join(outputDirectory, outputFileNameWithoutExtension);
                var workingDirectoryPath =
                    AssetPathUtils.GetBasePath(avatarRoot, FileUtil.GetUniqueTempPathInProject());
                NdmfVrmExporterPlugin.ExportVrmFile(component, buildContext, baseOutputPath,
                    workingDirectoryPath);
                context.Result.Write(new AuthoringResult
                {
                    AssetPath = exportPath,
                    Type = nameof(GameObject)
                });
                return ExitCode.Success;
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
                }
            }
        }

        private static string GetExportPath(GameObject avatarRoot, string directory)
        {
            var filename = $"{avatarRoot.name}.vrm";
            if (!string.IsNullOrEmpty(directory))
            {
                return string.Join('/', ProjectPaths.AuthoringRoot, directory, filename);
            }
            return string.Join('/', ProjectPaths.AuthoringRoot, "NDMF VRM Exporter",
                SceneManager.GetActiveScene().name, filename);
        }
    }
}
