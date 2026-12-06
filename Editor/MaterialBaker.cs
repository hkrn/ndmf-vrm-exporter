// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

#nullable enable
using com.github.hkrn.nve.runtime;
using UnityEditor;
using UnityEngine;
using nadena.dev.ndmf;

#if NVE_HAS_LILTOON
using lilToon;
#endif // NVE_HAS_LILTOON

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.editor
{
#if NVE_HAS_LILTOON
    // Based on lilMaterialBaker
    // https://github.com/lilxyzw/lilToon/blob/f80e1f13f385c1774a6626cb585a4ab6f5728caa/Assets/lilToon/Editor/lilMaterialBaker.cs
    internal static class MaterialBaker
    {
        public static Texture? AutoBakeMainTexture(IAssetSaver assetSaver, Material material, Texture2D? fallbackTexture = null)
        {
            var mainColor = material.GetColor(PropertyColor);
            var mainTexHsvg = material.GetVector(PropertyMainTexHsvg);
            var mainGradationStrength = material.GetFloat(PropertyMainGradationStrength);
            var useMainSecondTex = material.GetFloat(PropertyUseMainSecondTex);
            var useMainThirdTex = material.GetFloat(PropertyUseMainThirdTex);
            var mainTex = material.GetTexture(PropertyMainTex);
            var shouldNotBakeAll = mainColor == Color.white && mainTexHsvg == lilConstants.defaultHSVG &&
                                   mainGradationStrength == 0.0 && useMainSecondTex == 0.0 && useMainThirdTex == 0.0;
            if (shouldNotBakeAll)
                return null;
            var mainSecondUVMode = material.HasFloat(PropertyMainSecondUVMode)
                ? material.GetFloat(PropertyMainSecondUVMode)
                : 0.0;
            var mainThirdUVMode = material.HasFloat(PropertyMainThirdUVMode)
                ? material.GetFloat(PropertyMainThirdUVMode)
                : 0.0;
            var bakeSecond = useMainSecondTex != 0.0 && mainSecondUVMode == 0.0;
            var bakeThird = useMainThirdTex != 0.0 && mainThirdUVMode == 0.0;
            // run bake
            var hsvgMaterial = CreateBakerMaterial();

            var mainTexName = mainTex ? mainTex.name : AssetPathUtils.TrimCloneSuffix(material.name);
            var scratchTexture = CreateScratchTexture(mainTex);
            Texture2D? scratchMain2 = null, scratchMask2 = null, scratchMain3 = null, scratchMask3 = null;

            hsvgMaterial.SetColor(PropertyColor, Color.white);
            hsvgMaterial.SetVector(PropertyMainTexHsvg, mainTexHsvg);
            hsvgMaterial.SetFloat(PropertyMainGradationStrength, mainGradationStrength);
            CopyTexture(hsvgMaterial, material, PropertyMainGradationTex);
            CopyTexture(hsvgMaterial, material, PropertyMainColorAdjustMask);

            AssignMaterialTexture(assetSaver, mainTex, fallbackTexture, hsvgMaterial, PropertyMainTex, ref scratchTexture);
            if (bakeSecond)
            {
                CopyFloat(hsvgMaterial, material, PropertyUseMainSecondTex);
                CopyColor(hsvgMaterial, material, PropertyColorSecond);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexAngle);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexIsDecal);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexIsLeftOnly);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexIsRightOnly);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexShouldCopy);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexShouldFlipMirror);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexShouldFlipCopy);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexIsMsdf);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexBlendMode);
                CopyFloat(hsvgMaterial, material, PropertyMainSecondTexAlphaMode);
                CopyTextureOffset(hsvgMaterial, material, PropertyMainSecondTex);
                CopyTextureScale(hsvgMaterial, material, PropertyMainSecondTex);
                CopyTextureOffset(hsvgMaterial, material, PropertyMainSecondBlendMask);
                CopyTextureScale(hsvgMaterial, material, PropertyMainSecondBlendMask);

                var secondTexture = material.GetTexture(PropertyMainSecondTex);
                var secondBlendMask = material.GetTexture(PropertyMainSecondBlendMask);
                scratchMain2 = CreateScratchTexture(secondTexture);
                scratchMask2 = CreateScratchTexture(secondBlendMask);
                AssignMaterialTexture(assetSaver, secondTexture, null, hsvgMaterial,
                    PropertyMainSecondTex, ref scratchMain2);
                AssignMaterialTexture(assetSaver, secondBlendMask, null, hsvgMaterial,
                    PropertyMainSecondBlendMask, ref scratchMask2);
            }

            if (bakeThird)
            {
                CopyFloat(hsvgMaterial, material, PropertyUseMainThirdTex);
                CopyColor(hsvgMaterial, material, PropertyColorThird);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexAngle);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexIsDecal);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexIsLeftOnly);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexIsRightOnly);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexShouldCopy);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexShouldFlipMirror);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexShouldFlipCopy);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexIsMsdf);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexBlendMode);
                CopyFloat(hsvgMaterial, material, PropertyMainThirdTexAlphaMode);
                CopyTextureOffset(hsvgMaterial, material, PropertyMainThirdTex);
                CopyTextureScale(hsvgMaterial, material, PropertyMainThirdTex);
                CopyTextureOffset(hsvgMaterial, material, PropertyMainThirdBlendMask);
                CopyTextureScale(hsvgMaterial, material, PropertyMainThirdBlendMask);

                var thirdTexture = material.GetTexture(PropertyMainThirdTex);
                var thirdBlendMask = material.GetTexture(PropertyMainThirdBlendMask);
                scratchMain3 = CreateScratchTexture(thirdTexture);
                scratchMask3 = CreateScratchTexture(thirdBlendMask);
                AssignMaterialTexture(assetSaver, thirdTexture, null, hsvgMaterial,
                    PropertyMainThirdTex, ref scratchMain3);
                AssignMaterialTexture(assetSaver, thirdBlendMask, null, hsvgMaterial,
                    PropertyMainThirdBlendMask, ref scratchMask3);
            }

            var outTexture = RunBake(scratchTexture, hsvgMaterial);
            outTexture.name = $"{mainTexName}_{nameof(AutoBakeMainTexture)}";
            assetSaver.SaveAsset(outTexture);

            Object.DestroyImmediate(hsvgMaterial);
            Object.DestroyImmediate(scratchTexture);
            if (scratchMain2)
            {
                Object.DestroyImmediate(scratchMain2);
            }
            if (scratchMain3)
            {
                Object.DestroyImmediate(scratchMain3);
            }
            if (scratchMask2)
            {
                Object.DestroyImmediate(scratchMask2);
            }
            if (scratchMask3)
            {
                Object.DestroyImmediate(scratchMask3);
            }

            return outTexture;
        }

        public static Texture? AutoBakeShadowTexture(IAssetSaver assetSaver, Material material,
            Texture? baseMainTexture, int shadowType = 0)
        {
            var useShadow = material.GetFloat(PropertyUseShadow);
            var shadowColor = material.GetColor(PropertyShadowColor);
            var shadowColorTex = material.GetTexture(PropertyShadowColorTex);
            var shadowStrength = material.GetFloat(PropertyShadowStrength);
            var shadowStrengthMask = material.GetTexture(PropertyShadowStrengthMask);
            var mainTex = material.GetTexture(PropertyMainTex);

            var shouldNotBakeAll = useShadow == 0.0 && shadowColor == Color.white && !shadowColorTex &&
                                   !shadowStrengthMask;
            if (shouldNotBakeAll)
                return null;
            // run bake
            var hsvgMaterial = CreateBakerMaterial();

            var mainTexName = mainTex ? mainTex.name : AssetPathUtils.TrimCloneSuffix(material.name);
            var scratchTexture = CreateScratchTexture(mainTex);
            var scratchMask2 = CreateScratchTexture(shadowStrengthMask);

            hsvgMaterial.SetColor(PropertyColor, Color.white);
            hsvgMaterial.SetVector(PropertyMainTexHsvg, lilConstants.defaultHSVG);
            hsvgMaterial.SetFloat(PropertyUseMainSecondTex, 1.0f);
            hsvgMaterial.SetFloat(PropertyUseMainThirdTex, 1.0f);
            hsvgMaterial.SetColor(PropertyColorThird,
                new Color(1.0f, 1.0f, 1.0f, material.GetFloat(PropertyShadowMainStrength)));
            hsvgMaterial.SetFloat(PropertyMainThirdTexBlendMode, 3.0f);

            Texture? shadowTex;
            switch (shadowType)
            {
                case 2:
                {
                    var shadowSecondColor = material.GetColor(PropertyShadowSecondColor);
                    hsvgMaterial.SetColor(PropertyColorSecond,
                        new Color(shadowSecondColor.r, shadowSecondColor.g, shadowSecondColor.b,
                            shadowSecondColor.a * shadowStrength));
                    hsvgMaterial.SetFloat(PropertyMainSecondTexBlendMode, 0.0f);
                    hsvgMaterial.SetFloat(PropertyMainSecondTexAlphaMode, 0.0f);
                    shadowTex = material.GetTexture(PropertyShadowSecondColorTex);
                    break;
                }
                case 3:
                {
                    var shadowThirdColor = material.GetColor(PropertyShadowThirdColor);
                    hsvgMaterial.SetColor(PropertyColorThird,
                        new Color(shadowThirdColor.r, shadowThirdColor.g, shadowThirdColor.b,
                            shadowThirdColor.a * shadowStrength));
                    hsvgMaterial.SetFloat(PropertyMainThirdTexBlendMode, 0.0f);
                    hsvgMaterial.SetFloat(PropertyMainThirdTexAlphaMode, 0.0f);
                    shadowTex = material.GetTexture(PropertyShadowThirdColorTex);
                    break;
                }
                default:
                    hsvgMaterial.SetColor(PropertyColorSecond,
                        new Color(shadowColor.r, shadowColor.g, shadowColor.b, shadowStrength));
                    hsvgMaterial.SetFloat(PropertyMainSecondTexBlendMode, 0.0f);
                    hsvgMaterial.SetFloat(PropertyMainSecondTexAlphaMode, 0.0f);
                    shadowTex = material.GetTexture(PropertyShadowColorTex);
                    break;
            }

            var scratchMain2 = CreateScratchTexture(shadowTex);
            var mainTexture = baseMainTexture ?? mainTex;
            var referenceMainTexture =
                LoadTexture(assetSaver, mainTexture, null, ref scratchTexture) ? scratchTexture : Texture2D.whiteTexture;
            var referenceMainSecondTexture =
                LoadTexture(assetSaver, shadowTex, null, ref scratchMain2) ? scratchMain2 : referenceMainTexture;
            hsvgMaterial.SetTexture(PropertyMainTex, referenceMainTexture);
            hsvgMaterial.SetTexture(PropertyMainSecondTex, referenceMainSecondTexture);
            hsvgMaterial.SetTexture(PropertyMainThirdTex, referenceMainTexture);

            var referenceMaskTexture =
                LoadTexture(assetSaver, shadowStrengthMask, null, ref scratchMask2) ? scratchMask2 : Texture2D.whiteTexture;
            hsvgMaterial.SetTexture(PropertyMainSecondBlendMask, referenceMaskTexture);
            hsvgMaterial.SetTexture(PropertyMainThirdBlendMask, referenceMaskTexture);

            var outTexture = RunBake(scratchTexture, hsvgMaterial);
            outTexture.name = $"{mainTexName}_{nameof(AutoBakeShadowTexture)}";
            assetSaver.SaveAsset(outTexture);

            Object.DestroyImmediate(hsvgMaterial);
            Object.DestroyImmediate(scratchTexture);
            Object.DestroyImmediate(scratchMain2);
            Object.DestroyImmediate(scratchMask2);

            return outTexture;
        }

        public static Texture? AutoBakeMatCap(IAssetSaver assetSaver, Material material)
        {
            var matcapColor = material.GetColor(PropertyMatCapColor);
            var matcapTex = material.GetTexture(PropertyMatCapTex);
            var shouldNotBakeAll = matcapColor == Color.white;
            if (shouldNotBakeAll)
                return matcapTex;
            // run bake
            var bufMainTexture = matcapTex as Texture2D;
            var hsvgMaterial = CreateBakerMaterial();

            var matcapTexName = matcapTex ? matcapTex.name : AssetPathUtils.TrimCloneSuffix(material.name);
            var scratchTexture = CreateScratchTexture(matcapTex);

            hsvgMaterial.SetColor(PropertyColor, matcapColor);
            hsvgMaterial.SetVector(PropertyMainTexHsvg, lilConstants.defaultHSVG);
            AssignMaterialTexture(assetSaver, bufMainTexture, null, hsvgMaterial, PropertyMainTex, ref scratchTexture);

            var outTexture = RunBake(scratchTexture, hsvgMaterial);
            outTexture.name = $"{matcapTexName}_{nameof(AutoBakeMatCap)}";
            assetSaver.SaveAsset(outTexture);

            Object.DestroyImmediate(hsvgMaterial);
            Object.DestroyImmediate(scratchTexture);

            return outTexture;
        }

        public static Texture? AutoBakeAlphaMask(IAssetSaver assetSaver, Material material)
        {
            var mainTex = material.GetTexture(PropertyMainTex);
            var alphaMaskTex = material.GetTexture(PropertyAlphaMask);
            // run bake
            var bufMainTexture = mainTex as Texture2D;
            var hsvgMaterial = CreateBakerMaterial();

            var mainTexName = mainTex ? mainTex.name : AssetPathUtils.TrimCloneSuffix(material.name);
            var scratchTexture = CreateScratchTexture(mainTex);
            var scratchAlphaMask = CreateScratchTexture(alphaMaskTex);

            hsvgMaterial.EnableKeyword("_ALPHAMASK");
            hsvgMaterial.SetColor(PropertyColor, Color.white);
            hsvgMaterial.SetVector(PropertyMainTexHsvg, lilConstants.defaultHSVG);
            CopyFloat(hsvgMaterial, material, PropertyAlphaMaskMode);
            CopyFloat(hsvgMaterial, material, PropertyAlphaMaskScale);
            CopyFloat(hsvgMaterial, material, PropertyAlphaMaskValue);

            Texture2D? outTexture = null;
            if (LoadTexture(assetSaver, alphaMaskTex, null, ref scratchAlphaMask))
            {
                hsvgMaterial.SetTexture(PropertyAlphaMask, scratchAlphaMask);
                AssignMaterialTexture(assetSaver, bufMainTexture, null, hsvgMaterial, PropertyMainTex, ref scratchTexture);
                outTexture = RunBake(scratchTexture, hsvgMaterial);
                outTexture.name = $"{mainTexName}_{nameof(AutoBakeAlphaMask)}";
                assetSaver.SaveAsset(outTexture);
            }

            Object.DestroyImmediate(hsvgMaterial);
            Object.DestroyImmediate(scratchTexture);
            Object.DestroyImmediate(scratchAlphaMask);

            return outTexture;
        }

        public static Texture AutoBakeEmissionTexture(IAssetSaver assetSaver, Material material)
        {
            var mainTex = material.GetTexture(PropertyMainTex);
            var emissionMap = material.GetTexture(PropertyEmissionMap);
            var emissionBlendMask = material.GetTexture(PropertyEmissionBlendMask);
            var emissionMainStrength = material.GetFloat(PropertyEmissionMainStrength);
            // run bake
            var hsvgMaterial = new Material(lilShaderManager.ltsbaker);

            var mainTexName = mainTex ? mainTex.name : AssetPathUtils.TrimCloneSuffix(material.name);
            var scratchTexture = CreateScratchTexture(mainTex);
            var scratchEmissionMap = CreateScratchTexture(emissionMap);
            var scratchEmissionBlendMask = CreateScratchTexture(emissionBlendMask);

            Texture2D referenceMainTexture;
            Texture2D? tintTexture = null;
            if (emissionMainStrength > 0.0f)
            {
                var albedo = AutoBakeMainTexture(assetSaver, material, Texture2D.whiteTexture) as Texture2D;
                if (!albedo && LoadTexture(assetSaver, mainTex, null, ref scratchTexture))
                {
                    albedo = scratchTexture;
                }

                albedo ??= Texture2D.whiteTexture;
                var tint = material.GetColor(PropertyColor);
                if (tint == Color.white)
                {
                    referenceMainTexture = albedo;
                }
                else
                {
                    var tintMaterial = CreateBakerMaterial();
                    tintMaterial.SetColor(PropertyColor, tint);
                    tintMaterial.SetFloat(PropertyMainGradationStrength, 0.0f);
                    tintMaterial.SetInt(PropertyUseMainSecondTex, 0);
                    tintMaterial.SetInt(PropertyUseMainThirdTex, 0);
                    tintTexture = RunBake(albedo, tintMaterial);
                    referenceMainTexture = tintTexture;
                    Object.DestroyImmediate(albedo);
                    Object.DestroyImmediate(tintMaterial);
                }
            }
            else
            {
                referenceMainTexture = Texture2D.whiteTexture;
            }

            static void PremultiplyAlpha(Texture2D texture)
            {
                var pixels = texture.GetPixels();
                var length = pixels.Length;
                for (var i = 0; i < length; i++)
                {
                    var pixel = pixels[i];
                    if (texture.isDataSRGB)
                    {
                        var linear = pixel.linear;
                        pixels[i] = new Color(linear.r * pixel.a, linear.g * pixel.a, linear.b * pixel.a, 1.0f).gamma;
                    }
                    else
                    {
                        pixels[i] = new Color(pixel.r * pixel.a, pixel.g * pixel.a, pixel.b * pixel.a, 1.0f);
                    }
                }
                texture.SetPixels(pixels);
                texture.Apply();
            }

            Texture emissionTexture = Texture2D.whiteTexture;
            if (emissionMap)
            {
                if (LoadTexture(assetSaver, emissionMap, null, ref scratchEmissionMap))
                {
                    PremultiplyAlpha(scratchEmissionMap);
                    emissionTexture = scratchEmissionMap;
                }
                else
                {
                    emissionTexture = emissionMap;
                }
            }

            Texture emissionBlendMaskTexture = Texture2D.whiteTexture;
            if (emissionBlendMask)
            {
                if (LoadTexture(assetSaver, emissionBlendMask, null, ref scratchEmissionBlendMask))
                {
                    PremultiplyAlpha(scratchEmissionBlendMask);
                    emissionBlendMaskTexture = scratchEmissionBlendMask;
                }
                else
                {
                    emissionBlendMaskTexture = emissionBlendMask;
                }
            }

            hsvgMaterial.SetColor(PropertyColor, Color.white);
            hsvgMaterial.SetTexture(PropertyMainTex, referenceMainTexture);
            hsvgMaterial.SetVector(PropertyMainTexHsvg, lilConstants.defaultHSVG);
            hsvgMaterial.SetTexture(PropertyMainGradationTex, Texture2D.whiteTexture);
            hsvgMaterial.SetFloat(PropertyMainGradationStrength, 1.0f - emissionMainStrength);
            hsvgMaterial.SetInt(PropertyUseMainSecondTex, 1);
            hsvgMaterial.SetColor(PropertyColorSecond, Color.white);
            hsvgMaterial.SetInt(PropertyMainSecondTexBlendMode, 3);
            hsvgMaterial.SetTexture(PropertyMainSecondTex, emissionTexture);
            hsvgMaterial.SetInt(PropertyUseMainThirdTex, 1);
            hsvgMaterial.SetColor(PropertyColorThird, Color.white);
            hsvgMaterial.SetInt(PropertyMainThirdTexBlendMode, 3);
            hsvgMaterial.SetTexture(PropertyMainThirdTex, emissionBlendMaskTexture);

            var referenceMainTexture2D = referenceMainTexture ?? scratchTexture;
            var width = Mathf.Max(referenceMainTexture2D.width, emissionMap ? emissionMap.width : 0, emissionBlendMask ? emissionBlendMask.width : 0);
            var height = Mathf.Max(referenceMainTexture2D.height, emissionMap ? emissionMap.height : 0, emissionBlendMask ? emissionBlendMask.height : 0);
            var outTexture = RunBake(referenceMainTexture2D, hsvgMaterial, width, height);
            outTexture.name = $"{mainTexName}_{nameof(AutoBakeEmissionTexture)}";
            assetSaver.SaveAsset(outTexture);

            Object.DestroyImmediate(hsvgMaterial);
            Object.DestroyImmediate(scratchTexture);
            Object.DestroyImmediate(scratchEmissionMap);
            Object.DestroyImmediate(scratchEmissionBlendMask);
            if (tintTexture)
            {
                Object.DestroyImmediate(tintTexture);
            }

            return outTexture;
        }

        private static Texture2D RunBake(Texture2D srcTexture, Material material, int width = 0, int height = 0)
        {
            var format = TextureFormat.ARGB32;
            var mipChain = false;
            var linear = false;
            if (srcTexture)
            {
                if (width <= 0)
                {
                    width = srcTexture.width;
                }

                if (height <= 0)
                {
                    height = srcTexture.height;
                }

                format = srcTexture.format;
                mipChain = srcTexture.mipmapCount > 1;
                linear = !srcTexture.isDataSRGB;
            }
            if (width <= 0)
            {
                width = 4096;
            }
            if (height <= 0)
            {
                height = 4096;
            }

            var outTexture = new Texture2D(width, height, format, mipChain, linear, false);
            var activeRenderTexture = RenderTexture.active;
            var dstTexture = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32,
                linear ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
            Graphics.Blit(srcTexture, dstTexture, material);
            RenderTexture.active = dstTexture;
            outTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            outTexture.Apply();
            RenderTexture.active = activeRenderTexture;
            RenderTexture.ReleaseTemporary(dstTexture);
            return outTexture;
        }

        private static void AssignMaterialTexture(IAssetSaver assetSaver, Texture? baseTex, Texture2D? fallbackTexture, Material material,
            int propertyID, ref Texture2D srcTexture)
        {
            var result = LoadTexture(assetSaver, baseTex, fallbackTexture, ref srcTexture);
            material.SetTexture(propertyID, result ? srcTexture : Texture2D.whiteTexture);
        }

        private static bool LoadTexture(IAssetSaver assetSaver, Texture? baseTexture, Texture2D? fallbackTexture, ref Texture2D srcTexture)
        {
            if (baseTexture is Texture2D { isReadable: true } readableTexture)
            {
                var png = readableTexture.EncodeToPNG();
                if (png is { Length: > 0 } && srcTexture.LoadImage(png))
                {
                    return true;
                }
                Object.DestroyImmediate(srcTexture);
                srcTexture = LoadBlit(readableTexture);
            }
            else if (baseTexture && assetSaver.IsTemporaryAsset(baseTexture))
            {
                Object.DestroyImmediate(srcTexture);
                srcTexture = LoadBlit(baseTexture);
            }
            else
            {
                var path = AssetDatabase.GetAssetPath(baseTexture);
                if (string.IsNullOrEmpty(path))
                {
                    if (fallbackTexture)
                    {
                        Object.DestroyImmediate(srcTexture);
                        srcTexture = LoadBlit(fallbackTexture);
                    }
                    return false;
                }

                lilTextureUtils.LoadTexture(ref srcTexture, path);
            }

            return true;
        }

        private static Texture2D LoadBlit(Texture baseTexture)
        {
            var width = baseTexture.width;
            var height = baseTexture.height;
            var rw = baseTexture.isDataSRGB ? RenderTextureReadWrite.sRGB : RenderTextureReadWrite.Linear;
            var outTexture = new Texture2D(width, height, TextureFormat.RGBA32, true, !baseTexture.isDataSRGB);
            var activeRenderTexture = RenderTexture.active;
            var dstTexture = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, rw);
            Graphics.Blit(baseTexture, dstTexture);
            RenderTexture.active = dstTexture;
            outTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            outTexture.Apply();
            RenderTexture.active = activeRenderTexture;
            RenderTexture.ReleaseTemporary(dstTexture);
            return outTexture;
        }

        private static Texture2D CreateScratchTexture(Texture? baseTexture)
        {
            var linear = !baseTexture || !baseTexture.isDataSRGB;
            var format = TextureFormat.RGBA32;
            return new Texture2D(2, 2, format, false, linear);
        }

        private static Material CreateBakerMaterial()
        {
            var hsvgMaterial = new Material(lilShaderManager.ltsbaker);
            hsvgMaterial.SetVector(PropertyMainSecondTexDecalAnimation, new Vector4(1, 1, 1, 30));
            hsvgMaterial.SetVector(PropertyMainSecondTexDecalSubParam,  new Vector4(1, 1, 0, 1));
            hsvgMaterial.SetVector(PropertyMainThirdTexDecalAnimation, new Vector4(1, 1, 1, 30));
            hsvgMaterial.SetVector(PropertyMainThirdTexDecalSubParam,  new Vector4(1, 1, 0, 1));
            return hsvgMaterial;
        }

        private static void CopyFloat(Material dest, Material source, int name)
        {
            if (source.HasProperty(name))
            {
                dest.SetFloat(name, source.GetFloat(name));
            }
        }

        private static void CopyColor(Material dest, Material source, int name)
        {
            if (source.HasProperty(name))
            {
                dest.SetColor(name, source.GetColor(name));
            }
        }

        private static void CopyTexture(Material dest, Material source, int name)
        {
            if (source.HasProperty(name))
            {
                dest.SetTexture(name, source.GetTexture(name));
            }
        }

        private static void CopyTextureOffset(Material dest, Material source, int name)
        {
            if (source.HasProperty(name))
            {
                dest.SetTextureOffset(name, source.GetTextureOffset(name));
            }
        }

        private static void CopyTextureScale(Material dest, Material source, int name)
        {
            if (source.HasProperty(name))
            {
                dest.SetTextureScale(name, source.GetTextureScale(name));
            }
        }

        private static readonly int PropertyColor = Shader.PropertyToID("_Color");
        private static readonly int PropertyMainTexHsvg = Shader.PropertyToID("_MainTexHSVG");
        private static readonly int PropertyMainGradationStrength = Shader.PropertyToID("_MainGradationStrength");
        private static readonly int PropertyMainTex = Shader.PropertyToID("_MainTex");
        private static readonly int PropertyMainSecondTex = Shader.PropertyToID("_Main2ndTex");
        private static readonly int PropertyMainSecondBlendMask = Shader.PropertyToID("_Main2ndBlendMask");
        private static readonly int PropertyMainThirdTex = Shader.PropertyToID("_Main3rdTex");
        private static readonly int PropertyMainThirdBlendMask = Shader.PropertyToID("_Main3rdBlendMask");
        private static readonly int PropertyUseMainSecondTex = Shader.PropertyToID("_UseMain2ndTex");
        private static readonly int PropertyUseMainThirdTex = Shader.PropertyToID("_UseMain3rdTex");
        private static readonly int PropertyMainThirdTexBlendMode = Shader.PropertyToID("_Main3rdTexBlendMode");
        private static readonly int PropertyMainSecondTexBlendMode = Shader.PropertyToID("_Main2ndTexBlendMode");
        private static readonly int PropertyMainSecondTexAlphaMode = Shader.PropertyToID("_Main2ndTexAlphaMode");
        private static readonly int PropertyMainThirdTexAlphaMode = Shader.PropertyToID("_Main3rdTexAlphaMode");
        private static readonly int PropertyColorThird = Shader.PropertyToID("_Color3rd");
        private static readonly int PropertyColorSecond = Shader.PropertyToID("_Color2nd");
        private static readonly int PropertyAlphaMask = Shader.PropertyToID("_AlphaMask");
        private static readonly int PropertyMatCapColor = Shader.PropertyToID("_MatCapColor");
        private static readonly int PropertyMatCapTex = Shader.PropertyToID("_MatCapTex");
        private static readonly int PropertyUseShadow = Shader.PropertyToID("_UseShadow");
        private static readonly int PropertyShadowColor = Shader.PropertyToID("_ShadowColor");
        private static readonly int PropertyShadowColorTex = Shader.PropertyToID("_ShadowColorTex");
        private static readonly int PropertyShadowStrength = Shader.PropertyToID("_ShadowStrength");
        private static readonly int PropertyShadowStrengthMask = Shader.PropertyToID("_ShadowStrengthMask");
        private static readonly int PropertyShadowMainStrength = Shader.PropertyToID("_ShadowMainStrength");
        private static readonly int PropertyShadowSecondColor = Shader.PropertyToID("_Shadow2ndColor");
        private static readonly int PropertyShadowSecondColorTex = Shader.PropertyToID("_Shadow2ndColorTex");
        private static readonly int PropertyShadowThirdColor = Shader.PropertyToID("_Shadow3rdColor");
        private static readonly int PropertyShadowThirdColorTex = Shader.PropertyToID("_Shadow3rdColorTex");
        private static readonly int PropertyMainGradationTex = Shader.PropertyToID("_MainGradationTex");
        private static readonly int PropertyMainColorAdjustMask = Shader.PropertyToID("_MainColorAdjustMask");
        private static readonly int PropertyMainSecondTexAngle = Shader.PropertyToID("_Main2ndTexAngle");
        private static readonly int PropertyMainSecondTexIsDecal = Shader.PropertyToID("_Main2ndTexIsDecal");
        private static readonly int PropertyMainSecondTexIsLeftOnly = Shader.PropertyToID("_Main2ndTexIsLeftOnly");
        private static readonly int PropertyMainSecondTexIsRightOnly = Shader.PropertyToID("_Main2ndTexIsRightOnly");
        private static readonly int PropertyMainSecondTexShouldCopy = Shader.PropertyToID("_Main2ndTexShouldCopy");
        private static readonly int PropertyMainSecondUVMode = Shader.PropertyToID("_Main2ndTex_UVMode");

        private static readonly int PropertyMainSecondTexShouldFlipMirror =
            Shader.PropertyToID("_Main2ndTexShouldFlipMirror");

        private static readonly int PropertyMainSecondTexShouldFlipCopy =
            Shader.PropertyToID("_Main2ndTexShouldFlipCopy");

        private static readonly int PropertyMainSecondTexIsMsdf = Shader.PropertyToID("_Main2ndTexIsMSDF");
        private static readonly int PropertyMainThirdTexAngle = Shader.PropertyToID("_Main3rdTexAngle");
        private static readonly int PropertyMainThirdTexIsDecal = Shader.PropertyToID("_Main3rdTexIsDecal");
        private static readonly int PropertyMainThirdTexIsLeftOnly = Shader.PropertyToID("_Main3rdTexIsLeftOnly");
        private static readonly int PropertyMainThirdTexIsRightOnly = Shader.PropertyToID("_Main3rdTexIsRightOnly");
        private static readonly int PropertyMainThirdTexShouldCopy = Shader.PropertyToID("_Main3rdTexShouldCopy");
        private static readonly int PropertyMainThirdUVMode = Shader.PropertyToID("_Main3rdTex_UVMode");

        private static readonly int PropertyMainThirdTexShouldFlipMirror =
            Shader.PropertyToID("_Main3rdTexShouldFlipMirror");

        private static readonly int PropertyMainThirdTexShouldFlipCopy =
            Shader.PropertyToID("_Main3rdTexShouldFlipCopy");

        private static readonly int PropertyMainThirdTexIsMsdf = Shader.PropertyToID("_Main3rdTexIsMSDF");
        private static readonly int PropertyAlphaMaskMode = Shader.PropertyToID("_AlphaMaskMode");
        private static readonly int PropertyAlphaMaskScale = Shader.PropertyToID("_AlphaMaskScale");
        private static readonly int PropertyAlphaMaskValue = Shader.PropertyToID("_AlphaMaskValue");
        private static readonly int PropertyEmissionMap = Shader.PropertyToID("_EmissionMap");
        private static readonly int PropertyEmissionBlendMask = Shader.PropertyToID("_EmissionBlendMask");
        private static readonly int PropertyEmissionMainStrength = Shader.PropertyToID("_EmissionMainStrength");
        private static readonly int PropertyMainSecondTexDecalAnimation = Shader.PropertyToID("_Main2ndTexDecalAnimation");
        private static readonly int PropertyMainSecondTexDecalSubParam = Shader.PropertyToID("_Main2ndTexDecalSubParam");
        private static readonly int PropertyMainThirdTexDecalAnimation = Shader.PropertyToID("_Main3rdTexDecalAnimation");
        private static readonly int PropertyMainThirdTexDecalSubParam = Shader.PropertyToID("_Main3rdTexDecalSubParam");
    }
#endif // NVE_HAS_LILTOON
}
