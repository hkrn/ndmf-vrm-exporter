// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

using Newtonsoft.Json;
using NUnit.Framework;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.tests
{
    internal sealed class VrmCoreTest
    {
        [Test]
        public void CoreMetaDefault()
        {
            var core = new runtime.vrm.core.Core();
            var meta = core.Meta;
            Assert.That(meta.Modification.GetValueOrDefault(), Is.EqualTo(runtime.vrm.core.Modification.Prohibited));
            Assert.That(meta.AvatarPermission.GetValueOrDefault(), Is.EqualTo(runtime.vrm.core.AvatarPermission.OnlyAuthor));
            Assert.That(meta.CommercialUsage.GetValueOrDefault(), Is.EqualTo(runtime.vrm.core.CommercialUsage.PersonalNonProfit));
            Assert.That(meta.CreditNotation.GetValueOrDefault(), Is.EqualTo(runtime.vrm.core.CreditNotation.Required));
            Assert.That(meta.AllowRedistribution.GetValueOrDefault(), Is.False);
            Assert.That(meta.AllowExcessivelySexualUsage.GetValueOrDefault(), Is.False);
            Assert.That(meta.AllowExcessivelyViolentUsage.GetValueOrDefault(), Is.False);
            Assert.That(meta.AllowAntisocialOrHateUsage.GetValueOrDefault(), Is.False);
            Assert.That(meta.AllowPoliticalOrReligiousUsage.GetValueOrDefault(), Is.False);
        }

        [TestCase(runtime.vrm.core.AvatarPermission.Everyone)]
        [TestCase(runtime.vrm.core.AvatarPermission.OnlyAuthor)]
        [TestCase(runtime.vrm.core.AvatarPermission.OnlySeparatelyLicensedPerson)]
        public void AvatarPermissionConverter(runtime.vrm.core.AvatarPermission expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.AvatarPermission>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.CommercialUsage.Corporation)]
        [TestCase(runtime.vrm.core.CommercialUsage.PersonalProfit)]
        [TestCase(runtime.vrm.core.CommercialUsage.PersonalNonProfit)]
        public void CommercialUsageConverter(runtime.vrm.core.CommercialUsage expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.CommercialUsage>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.Modification.Prohibited)]
        [TestCase(runtime.vrm.core.Modification.AllowModification)]
        [TestCase(runtime.vrm.core.Modification.AllowModificationRedistribution)]
        public void ModificationConverter(runtime.vrm.core.Modification expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.Modification>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.CreditNotation.Required)]
        [TestCase(runtime.vrm.core.CreditNotation.Unnecessary)]
        public void CreditNotationConverter(runtime.vrm.core.CreditNotation expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.CreditNotation>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.FirstPersonType.Auto)]
        [TestCase(runtime.vrm.core.FirstPersonType.Both)]
        [TestCase(runtime.vrm.core.FirstPersonType.FirstPersonOnly)]
        [TestCase(runtime.vrm.core.FirstPersonType.ThirdPersonOnly)]
        public void FirstPersonTypeConverter(runtime.vrm.core.FirstPersonType expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.FirstPersonType>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.ExpressionOverrideType.Blend)]
        [TestCase(runtime.vrm.core.ExpressionOverrideType.Block)]
        [TestCase(runtime.vrm.core.ExpressionOverrideType.None)]
        public void ExpressionOverrideTypeConverter(runtime.vrm.core.ExpressionOverrideType expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.ExpressionOverrideType>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.MaterialColorType.Color)]
        [TestCase(runtime.vrm.core.MaterialColorType.EmissionColor)]
        [TestCase(runtime.vrm.core.MaterialColorType.OutlineColor)]
        [TestCase(runtime.vrm.core.MaterialColorType.RimColor)]
        [TestCase(runtime.vrm.core.MaterialColorType.ShadeColor)]
        public void MaterialColorTypeConverter(runtime.vrm.core.MaterialColorType expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.MaterialColorType>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.vrm.core.LookAtType.Bone)]
        [TestCase(runtime.vrm.core.LookAtType.Expression)]
        public void LookAtTypeConverter(runtime.vrm.core.LookAtType expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.vrm.core.LookAtType>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
