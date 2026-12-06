// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.runtime
{
    public sealed class PackageJson
    {
        public const string Name = "com.github.hkrn.ndmf-vrm-exporter";
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public string DisplayName { get; init; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public string Version { get; init; }

        public static PackageJson LoadFromString(string json)
        {
            return JsonConvert.DeserializeObject<PackageJson>(json, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                },
                DefaultValueHandling = DefaultValueHandling.Include,
                NullValueHandling = NullValueHandling.Ignore,
            })!;
        }
    }
}
