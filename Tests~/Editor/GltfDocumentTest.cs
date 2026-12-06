// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.tests
{
    internal sealed class GltfDocumentTest
    {
        [TestCase(0u)]
        [TestCase(42u)]
        public void ObjectID(uint value)
        {
            var id = new runtime.gltf.ObjectID(value);
            Assert.That(id.IsNull, Is.False);
            Assert.That(id.ID, Is.EqualTo(value));
        }

        [Test]
        public void ObjectID_Null()
        {
            var id = runtime.gltf.ObjectID.Null;
            Assert.That(id.IsNull, Is.True);
            Assert.That(id.ID, Is.EqualTo(uint.MaxValue));
        }

        [TestCase(42u)]
        public void ObjectIDConverter(uint value)
        {
            var expected = new runtime.gltf.ObjectID(value);
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.gltf.ObjectID>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        //
        // UniVRM cannot correctly convert non-ASCII character strings and changes them to `?`, and due to
        // Unity's specification that [duplicate blend shape names cannot exist](https://github.com/vrm-c/UniVRM/issues/2619),
        // when these two issues combine, there is a bug where VRM files cannot be loaded.
        //
        // Fortunately, glTF has a [specification that allows non-ASCII character strings to be represented in escaped form](https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html#json-encoding),
        // so we use this to escape UTF-8 character strings to avoid the above issue. This test verifies that functionality.
        //
        [TestCase("glTF", "glTF")]
        [TestCase("VRM\0", "VRM\0")]
        [TestCase("куб", @"\u043a\u0443\u0431")]
        [TestCase("立方體", @"\u7acb\u65b9\u9ad4")]
        [TestCase("ぶいあーるえむ", @"\u3076\u3044\u3042\u30fc\u308b\u3048\u3080")]
        [TestCase("🐈", @"\ud83d\udc08")]
        public void UnicodeStringConverter(string input, string expected)
        {
            var json = JsonConvert.SerializeObject(new runtime.gltf.UnicodeString(input), runtime.gltf.Document.SerializerOptions);
            var actual = JsonConvert.DeserializeObject<runtime.gltf.UnicodeString>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(actual.Value, Is.EqualTo(expected));
        }

        [TestCase(1.0f, 0.0f, 0.0f)]
        [TestCase(0.0f, 1.0f, 0.0f)]
        [TestCase(0.0f, 0.0f, 1.0f)]
        public void Vector3Converter(float x, float y, float z)
        {
            var expected = new Vector3(x, y, z);
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<Vector3>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1.0f, 0.0f, 0.0f, 0.0f)]
        [TestCase(0.0f, 1.0f, 0.0f, 0.0f)]
        [TestCase(0.0f, 0.0f, 1.0f, 0.0f)]
        [TestCase(0.0f, 0.0f, 0.0f, 1.0f)]
        public void Vector4Converter(float x, float y, float z, float w)
        {
            var expected = new Vector4(x, y, z, w);
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<Vector4>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1.0f, 0.0f, 0.0f, 0.0f)]
        [TestCase(0.0f, 1.0f, 0.0f, 0.0f)]
        [TestCase(0.0f, 0.0f, 1.0f, 0.0f)]
        [TestCase(0.0f, 0.0f, 0.0f, 1.0f)]
        public void QuaternionConverter(float x, float y, float z, float w)
        {
            var expected = new Quaternion(x, y, z, w);
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result =
                JsonConvert.DeserializeObject<Quaternion>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Matrix4Converter()
        {
            var expected = Matrix4x4.Identity;
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result =
                JsonConvert.DeserializeObject<Matrix4x4>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.accessor.ComponentType.Byte)]
        [TestCase(runtime.gltf.accessor.ComponentType.Float)]
        [TestCase(runtime.gltf.accessor.ComponentType.Short)]
        [TestCase(runtime.gltf.accessor.ComponentType.UnsignedByte)]
        [TestCase(runtime.gltf.accessor.ComponentType.UnsignedInt)]
        [TestCase(runtime.gltf.accessor.ComponentType.UnsignedShort)]
        public void AccessorComponentTypeConverter(runtime.gltf.accessor.ComponentType expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result =
                JsonConvert.DeserializeObject<runtime.gltf.accessor.ComponentType>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.accessor.Type.Mat2)]
        [TestCase(runtime.gltf.accessor.Type.Mat3)]
        [TestCase(runtime.gltf.accessor.Type.Mat4)]
        [TestCase(runtime.gltf.accessor.Type.Scalar)]
        [TestCase(runtime.gltf.accessor.Type.Vec2)]
        [TestCase(runtime.gltf.accessor.Type.Vec3)]
        [TestCase(runtime.gltf.accessor.Type.Vec4)]
        public void AccessorTypeConverter(runtime.gltf.accessor.Type expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.gltf.accessor.Type>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.animation.Interpolation.Linear)]
        [TestCase(runtime.gltf.animation.Interpolation.Step)]
        [TestCase(runtime.gltf.animation.Interpolation.CubicSpline)]
        public void AnimationInterpolationConverter(runtime.gltf.animation.Interpolation expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result =
                JsonConvert.DeserializeObject<runtime.gltf.animation.Interpolation>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.animation.Path.Pointer)]
        [TestCase(runtime.gltf.animation.Path.Rotation)]
        [TestCase(runtime.gltf.animation.Path.Scale)]
        [TestCase(runtime.gltf.animation.Path.Translation)]
        [TestCase(runtime.gltf.animation.Path.Weights)]
        public void AnimationPathConverter(runtime.gltf.animation.Path expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.gltf.animation.Path>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.buffer.Target.ArrayBuffer)]
        [TestCase(runtime.gltf.buffer.Target.ElementArrayBuffer)]
        public void BufferTargetConverter(runtime.gltf.buffer.Target expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.gltf.buffer.Target>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.material.AlphaMode.Blend)]
        [TestCase(runtime.gltf.material.AlphaMode.Mask)]
        [TestCase(runtime.gltf.material.AlphaMode.Opaque)]
        public void MaterialAlphaModeConverter(runtime.gltf.material.AlphaMode expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.gltf.material.AlphaMode>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.material.TextureFilterMode.Linear)]
        [TestCase(runtime.gltf.material.TextureFilterMode.Nearest)]
        [TestCase(runtime.gltf.material.TextureFilterMode.LinearMipmapLinear)]
        [TestCase(runtime.gltf.material.TextureFilterMode.LinearMipmapNearest)]
        [TestCase(runtime.gltf.material.TextureFilterMode.NearestMipmapLinear)]
        [TestCase(runtime.gltf.material.TextureFilterMode.NearestMipmapNearest)]
        public void MaterialTextureFilterModeConverter(runtime.gltf.material.TextureFilterMode expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result =
                JsonConvert.DeserializeObject<runtime.gltf.material.TextureFilterMode>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.material.TextureWrapMode.Repeat)]
        [TestCase(runtime.gltf.material.TextureWrapMode.MirroredRepeat)]
        [TestCase(runtime.gltf.material.TextureWrapMode.ClampToEdge)]
        public void MaterialTextureWrapModeConverter(runtime.gltf.material.TextureWrapMode expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result =
                JsonConvert.DeserializeObject<runtime.gltf.material.TextureWrapMode>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(runtime.gltf.mesh.PrimitiveMode.Lines)]
        [TestCase(runtime.gltf.mesh.PrimitiveMode.Point)]
        [TestCase(runtime.gltf.mesh.PrimitiveMode.Triangles)]
        [TestCase(runtime.gltf.mesh.PrimitiveMode.LineLoop)]
        [TestCase(runtime.gltf.mesh.PrimitiveMode.LineStrip)]
        [TestCase(runtime.gltf.mesh.PrimitiveMode.TriangleFan)]
        [TestCase(runtime.gltf.mesh.PrimitiveMode.TriangleStrip)]
        public void MeshPrimitiveModeConverter(runtime.gltf.mesh.PrimitiveMode expected)
        {
            var json = JsonConvert.SerializeObject(expected, runtime.gltf.Document.SerializerOptions);
            var result = JsonConvert.DeserializeObject<runtime.gltf.mesh.PrimitiveMode>(json, runtime.gltf.Document.SerializerOptions);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void ExporterSparseBuilder()
        {
            var builder = new runtime.gltf.exporter.Exporter.SparseBuilder(ImmutableList.CreateRange(new[]
            {
                -Vector3.UnitX,
                -Vector3.UnitY,
                -Vector3.UnitZ,
                Vector3.Zero,
                Vector3.UnitX,
                Vector3.UnitY,
                Vector3.UnitZ,
            }));
            Assert.That(builder.Min, Is.EqualTo(-Vector3.One));
            Assert.That(builder.Max, Is.EqualTo(Vector3.One));
            Assert.That(builder.BaseAccessorCount, Is.EqualTo(7));
            builder.Add(Vector3.One, 5);
            builder.Add(-Vector3.One, 1);
            builder.Add(Vector3.Zero, 3);
            var (indices, values) = builder.Build();
            Assert.That(indices, Is.EquivalentTo(new[] { 1, 3, 5 }));
            Assert.That(values, Is.EquivalentTo(new[]
            {
                -Vector3.One,
                Vector3.Zero,
                Vector3.One,
            }));
        }

        [TestCase("", "", 0)]
        [TestCase("0", "0   ", 4)]
        [TestCase("{}", "{}  ", 4)]
        [TestCase("012", "012 ", 4)]
        [TestCase("true", "true", 4)]
        [TestCase("false", "false   ", 8)]
        public void ExporterExport_JSON(string json, string expectedJson, int expectedJsonSize)
        {
            using var exporter = new runtime.gltf.exporter.Exporter();
            using var outputStream = new MemoryStream();
            exporter.Export(json, outputStream);
            var bytes = outputStream.GetBuffer();
            var inputStream = new MemoryStream(bytes);
            using var reader = new BinaryReader(inputStream);
            Assert.That(reader.ReadBytes(4), Is.EqualTo("glTF"));
            Assert.That(reader.ReadInt32(), Is.EqualTo(2));
            Assert.That(reader.ReadInt32(), Is.EqualTo(28 + expectedJsonSize));
            Assert.That(reader.ReadInt32(), Is.EqualTo(expectedJsonSize));
            Assert.That(reader.ReadBytes(4), Is.EqualTo("JSON"));
            Assert.That(reader.ReadBytes(expectedJsonSize), Is.EqualTo(expectedJson));
            Assert.That(reader.ReadInt32(), Is.EqualTo(0));
            Assert.That(reader.ReadBytes(4), Is.EqualTo("BIN\0"));
        }

        [TestCase("",  "", 0)]
        [TestCase("0",  "0\0\0\0", 4)]
        [TestCase("01",  "01\0\0", 4)]
        [TestCase("012",  "012\0", 4)]
        [TestCase("0123",  "0123", 4)]
        [TestCase("01234",  "01234\0\0\0", 8)]
        public void ExporterExport_BIN(string bin, string expectedBin, int expectedBinSize)
        {
            var root = new runtime.gltf.Root
            {
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
                Images = new List<runtime.gltf.buffer.Image>(),
                Samplers = new List<runtime.gltf.material.Sampler>(),
                Textures = new List<runtime.gltf.material.Texture>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            exporter.CreateSampledTexture(root, new runtime.gltf.exporter.SampledTextureUnit
            {
                Data = Encoding.ASCII.GetBytes(bin),
            });
            using var outputStream = new MemoryStream();
            exporter.Export("{}", outputStream);
            var bytes = outputStream.GetBuffer();
            var inputStream = new MemoryStream(bytes);
            using var reader = new BinaryReader(inputStream);
            Assert.That(reader.ReadBytes(4), Is.EqualTo("glTF"));
            Assert.That(reader.ReadInt32(), Is.EqualTo(2));
            Assert.That(reader.ReadInt32(), Is.EqualTo(32 + expectedBinSize));
            Assert.That(reader.ReadInt32(), Is.EqualTo(4));
            Assert.That(reader.ReadBytes(4), Is.EqualTo("JSON"));
            Assert.That(reader.ReadBytes(4), Is.EqualTo("{}  "));
            Assert.That(reader.ReadInt32(), Is.EqualTo(expectedBinSize));
            Assert.That(reader.ReadBytes(4), Is.EqualTo("BIN\0"));
            Assert.That(reader.ReadBytes(expectedBinSize), Is.EqualTo(expectedBin));
        }

        [Test]
        public void ExporterCreateSampledTexture()
        {
            var root = new runtime.gltf.Root
            {
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
                Images = new List<runtime.gltf.buffer.Image>(),
                Samplers = new List<runtime.gltf.material.Sampler>(),
                Textures = new List<runtime.gltf.material.Texture>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            var inputData = new byte[] { 0, 0, 0, 0 };
            var textureId = exporter.CreateSampledTexture(root, new runtime.gltf.exporter.SampledTextureUnit
            {
                Name = new runtime.gltf.UnicodeString("sampledTexture"),
                MimeType = "image/png",
                Data = inputData,
                MagFilter = runtime.gltf.material.TextureFilterMode.Linear,
                MinFilter = runtime.gltf.material.TextureFilterMode.Linear,
                WrapS = runtime.gltf.material.TextureWrapMode.Repeat,
                WrapT = runtime.gltf.material.TextureWrapMode.Repeat,
            });
            Assert.That(textureId.ID, Is.Zero);
            Assert.That(root.BufferViews.Count, Is.EqualTo(1));
            var bufferView = root.BufferViews.First();
            Assert.That(bufferView.Buffer.ID, Is.Zero);
            Assert.That(bufferView.ByteOffset, Is.Zero);
            Assert.That(bufferView.ByteLength, Is.EqualTo(4));
            Assert.That(bufferView.Name!.Value, Is.EqualTo("sampledTexture"));
            Assert.That(root.Images.Count, Is.EqualTo(1));
            var image = root.Images.First();
            Assert.That(image.BufferView!.Value.ID, Is.Zero);
            Assert.That(image.Name!.Value, Is.EqualTo("sampledTexture"));
            Assert.That(image.MimeType, Is.EqualTo("image/png"));
            Assert.That(root.Samplers.Count, Is.EqualTo(1));
            var sampler = root.Samplers.First();
            Assert.That(sampler.MagFilter, Is.EqualTo(runtime.gltf.material.TextureFilterMode.Linear));
            Assert.That(sampler.MinFilter, Is.EqualTo(runtime.gltf.material.TextureFilterMode.Linear));
            Assert.That(sampler.WrapS, Is.EqualTo(runtime.gltf.material.TextureWrapMode.Repeat));
            Assert.That(sampler.WrapT, Is.EqualTo(runtime.gltf.material.TextureWrapMode.Repeat));
            Assert.That(root.Samplers.Count, Is.EqualTo(1));
            var texture = root.Textures.First();
            Assert.That(texture.Sampler!.Value.ID, Is.Zero);
            Assert.That(texture.Source!.Value.ID, Is.Zero);
            Assert.That(texture.Name!.Value, Is.EqualTo("sampledTexture"));
            Assert.That(exporter.Length, Is.EqualTo(inputData.Length));
        }

        [Test]
        public void ExporterCreateMatrixAccessor()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            var accessorId = exporter.CreateMatrix4Accessor(root, "mat4", new[] { Matrix4x4.Identity });
            Assert.That(accessorId.ID, Is.Zero);
            var accessor = root.Accessors.First();
            Assert.That(accessor.Count, Is.EqualTo(1));
            Assert.That(accessor.ComponentType, Is.EqualTo(runtime.gltf.accessor.ComponentType.Float));
            Assert.That(accessor.Type, Is.EqualTo(runtime.gltf.accessor.Type.Mat4));
            Assert.That(accessor.Name!.Value, Is.EqualTo("mat4_Accessor0"));
            var bufferView = root.BufferViews.First();
            Assert.That(bufferView.Buffer.ID, Is.Zero);
            Assert.That(bufferView.ByteLength, Is.EqualTo(64));
            Assert.That(bufferView.ByteStride, Is.Null);
            Assert.That(bufferView.Name!.Value, Is.EqualTo("mat4_Accessor0"));
            Assert.That(exporter.Length, Is.EqualTo(64));
        }

        [Test]
        public void ExporterCreateAccessorIndices()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            Assert.That(exporter.CreateAccessorJoints(root, new runtime.gltf.UnicodeString("empty"),
                new runtime.gltf.exporter.JointUnit[] { }), Is.Null);
            var accessorId = exporter.CreateAccessorJoints(root, new runtime.gltf.UnicodeString("joints"), new[]
            {
                new runtime.gltf.exporter.JointUnit
                {
                    X = 1,
                    Y = 2,
                    Z = 3,
                    W = 4,
                }
            });
            Assert.That(accessorId, Is.Not.Null);
            Assert.That(accessorId!.Value.ID, Is.Zero);
            var accessor = root.Accessors.First();
            Assert.That(accessor.Count, Is.EqualTo(1));
            Assert.That(accessor.ComponentType, Is.EqualTo(runtime.gltf.accessor.ComponentType.UnsignedShort));
            Assert.That(accessor.Type, Is.EqualTo(runtime.gltf.accessor.Type.Vec4));
            Assert.That(accessor.Name!.Value, Is.EqualTo("joints_Accessor0"));
            var bufferView = root.BufferViews.First();
            Assert.That(bufferView.Buffer.ID, Is.Zero);
            Assert.That(bufferView.ByteLength, Is.EqualTo(8));
            Assert.That(bufferView.ByteStride, Is.EqualTo(8));
            Assert.That(bufferView.Name!.Value, Is.EqualTo("joints_Accessor0"));
            Assert.That(exporter.Length, Is.EqualTo(8));
        }

        [Test]
        public void ExporterCreateMesh()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
                Meshes = new List<runtime.gltf.mesh.Mesh>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            var accessorId = exporter.CreateMesh(root, new runtime.gltf.exporter.MeshUnit
            {
                Name = new runtime.gltf.UnicodeString("mesh"),
                Primitives =
                {
                    new runtime.gltf.exporter.PrimitiveUnit
                    {
                        Indices = new[] { 0u, 1u, 2u }, // 12
                        Material = new runtime.gltf.ObjectID(0),
                        PrimitiveMode = runtime.gltf.mesh.PrimitiveMode.Triangles,
                    }
                },
                Positions = new[] { Vector3.Zero, Vector3.Zero, Vector3.Zero }, // 36
                Normals = new[] { Vector3.Zero, Vector3.Zero, Vector3.Zero }, // 36
                Colors = new[] { Vector4.One, Vector4.One, Vector4.One }, // 48
                TexCoords0 = new[] { Vector2.Zero, Vector2.Zero, Vector2.Zero }, // 24
                TexCoords1 = new[] { Vector2.Zero, Vector2.Zero, Vector2.Zero }, // 24
                Joints = new[] // 24
                {
                    new runtime.gltf.exporter.JointUnit(),
                    new runtime.gltf.exporter.JointUnit(),
                    new runtime.gltf.exporter.JointUnit(),
                },
                Weights = new[] { Vector4.Zero, Vector4.Zero, Vector4.Zero }, // 48
            });
            Assert.That(accessorId.ID, Is.Zero);
            Assert.That(root.Accessors.Count, Is.EqualTo(8));
            Assert.That(root.BufferViews.Count, Is.EqualTo(8));
            Assert.That(exporter.Length, Is.EqualTo(252));
            var mesh = root.Meshes.First();
            var primitive = mesh.Primitives!.First();
            Assert.That(primitive.Attributes, Is.EquivalentTo(new Dictionary<string, runtime.gltf.ObjectID>
            {
                { "POSITION", new runtime.gltf.ObjectID(0) },
                { "NORMAL", new runtime.gltf.ObjectID(1) },
                { "COLOR_0", new runtime.gltf.ObjectID(2) },
                { "TEXCOORD_0", new runtime.gltf.ObjectID(3) },
                { "TEXCOORD_1", new runtime.gltf.ObjectID(4) },
                { "JOINTS_0", new runtime.gltf.ObjectID(5) },
                { "WEIGHTS_0", new runtime.gltf.ObjectID(6) },
            }));
            Assert.That(primitive.Indices!.Value.ID, Is.EqualTo(7));
            Assert.That(primitive.Material!.Value.ID, Is.Zero);
            Assert.That(primitive.Mode, Is.EqualTo(runtime.gltf.mesh.PrimitiveMode.Triangles));
        }

        [Test]
        public void ExporterCreateAccessorVector2()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            Assert.That(exporter.CreateAccessorVector2(root, new runtime.gltf.UnicodeString("empty"), new Vector2[] { }),
                Is.Null);
            var accessorId =
                exporter.CreateAccessorVector2(root, new runtime.gltf.UnicodeString("vec2"), new[] { Vector2.Zero });
            Assert.That(accessorId, Is.Not.Null);
            Assert.That(accessorId!.Value.ID, Is.Zero);
            var accessor = root.Accessors.First();
            Assert.That(accessor.Count, Is.EqualTo(1));
            Assert.That(accessor.ComponentType, Is.EqualTo(runtime.gltf.accessor.ComponentType.Float));
            Assert.That(accessor.Type, Is.EqualTo(runtime.gltf.accessor.Type.Vec2));
            Assert.That(accessor.Name!.Value, Is.EqualTo("vec2_Accessor0"));
            var bufferView = root.BufferViews.First();
            Assert.That(bufferView.Buffer.ID, Is.Zero);
            Assert.That(bufferView.ByteLength, Is.EqualTo(8));
            Assert.That(bufferView.ByteStride, Is.EqualTo(8));
            Assert.That(bufferView.Name!.Value, Is.EqualTo("vec2_Accessor0"));
            Assert.That(exporter.Length, Is.EqualTo(8));
        }

        [Test]
        public void ExporterCreateAccessorVector3()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            Assert.That(exporter.CreateAccessorVector3(root, new runtime.gltf.UnicodeString("empty"), new Vector3[] { }),
                Is.Null);
            var accessorId =
                exporter.CreateAccessorVector3(root, new runtime.gltf.UnicodeString("vec3"), new[] { Vector3.Zero });
            Assert.That(accessorId, Is.Not.Null);
            Assert.That(accessorId!.Value.ID, Is.Zero);
            var accessor = root.Accessors.First();
            Assert.That(accessor.Count, Is.EqualTo(1));
            Assert.That(accessor.ComponentType, Is.EqualTo(runtime.gltf.accessor.ComponentType.Float));
            Assert.That(accessor.Type, Is.EqualTo(runtime.gltf.accessor.Type.Vec3));
            Assert.That(accessor.Name!.Value, Is.EqualTo("vec3_Accessor0"));
            var bufferView = root.BufferViews.First();
            Assert.That(bufferView.Buffer.ID, Is.Zero);
            Assert.That(bufferView.ByteLength, Is.EqualTo(12));
            Assert.That(bufferView.ByteStride, Is.EqualTo(12));
            Assert.That(bufferView.Name!.Value, Is.EqualTo("vec3_Accessor0"));
            Assert.That(exporter.Length, Is.EqualTo(12));
        }

        [Test]
        public void ExporterCreateAccessorVector4()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            Assert.That(exporter.CreateAccessorVector4(root, new runtime.gltf.UnicodeString("empty"), new Vector4[] { }),
                Is.Null);
            var accessorId =
                exporter.CreateAccessorVector4(root, new runtime.gltf.UnicodeString("vec4"), new[] { Vector4.Zero });
            Assert.That(accessorId, Is.Not.Null);
            Assert.That(accessorId!.Value.ID, Is.Zero);
            var accessor = root.Accessors.First();
            Assert.That(accessor.Count, Is.EqualTo(1));
            Assert.That(accessor.ComponentType, Is.EqualTo(runtime.gltf.accessor.ComponentType.Float));
            Assert.That(accessor.Type, Is.EqualTo(runtime.gltf.accessor.Type.Vec4));
            Assert.That(accessor.Name!.Value, Is.EqualTo("vec4_Accessor0"));
            var bufferView = root.BufferViews.First();
            Assert.That(bufferView.Buffer.ID, Is.Zero);
            Assert.That(bufferView.ByteLength, Is.EqualTo(16));
            Assert.That(bufferView.ByteStride, Is.EqualTo(16));
            Assert.That(bufferView.Name!.Value, Is.EqualTo("vec4_Accessor0"));
            Assert.That(exporter.Length, Is.EqualTo(16));
        }

        [Test]
        public void ExporterCreateSparseAccessorVector3()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            Assert.That(
                exporter.CreateSparseAccessorVector3(root, new runtime.gltf.UnicodeString("empty"),
                    new runtime.gltf.exporter.Exporter.SparseBuilder(ImmutableArray<Vector3>.Empty)), Is.Null);
            var builder = new runtime.gltf.exporter.Exporter.SparseBuilder(ImmutableArray.CreateRange(new[]
            {
                Vector3.Zero,
                Vector3.Zero,
                Vector3.Zero,
            }));
            builder.Add(Vector3.One, 0);
            var accessorId = exporter.CreateSparseAccessorVector3(root, new runtime.gltf.UnicodeString("sparse"), builder);
            Assert.That(accessorId!.Value.ID, Is.Zero);
            var accessor = root.Accessors.First();
            Assert.That(accessor.Count, Is.EqualTo(3));
            Assert.That(accessor.ComponentType, Is.EqualTo(runtime.gltf.accessor.ComponentType.Float));
            Assert.That(accessor.Type, Is.EqualTo(runtime.gltf.accessor.Type.Vec3));
            Assert.That(accessor.Name!.Value, Is.EqualTo("sparse_Accessor0"));
            Assert.That(accessor.Sparse, Is.Not.Null);
            var sparse = accessor.Sparse!;
            Assert.That(sparse.Count, Is.EqualTo(1));
            Assert.That(sparse.Indices.BufferView.ID, Is.EqualTo(0));
            Assert.That(sparse.Indices.ComponentType, Is.EqualTo( runtime.gltf.accessor.ComponentType.UnsignedByte));
            Assert.That(sparse.Values.BufferView.ID, Is.EqualTo(1));
        }

        [Test]
        public void ExporterCreateSparseAccessorVector3_MinMax()
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            var builder = new runtime.gltf.exporter.Exporter.SparseBuilder(ImmutableArray.CreateRange(new[]
            {
                new Vector3(-1),
                new Vector3(-2),
                new Vector3(-3),
            }));
            builder.Add(new Vector3(-1), 0);
            builder.Add(new Vector3(-2), 1);
            {
                var accessorId = exporter.CreateSparseAccessorVector3(root, new runtime.gltf.UnicodeString("sparse"), builder);
                var accessor = root.Accessors[(int)accessorId!.Value.ID];
                Assert.That(accessor.Min, Is.EquivalentTo(new []{ -2.0f, -2.0f, -2.0f }));
                Assert.That(accessor.Max, Is.EquivalentTo(new []{ 0.0f, 0.0f, 0.0f }));
            }
            builder.Add(new Vector3(-3), 2);
            {
                var accessorId = exporter.CreateSparseAccessorVector3(root, new runtime.gltf.UnicodeString("sparse"), builder);
                var accessor = root.Accessors[(int)accessorId!.Value.ID];
                Assert.That(accessor.Count, Is.EqualTo(accessor.Sparse!.Count));
                Assert.That(accessor.Min, Is.EquivalentTo(new []{ -3.0f, -3.0f, -3.0f }));
                Assert.That(accessor.Max, Is.EquivalentTo(new []{ -1.0f, -1.0f, -1.0f }));
            }
        }

        [TestCase(0, runtime.gltf.accessor.ComponentType.UnsignedByte, 1)]
        [TestCase(0xff, runtime.gltf.accessor.ComponentType.UnsignedByte, 1)]
        [TestCase(0x100, runtime.gltf.accessor.ComponentType.UnsignedShort, 2)]
        [TestCase(0xffff, runtime.gltf.accessor.ComponentType.UnsignedShort, 2)]
        [TestCase(0x10000, runtime.gltf.accessor.ComponentType.UnsignedInt, 4)]
        public void ExporterCreateSparseAccessorVector3_Indices(int index, runtime.gltf.accessor.ComponentType expectedType,
            int expectedSize)
        {
            var root = new runtime.gltf.Root
            {
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
            };
            using var exporter = new runtime.gltf.exporter.Exporter();
            var builder = new runtime.gltf.exporter.Exporter.SparseBuilder(ImmutableArray.CreateRange(new[]
            {
                -Vector3.One,
                Vector3.Zero,
                Vector3.One,
            }));
            builder.Add(Vector3.Zero, (uint)index);
            var accessorId = exporter.CreateSparseAccessorVector3(root, new runtime.gltf.UnicodeString("sparse"), builder);
            var accessor = root.Accessors[(int)accessorId!.Value.ID];
            var sparse = accessor.Sparse!;
            Assert.That(sparse.Indices.ComponentType, Is.EqualTo(expectedType));
            var bufferView = root.BufferViews[(int)sparse.Indices.BufferView.ID];
            Assert.That(bufferView.ByteLength, Is.EqualTo(expectedSize));
        }

        [Test]
        public void Normalize()
        {
            var root = new runtime.gltf.Root
            {
                Extensions = new Dictionary<string, JToken>(),
                ExtensionsUsed = new List<string>(),
                ExtensionsRequired = new List<string>(),
                Accessors = new List<runtime.gltf.accessor.Accessor>(),
                Buffers = new List<runtime.gltf.buffer.Buffer>(),
                BufferViews = new List<runtime.gltf.buffer.BufferView>(),
                Cameras = new List<runtime.gltf.camera.Camera>(),
                Images = new List<runtime.gltf.buffer.Image>(),
                Materials = new List<runtime.gltf.material.Material>(),
                Meshes = new List<runtime.gltf.mesh.Mesh>(),
                Nodes = new List<runtime.gltf.node.Node>(),
                Samplers = new List<runtime.gltf.material.Sampler>(),
                Scenes = new List<runtime.gltf.scene.Scene>(),
                Skins = new List<runtime.gltf.node.Skin>(),
                Textures = new List<runtime.gltf.material.Texture>(),
            };
            root.Normalize();
            Assert.That(root.Extensions, Is.Null);
            Assert.That(root.ExtensionsUsed, Is.Null);
            Assert.That(root.ExtensionsRequired, Is.Null);
            Assert.That(root.Accessors, Is.Null);
            Assert.That(root.Buffers, Is.Null);
            Assert.That(root.BufferViews, Is.Null);
            Assert.That(root.Cameras, Is.Null);
            Assert.That(root.Images, Is.Null);
            Assert.That(root.Materials, Is.Null);
            Assert.That(root.Meshes, Is.Null);
            Assert.That(root.Nodes, Is.Null);
            Assert.That(root.Samplers, Is.Null);
            Assert.That(root.Scenes, Is.Null);
            Assert.That(root.Skins, Is.Null);
            Assert.That(root.Textures, Is.Null);
        }

        [Test]
        public void SaveAndLoad()
        {
            var expected = new runtime.gltf.Root
            {
                Asset = new runtime.gltf.asset.Asset
                {
                    Version = "2.0",
                }
            };
            var json = runtime.gltf.Document.SaveAsString(expected);
            var actual = runtime.gltf.Document.LoadFromString(json);
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual.Asset.Version, Is.EqualTo("2.0"));
        }
    }
}
