// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

#if NVE_HAS_NDMF_PLATFORM_SUPPORT
using System;
using System.Collections.Generic;
using com.github.hkrn.nve.runtime;
using nadena.dev.ndmf;
using nadena.dev.ndmf.platform;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.editor
{
    [NDMFPlatformProvider]
    internal class NdmfVrmExporterPlatform : INDMFPlatformProvider
    {
        public readonly struct BuildLocationKey : IEquatable<BuildLocationKey>
        {
            public int SceneBuildId { get; init; }
            public EntityId AvatarId { get; init; }

            public bool Equals(BuildLocationKey other)
            {
                return SceneBuildId == other.SceneBuildId && AvatarId == other.AvatarId;
            }

            public override bool Equals(object obj)
            {
                return obj is BuildLocationKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(SceneBuildId, AvatarId);
            }
        }

        public readonly struct BuildLocationValue
        {
            public string Directory { get; init; }
            public string Filename { get; init; }
        }

        public string QualifiedName => NdmfVrmExporterPlugin.Instance.QualifiedName;
        public string DisplayName => "VRM 1.0 (NDMF VRM Exporter)";

        public BuildUIElement CreateBuildUI() => new ui.NdmfVrmExporterBuildUI();

        internal static readonly NdmfVrmExporterPlatform Instance = new();
        internal Dictionary<BuildLocationKey, BuildLocationValue> LastBuildLocations { get; set; } = new();
        internal bool SkipExportingVrmFile { get; set; } = false;

        public NdmfVrmExporterPlatform()
        {
            _logger = new UnityConsoleLogger();
        }

        public NdmfVrmExporterPlatform(ILogger logger)
        {
            _logger = logger;
        }

        public void InitBuildFromCommonAvatarInfo(BuildContext context, CommonAvatarInfo info)
        {
            context.GetState<NdmfVrmExporterBuildState>().CommonAvatarInfo = info;
            context.GetState((_) => _logger);
        }

        private readonly ILogger _logger;
    }
}
#endif // NVE_HAS_NDMF_PLATFORM_SUPPORT
