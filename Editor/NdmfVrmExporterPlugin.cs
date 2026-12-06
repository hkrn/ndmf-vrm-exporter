// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using com.github.hkrn.nve.runtime;
using nadena.dev.ndmf;
using UnityEditor;
using UnityEngine;
using ILogger = com.github.hkrn.nve.runtime.ILogger;

#if NVE_HAS_MODULAR_AVATAR
using nadena.dev.modular_avatar.core;
#endif // NVE_HAS_MODULAR_AVATAR

#if NVE_HAS_AVATAR_OPTIMIZER
using Anatawa12.AvatarOptimizer.API;
using nadena.dev.ndmf.platform;
#endif // NVE_HAS_AVATAR_OPTIMIZER

#if NVE_HAS_LILYCAL_INVENTORY
using System.Reflection;
using jp.lilxyzw.lilycalinventory.runtime;
#endif // NVE_HAS_LILYCAL_INVENTORY

#if !NET5_0_OR_GREATER
namespace System.Runtime.CompilerServices
{
    internal sealed class IsExternalInit
    {
    }
}
#endif
/* NET5_0_OR_GREATER */

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.editor
{
    internal sealed class NdmfVrmExporterPlugin : Plugin<NdmfVrmExporterPlugin>
    {
        public override string QualifiedName => PackageJson.Name;

        public override string DisplayName => "NDMF VRM Exporter";

        protected override void Configure()
        {
            var platforms = new[]
            {
                WellKnownPlatforms.VRChatAvatar30,
                QualifiedName
            };
            InPhase(BuildPhase.Transforming).OnPlatforms(platforms, seq =>
            {
                seq.BeforePlugin("jp.lilxyzw.lilycalinventory")
                    .Run("Retrieve all LI CostumeChanger components to be converted to KHR_materials_variants",
                        RetrieveAllLiCostumeChangerComponentsPass)
                    .Then
                    .BeforePlugin("nadena.dev.modular-avatar")
                    .Run("Retrieve all MA reactive components to be converted to KHR_materials_variants",
                        RetrieveAllModularAvatarReactiveComponentsPass);
#if NVE_HAS_UNIVRM
                seq.Run("VRM Preview", _ => { }).PreviewingWith(new VrmPreview());
#endif // NVE_HAS_UNIVRM
            });
            InPhase(BuildPhase.Optimizing).OnPlatforms(platforms, seq =>
            {
                seq.AfterPlugin("com.anatawa12.avatar-optimizer")
                    .AfterPlugin("nadena.dev.modular-avatar")
                    .AfterPlugin("net.rs64.tex-trans-tool")
                    .Run("Export VRM 1.0 file with NDMF VRM Exporter", ExportVrmFilePass);
            });
        }

        private static void ExportVrmFilePass(BuildContext buildContext)
        {
            var logger = GetLogger(buildContext);
            var avatarRootObject = buildContext.AvatarRootObject;
            if (!avatarRootObject.TryGetComponent<NdmfVrmExporterComponent>(out var component))
            {
                logger.Warning(Translator._("component.runtime.error.validation.not-attached"));
                return;
            }

            if (!component.enabled && buildContext.PlatformProvider.QualifiedName != NdmfVrmExporterPlatform.Instance.QualifiedName)
            {
                logger.Warning(Translator._("component.runtime.error.validation.not-enabled"));
                return;
            }

            var basePath = AssetPathUtils.GetOutputPath(avatarRootObject);
            Directory.CreateDirectory(basePath);
            try
            {
                ExportVrmFile(component, buildContext, basePath, basePath);
            }
            catch (ValidationException e)
            {
                if (e.Extras != null)
                {
                    ErrorReport.ReportError(Translator.Instance, ErrorSeverity.NonFatal,
                        e.Key, e.Extras);
                }
                else
                {
                    logger.Info(e.Message);
                }
            }
        }

        private static void RetrieveAllModularAvatarReactiveComponentsPass(BuildContext buildContext)
        {
#if NVE_HAS_MODULAR_AVATAR
            var logger = GetLogger(buildContext);
            if (buildContext.AvatarRootObject.TryGetComponent<NdmfVrmExporterComponent>(
                    out var ndmfVrmExporterComponent) &&
                !ndmfVrmExporterComponent.enableKhrMaterialsVariants)
            {
                logger.Info("KHR_materials_variants will not be exported due to be disabled in VRM Exporter Description");
                return;
            }

            var variants = new List<NdmfVrmExporter.MaterialVariant>();
            var installers = buildContext.AvatarRootObject.GetComponentsInChildren<ModularAvatarMenuInstaller>();
            foreach (var installer in installers)
            {
                if (!installer.enabled || !installer.TryGetComponent<ModularAvatarMenuItem>(out var menuItem))
                {
                    logger.Info($"MA menu installer {installer.name} is not enabled or MA menu item is not attached");
                    continue;
                }

                if (!menuItem.enabled)
                {
                    logger.Info($"MA menu item {menuItem.name} is not enabled");
                    continue;
                }

                if (menuItem.PortableControl.Type == PortableControlType.SubMenu)
                {
                    var name = menuItem.name;
                    foreach (Transform child in menuItem.transform)
                    {
                        if (child.TryGetComponent<ModularAvatarMaterialSwap>(out var materialSwap))
                        {
                            MapMaterialSwapToVariants(buildContext, materialSwap, name, ref variants);
                        }
                        else if (child.TryGetComponent<ModularAvatarMaterialSetter>(out var materialSetter))
                        {
                            MapMaterialSetterToVariants(materialSetter, name, ref variants, logger);
                        }
                    }
                }
                else if (menuItem.TryGetComponent<ModularAvatarMaterialSwap>(out var materialSwap))
                {
                    MapMaterialSwapToVariants(buildContext, materialSwap, null, ref variants);
                }
                else if (menuItem.TryGetComponent<ModularAvatarMaterialSetter>(out var materialSetter))
                {
                    MapMaterialSetterToVariants(materialSetter, null, ref variants, logger);
                }
            }

            buildContext.GetState<List<NdmfVrmExporter.MaterialVariant>>().AddRange(variants);
        }

        private static void MapMaterialSwapToVariants(BuildContext buildContext, ModularAvatarMaterialSwap materialSwap,
            string? name,
            ref List<NdmfVrmExporter.MaterialVariant> variants)
        {
            var reference = materialSwap.Root.Get(materialSwap);
            var renderers = (reference ?? buildContext.AvatarRootObject).GetComponentsInChildren<Renderer>();
            var sourceMappings = renderers.ToDictionary(renderer => renderer, renderer => renderer.sharedMaterials);
            var mappings = new Dictionary<Renderer, Material[]>();
            var variantName = materialSwap.gameObject.name;
            if (materialSwap.gameObject.TryGetComponent<ModularAvatarMenuItem>(out var menuItem))
            {
                variantName = menuItem.name;
            }

            foreach (var swap in materialSwap.Swaps)
            {
                var swapFrom = ObjectRegistry.GetReference(swap.From);
                foreach (var (sourceRenderer, sourceMaterials) in sourceMappings)
                {
                    var materialIndex = 0;
                    foreach (var sourceMaterial in sourceMaterials)
                    {
                        var sourceMaterialReference = ObjectRegistry.GetReference(sourceMaterial);
                        if (swapFrom?.Object == sourceMaterialReference?.Object)
                        {
                            if (mappings.TryGetValue(sourceRenderer, out var materials))
                            {
                                materials[materialIndex] = swap.To;
                            }
                            else
                            {
                                var newMaterials = new Material[sourceMaterials.Length];
                                newMaterials[materialIndex] = swap.To;
                                mappings.Add(sourceRenderer, newMaterials);
                            }
                        }

                        materialIndex++;
                    }
                }
            }

            if (mappings.Count == 0)
            {
                return;
            }

            variants.Add(new NdmfVrmExporter.MaterialVariant
            {
                Name = !string.IsNullOrEmpty(name) ? $"{name}/{variantName}" : variantName,
                Mappings = mappings.Select(item => new NdmfVrmExporter.MaterialVariantMapping
                    { Renderer = item.Key, Materials = item.Value.ToArray(), }).ToArray(),
            });
        }

        private static void MapMaterialSetterToVariants(ModularAvatarMaterialSetter materialSetter, string? name,
            ref List<NdmfVrmExporter.MaterialVariant> variants, ILogger logger)
        {
            var mappings = new Dictionary<Renderer, Material[]>();
            var variantName = materialSetter.gameObject.name;
            if (materialSetter.gameObject.TryGetComponent<ModularAvatarMenuItem>(out var menuItem))
            {
                variantName = menuItem.name;
            }

            foreach (var item in materialSetter.Objects)
            {
                var go = item.Object.Get(materialSetter);
                if (!go.TryGetComponent<Renderer>(out var renderer))
                {
                    logger.Info($"{go} in MaterialSwitchObject has no renderer");
                    continue;
                }

                if (mappings.TryGetValue(renderer, out var materials))
                {
                    if (item.MaterialIndex < materials.Length)
                    {
                        materials[item.MaterialIndex] = item.Material;
                    }
                }
                else if (item.MaterialIndex < renderer.sharedMaterials.Length)
                {
                    var newMaterials = new Material[renderer.sharedMaterials.Length];
                    newMaterials[item.MaterialIndex] = item.Material;
                    mappings.Add(renderer, newMaterials);
                }
            }

            if (mappings.Count == 0)
            {
                return;
            }

            variants.Add(new NdmfVrmExporter.MaterialVariant
            {
                Name = !string.IsNullOrEmpty(name) ? $"{name}/{variantName}" : variantName,
                Mappings = mappings.Select(item => new NdmfVrmExporter.MaterialVariantMapping
                    { Renderer = item.Key, Materials = item.Value.ToArray(), }).ToArray(),
            });
#else
            _logger.Info("Modular Avatar (>= 1.13) is not installed and will be skipped");
#endif // NVE_HAS_MODULAR_AVATAR
        }

        private static void RetrieveAllLiCostumeChangerComponentsPass(BuildContext buildContext)
        {
            var logger = GetLogger(buildContext);
#if NVE_HAS_LILYCAL_INVENTORY
            if (buildContext.AvatarRootObject.TryGetComponent<NdmfVrmExporterComponent>(
                    out var ndmfVrmExporterComponent) &&
                !ndmfVrmExporterComponent.enableKhrMaterialsVariants)
            {
                logger.Info("KHR_materials_variants will not be exported due to be disabled in VRM Exporter Description");
                return;
            }

            var costumeChangers = buildContext.AvatarRootObject.GetComponentsInChildren<CostumeChanger>();
            var costumeChangerType = typeof(CostumeChanger);
            var menuFolderType = typeof(MenuFolder);
            var menuItemNameChain = new List<string>();
            const BindingFlags bindingAttrPrivate = BindingFlags.NonPublic | BindingFlags.Instance;
            const BindingFlags bindingAttrPublic = BindingFlags.Public | BindingFlags.Instance;
            Type? costumeType = null;
            Type? materialReplacerType = null;
            Type? parametersPerMenuType = null;
            var variants = new List<NdmfVrmExporter.MaterialVariant>();
            foreach (var costumeChanger in costumeChangers)
            {
                if (!costumeChanger.enabled)
                {
                    logger.Info($"LI CostumeChanger {costumeChanger.name} is disabled and will be skipped");
                    continue;
                }

                var baseMenuName =
                    (string)costumeChangerType.GetField("menuName", bindingAttrPrivate)!
                        .GetValue(costumeChanger);
                var baseParentOverride =
                    (MenuFolder)costumeChangerType.GetField("parentOverride", bindingAttrPrivate)!.GetValue(
                        costumeChanger);
                var costumes =
                    (object[])costumeChangerType.GetField("costumes", bindingAttrPrivate)!.GetValue(
                        costumeChanger);
                foreach (var costume in costumes)
                {
                    costumeType ??= costume.GetType();
                    var parentOverride =
                        (MenuFolder)costumeType.GetField("parentOverride", bindingAttrPublic)!
                            .GetValue(costume);
                    if (!parentOverride)
                    {
                        parentOverride = baseParentOverride;
                    }

                    var menuIsEnabled = true;
                    menuItemNameChain.Clear();
                    while (parentOverride)
                    {
                        if (!parentOverride.enabled)
                        {
                            menuIsEnabled = false;
                            break;
                        }

                        var menuItemNameInner =
                            (string)menuFolderType.GetField("menuName", bindingAttrPrivate)!.GetValue(
                                parentOverride);
                        menuItemNameChain.Add(menuItemNameInner);
                        parentOverride =
                            (MenuFolder)menuFolderType.GetField("parentOverride", bindingAttrPrivate)!.GetValue(
                                parentOverride);
                    }

                    if (!menuIsEnabled)
                    {
                        logger.Info($"LI MenuFolder {parentOverride?.name} is disabled and will be skipped");
                        continue;
                    }

                    menuItemNameChain.Reverse();
                    var menuItemName =
                        (string)costumeType.GetField("menuName", bindingAttrPublic)!.GetValue(costume);
                    var parametersPerMenu =
                        costumeType.GetField("parametersPerMenu", bindingAttrPublic)!.GetValue(costume);
                    parametersPerMenuType ??= parametersPerMenu.GetType();
                    var materialReplaces =
                        (object[])parametersPerMenuType.GetField("materialReplacers", bindingAttrPublic)!
                            .GetValue(parametersPerMenu);
                    var mappings = new List<NdmfVrmExporter.MaterialVariantMapping>();
                    foreach (var materialReplace in materialReplaces)
                    {
                        materialReplacerType ??= materialReplace.GetType();
                        var fields = materialReplacerType.GetFields();
                        var renderer = (Renderer)fields.First(item => item.Name == "renderer")
                            .GetValue(materialReplace);
                        var replaceTo = (Material[])fields.First(item => item.Name == "replaceTo")
                            .GetValue(materialReplace);
                        mappings.Add(new NdmfVrmExporter.MaterialVariantMapping
                        {
                            Renderer = renderer,
                            Materials = replaceTo,
                        });
                    }

                    if (mappings.Count <= 0)
                    {
                        continue;
                    }

                    var menuItemNameChainInner = new List<string>(menuItemNameChain.AsReadOnly())
                    {
                        baseMenuName,
                        menuItemName
                    };
                    variants.Add(new NdmfVrmExporter.MaterialVariant
                    {
                        Name = string.Join("/", menuItemNameChainInner),
                        Mappings = mappings.ToArray(),
                    });
                }
            }

            buildContext.GetState<List<NdmfVrmExporter.MaterialVariant>>().AddRange(variants);
#else
            logger.Info("lilycalInventory is not installed and will be skipped");
#endif // NVE_HAS_LILYCAL_INVENTORY
        }

        internal class ValidationException : Exception
        {
            public string Key { get; init; } = null!;
            public object? Extras { get; init; }

            public override string Message => Translator._(Key);
        }

        internal static void ExportVrmFile(NdmfVrmExporterComponent component, BuildContext buildContext,
            string baseOutputPath, string workingDirectoryPath)
        {
            if (!component.HasAuthor)
            {
                throw new ValidationException
                {
                    Key = "component.runtime.error.validation.author"
                };
            }

            if (!component.HasLicenseUrl)
            {
                throw new ValidationException
                {
                    Key = "component.runtime.error.validation.license-url"
                };
            }

            var corrupted = new List<SkinnedMeshRenderer>();
            CheckAllSkinnedMeshRenderers(buildContext.AvatarRootTransform, ref corrupted);
            if (corrupted.Count > 0)
            {
                throw new ValidationException
                {
                    Key = "component.runtime.error.validation.smr",
                    Extras = corrupted,
                };
            }

            if (NdmfVrmExporterPlatform.Instance.SkipExportingVrmFile)
            {
                return;
            }

            var logger = GetLogger(buildContext);
            var ro = buildContext.AvatarRootObject;
            var variants = buildContext.GetState<List<NdmfVrmExporter.MaterialVariant>>().AsReadOnly();
            using var stream = new MemoryStream();
            using var exporter = new NdmfVrmExporter(ro, buildContext.AssetSaver, variants, logger);
            var json = exporter.Export(stream);
            var bytes = stream.ToArray();
            var vrmFilePath = $"{baseOutputPath}.vrm";
            NdmfVrmExporter.ReplaceFile(vrmFilePath, bytes);
            if (component.enableGenerateJsonFile)
            {
                var jsonFilePath = $"{baseOutputPath}.json";
                NdmfVrmExporter.ReplaceFile(jsonFilePath, Encoding.UTF8.GetBytes(json));
            }

            if (!component.deleteTemporaryObjects)
            {
                return;
            }

            var tempPath = AssetPathUtils.GetBasePath(ro, FileUtil.GetUniqueTempPathInProject());
            foreach (var item in new[] { tempPath, workingDirectoryPath })
            {
                try
                {
                    var info = new DirectoryInfo(item);
                    info.Delete(true);
                }
                catch (DirectoryNotFoundException)
                {
                    /* this is ignorable */
                }
            }
        }

        private static void CheckAllSkinnedMeshRenderers(Transform parent, ref List<SkinnedMeshRenderer> corrupted)
        {
            foreach (Transform child in parent)
            {
                if (!child.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (child.gameObject.TryGetComponent<SkinnedMeshRenderer>(out var smr) &&
                    smr.sharedMesh && IsSharedMeshCorrupted(smr))
                {
                    corrupted.Add(smr);
                }

                CheckAllSkinnedMeshRenderers(child, ref corrupted);
            }
        }

        private static bool IsSharedMeshCorrupted(SkinnedMeshRenderer smr)
        {
            var mesh = smr.sharedMesh;
            var bones = smr.bones;
            var numPositions = mesh.boneWeights.Length;
            var numSubMeshes = mesh.subMeshCount;
            var indexMapping = new Dictionary<uint, uint>();
            for (var meshIndex = 0; meshIndex < numSubMeshes; meshIndex++)
            {
                var indices = mesh.GetIndices(meshIndex).Select(index => (uint)index).ToArray();
                var indexSet = new HashSet<uint>(indices);
                indexMapping.Clear();
                for (uint i = 0; i < numPositions; i++)
                {
                    if (!indexSet.Contains(i))
                    {
                        continue;
                    }

                    var newIndex = (uint)indexMapping.Count;
                    indexMapping.Add(i, newIndex);
                }

                if (indices.Any(index => !indexMapping.TryGetValue(index, out _)))
                {
                    return true;
                }

                var boneWeights = mesh.boneWeights;
                if (boneWeights.Any(boneWeight => IsBoneInvalid(bones, boneWeight.boneIndex0, boneWeight.weight0) ||
                                                  IsBoneInvalid(bones, boneWeight.boneIndex1, boneWeight.weight1) ||
                                                  IsBoneInvalid(bones, boneWeight.boneIndex2, boneWeight.weight2) ||
                                                  IsBoneInvalid(bones, boneWeight.boneIndex3, boneWeight.weight3)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsBoneInvalid(Transform[] bones, int index, float weight)
        {
            return weight > 0.0 && (index < 0 || index >= bones.Length || !bones[index]);
        }

        private static ILogger GetLogger(BuildContext buildContext)
        {
            return buildContext.GetState<ILogger>((_) => new UnityConsoleLogger());
        }
    }

#if NVE_HAS_AVATAR_OPTIMIZER
    namespace aao
    {
        [ComponentInformation(typeof(NdmfVrmExporterComponent))]
        internal sealed class NdmfVrmExporterComponentInformation : ComponentInformation<NdmfVrmExporterComponent>
        {
            protected override void CollectMutations(NdmfVrmExporterComponent component,
                ComponentMutationsCollector collector)
            {
                var logger = new UnityConsoleLogger();
                var blendShapeNameToSmr = new Dictionary<string, SkinnedMeshRenderer>();
                VrmExpressionPropertyUtil.RetrieveAllBlendShapes(component.transform, (name, smr, props) =>
                {
                    if (props.TryGetValue(name, out var foundSmr))
                    {
                        if (smr != foundSmr)
                        {
                            logger.Warning($"Different SMR found: left={smr}, right={foundSmr}");
                        }
                    }
                    else
                    {
                        props.Add(name, smr);
                    }
                }, ref blendShapeNameToSmr);
                var allExpressionUsedBlendShapeNames = new List<string?>();
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetHappyBlendShape));
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetAngryBlendShape));
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetSadBlendShape));
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetRelaxedBlendShape));
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetSurprisedBlendShape));
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetBlinkLeftBlendShape));
                allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(component.expressionPresetBlinkRightBlendShape));
                foreach (var property in component.expressionCustomBlendShapes)
                {
                    allExpressionUsedBlendShapeNames.AddRange(VrmExpressionPropertyUtil.GetBlendShapeNames(property));
                }

                var collectorProperties = new Dictionary<SkinnedMeshRenderer, IList<string>>();
                foreach (var name in allExpressionUsedBlendShapeNames)
                {
                    if (string.IsNullOrEmpty(name) || !blendShapeNameToSmr.TryGetValue(name!, out var smr))
                    {
                        continue;
                    }

                    var blendShapeName = $"blendShape.{name}";
                    if (collectorProperties.TryGetValue(smr, out var names))
                    {
                        names.Add(blendShapeName);
                    }
                    else
                    {
                        collectorProperties.Add(smr, new List<string>
                        {
                            blendShapeName
                        });
                    }
                }

                foreach (var (smr, names) in collectorProperties)
                {
                    collector.ModifyProperties(smr, names);
                }
            }

            protected override void CollectDependency(NdmfVrmExporterComponent component,
                ComponentDependencyCollector collector)
            {
                if (component.HasAvatarRoot && AmbientPlatform.CurrentPlatform.QualifiedName ==
                    NdmfVrmExporterPlatform.Instance.QualifiedName)
                {
                    // Adds avatar's root transform as dependency to prevent removing disabled NdmfVrmExporterComponent instance
                    collector.AddDependency(dependant: component.gameObject.transform, dependency: component);
                }

                collector.MarkEntrypoint();
            }
        }
    }
#endif // NVE_HAS_AVATAR_OPTIMIZER
}
