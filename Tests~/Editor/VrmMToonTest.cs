// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

using Newtonsoft.Json;
using NUnit.Framework;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.tests
{
    internal sealed class VrmMToonTest
    {
        [TestCase(runtime.vrm.mtoon.OutlineWidthMode.None)]
        [TestCase(runtime.vrm.mtoon.OutlineWidthMode.ScreenCoordinates)]
        [TestCase(runtime.vrm.mtoon.OutlineWidthMode.WorldCoordinates)]
        public void OutlineWidthModeConverter(runtime.vrm.mtoon.OutlineWidthMode expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.mtoon.OutlineWidthMode>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
