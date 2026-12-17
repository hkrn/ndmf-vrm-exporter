# Changelog

## [Unreleased]

## [1.5.2] - 2026-12-17

(no changes)

## [1.5.1] - 2026-12-17

### Fixed

- [exporter] fixes several bugs from development/v2 branch ([#186](https://github.com/hkrn/ndmf-vrm-exporter/pull/186))

## [1.5.0] - 2026-11-15

### Changed

- [exporter] Disable enablePbrCompatibleConversion by default ([#178](https://github.com/hkrn/ndmf-vrm-exporter/pull/178))

### Fixed

- [exporter] Fix VRMC_springBone_extended_collider specVersion field name ([#175](https://github.com/hkrn/ndmf-vrm-exporter/pull/175))

## [1.4.0] - 2026-07-12

### Added

- [exporter] Implement NDMF preview functionality ([#165](https://github.com/hkrn/ndmf-vrm-exporter/pull/165))
- [exporter] Add PBR compatibility option ([#166](https://github.com/hkrn/ndmf-vrm-exporter/pull/166))

### Changed

- [exporter] Change specification to treat lilToon as glTF PBR under specific conditions ([#161](https://github.com/hkrn/ndmf-vrm-exporter/pull/161))

## [1.3.1] - 2026-06-14

### Fixed

- [exporter] Fix bug where BlinkL/BlinkR are not set ([#158](https://github.com/hkrn/ndmf-vrm-exporter/pull/158))

## [1.3.0] - 2026-06-14

### Added

- [exporter] Implement MToon pass-through export ([#154](https://github.com/hkrn/ndmf-vrm-exporter/pull/154))
- [exporter] Implemented VRMC_springBone_limit ([#150](https://github.com/hkrn/ndmf-vrm-exporter/pull/150))
- [exporter] Support VRM Animation export ([#149](https://github.com/hkrn/ndmf-vrm-exporter/pull/149))
- [exporter] Improve blend shape list retrieval ([#148](https://github.com/hkrn/ndmf-vrm-exporter/pull/148))
- [exporter] Make BlinkLeft/BlinkRight configurable ([#147](https://github.com/hkrn/ndmf-vrm-exporter/pull/147))

## [1.2.9] - 2026-05-03

### Changed

- [exporter] Implement file splitting ([#143](https://github.com/hkrn/ndmf-vrm-exporter/pull/143))
- [exporter] Add NdmfVrmExporter.ReplaceFile ([#141](https://github.com/hkrn/ndmf-vrm-exporter/pull/141))

### Fixed

- [exporter] Fix multiple potential bugs ([#144](https://github.com/hkrn/ndmf-vrm-exporter/pull/144))
- [exporter] Change to remove circular references when detected ([#142](https://github.com/hkrn/ndmf-vrm-exporter/pull/142))

## [1.2.8] - 2026-04-05

### Changed

- [exporter] Change to pseudo-implement Immobile when specific conditions are met ([#134](https://github.com/hkrn/ndmf-vrm-exporter/pull/134))
- [exporter] Change to skip baking 2nd/3rd main textures by default ([#132](https://github.com/hkrn/ndmf-vrm-exporter/pull/132))

### Fixed

- [exporter] Fix bug with unnormalized values ([#133](https://github.com/hkrn/ndmf-vrm-exporter/pull/133))

## [1.2.7] - 2026-03-17

### Fixed

- [exporter] Add test for bug fix occurring in AAO 1.9 and later ([#124](https://github.com/hkrn/ndmf-vrm-exporter/pull/124))

## [1.2.6] - 2026-03-15

### Fixed

- [exporter] Explicitly specify platform in path behavior configuration ([#120](https://github.com/hkrn/ndmf-vrm-exporter/pull/120))
- [exporter] Add unit tests ([#115](https://github.com/hkrn/ndmf-vrm-exporter/pull/115))

### Changed

- [chore] updates document ([#119](https://github.com/hkrn/ndmf-vrm-exporter/pull/119))

## [1.2.5] - 2026-01-17

### Fixed

- [exporter] Changed material property configuration method ([#110](https://github.com/hkrn/ndmf-vrm-exporter/pull/110))

### Changed

- [docs] splits README.md into multiple markdown documents ([#111](https://github.com/hkrn/ndmf-vrm-exporter/pull/111))

## [1.2.4] - 2026-01-05

### Fixed

- [exporter] Implemented minor improvements ([#108](https://github.com/hkrn/ndmf-vrm-exporter/pull/108))

## [1.2.3] - 2025-12-28

### Fixed

- [exporter] Changed to use avatar name as filename ([#105](https://github.com/hkrn/ndmf-vrm-exporter/pull/105))
- [export] Implemented export disabling process ([#103](https://github.com/hkrn/ndmf-vrm-exporter/pull/103))

## [1.2.2] - 2025-12-16

### Fixed

- [exporter] Fixed a bug with unintended dependency on VRChat SDK extension method ([#99](https://github.com/hkrn/ndmf-vrm-exporter/pull/99))

## [1.2.1] - 2025-12-06

### Fixed

- Revert "[chore] split NDMFVRMExporter into several multiple classes" ([#95](https://github.com/hkrn/ndmf-vrm-exporter/pull/95))

## [1.2.0] - 2025-12-05

### Added

- [exporter] adds support of NDMF platform API ([#92](https://github.com/hkrn/ndmf-vrm-exporter/pull/92))

### Fixed

- [chore] updates README to be more descriptive ([#89](https://github.com/hkrn/ndmf-vrm-exporter/pull/89))

## [1.1.0] - 2025-11-05

### Aded

- [exporter] implements `KHR_materials_variants` ([#86](https://github.com/hkrn/ndmf-vrm-exporter/pull/86))

## [1.0.16] - 2025-10-15

### Fixed

- [exporter] Fixed to apply original values when AnimationCurve is null ([#76](https://github.com/hkrn/ndmf-vrm-exporter/pull/76))
- [exporter] Fixed to exclude root influence from offsetFromHeadBone ([#74](https://github.com/hkrn/ndmf-vrm-exporter/pull/74))

## [1.0.15] - 2025-09-21

### Fixed

- [exporter] Fixed a bug where NaN is output ([#71](https://github.com/hkrn/ndmf-vrm-exporter/pull/71))

## [1.0.14] - 2025-09-06

### Fixed

- [exporter] Fixed a bug where hidden bones are referenced ([#69](https://github.com/hkrn/ndmf-vrm-exporter/pull/69))

## [1.0.13] - 2025-08-26

### Fixed

- [exporter] Skip when mesh primitives do not exist ([#67](https://github.com/hkrn/ndmf-vrm-exporter/pull/67))
- [exporter] Stricter mesh corruption processing ([#66](https://github.com/hkrn/ndmf-vrm-exporter/pull/66))
- [exporter] Improves matcap processing ([#65](https://github.com/hkrn/ndmf-vrm-exporter/pull/65))

## [1.0.12] - 2025-08-03

### Fixed

- [exporter] Fixes to convert lilToon materials without textures to MToon ([#63](https://github.com/hkrn/ndmf-vrm-exporter/pull/63))
- [asmdef] removes upper version constraint ([#62](https://github.com/hkrn/ndmf-vrm-exporter/pull/62))

## [1.0.11] - 2025-06-14

### Fixed

- [exporter] Fixed a bug where MeshRenderer conversion fails with NRE ([#59](https://github.com/hkrn/ndmf-vrm-exporter/pull/59))

## [1.0.10] - 2025-06-02

### Fixed

- [exporter] Fixes multiple bugs in material output ([#56](https://github.com/hkrn/ndmf-vrm-exporter/pull/56))

### Changed

- [exporter] Remove workaround for `ShadeToony` becoming `NaN` ([#57](https://github.com/hkrn/ndmf-vrm-exporter/pull/57))

## [1.0.9] - 2025-05-05

### Fixed

- [exporter] Changed to use GetValueOrDefault ([#52](https://github.com/hkrn/ndmf-vrm-exporter/pull/52))

## [1.0.8] - 2025-04-23

### Aded

- [exporter] Added output of information in NDMF dialog when ShadingToony is `NaN` ([#49](https://github.com/hkrn/ndmf-vrm-exporter/pull/49))

### Fixed

- [exporter] Fixed a bug where emission textures were not being output when using lilToon ([#48](https://github.com/hkrn/ndmf-vrm-exporter/pull/48))

## [1.0.7] - 2025-03-20

### Fixed

- [exporter] Fixes a bug where source joints were included when `Multi-Child` Type was set to `Ignore` ([#43](https://github.com/hkrn/ndmf-vrm-exporter/pull/43))
- [exporter] Add vertex index corruption detection processing ([#42](https://github.com/hkrn/ndmf-vrm-exporter/pull/42))
- [exporter] Change NDMF compatible version to 1.6 or higher but less than 2.0 ([#41](https://github.com/hkrn/ndmf-vrm-exporter/pull/41))

## [1.0.6] - 2025-02-15

### Fixed

- [exporter] support for converting multiple PB components ([#35](https://github.com/hkrn/ndmf-vrm-exporter/pull/35))
- [exporter] process PB branches as independent segments ([#33](https://github.com/hkrn/ndmf-vrm-exporter/pull/33))
- [exporter] fix an issue here root bone was missing from VRM spring bone ([#32](https://github.com/hkrn/ndmf-vrm-exporter/pull/32))

## [1.0.5] - 2025-02-11

### Fixed

- [exporter] use `Graphics.ConvertTexture` instead ([#29](https://github.com/hkrn/ndmf-vrm-exporter/pull/29))
- [exporter] fix issue where multiple PB colliders were not considered ([#28](https://github.com/hkrn/ndmf-vrm-exporter/pull/28))
- [exporter] prevent retaining the `(Clone)` suffix ([#27](https://github.com/hkrn/ndmf-vrm-exporter/pull/27))

## [1.0.4] - 2025-02-06

### Fixed

- [exporter] comprehensive overhaul of texture handling and baking ([#25](https://github.com/hkrn/ndmf-vrm-exporter/pull/25))
- [exporter] modify constraint output based on `Freeze Rotation Axis` ([#24](https://github.com/hkrn/ndmf-vrm-exporter/pull/24))
- [exporter] disable emission when an emission mask is present in lilToon ([#23](https://github.com/hkrn/ndmf-vrm-exporter/pull/23))
- [exporter] fix a bug where WriteStream was called twice ([#21](https://github.com/hkrn/ndmf-vrm-exporter/pull/21))
- BlendShape の変形が正しく行われない問題を修正 ([#14](https://github.com/hkrn/ndmf-vrm-exporter/pull/14)) by @Shiokai

## [1.0.3] - 2025-02-02

### Fixed

- [exporter] overhaul of texture processing ([#18](https://github.com/hkrn/ndmf-vrm-exporter/pull/18))
- [exporter] fixes a bug baking shadow texture don't work properly ([#17](https://github.com/hkrn/ndmf-vrm-exporter/pull/17))

## [1.0.2] - 2025-01-30

### Fixed

- [exporter] fixes a bug [#4](https://github.com/hkrn/ndmf-vrm-exporter/pull/4) is not actually fixed ([#15](https://github.com/hkrn/ndmf-vrm-exporter/pull/15))

## [1.0.1] - 2025-01-29

### Fixed

- [exporter] fixes a bug `aixAxis` is not set properly ([#5](https://github.com/hkrn/ndmf-vrm-exporter/pull/5))
- [exporter] fixes a bug `_CullMode` cannot retrieve properly on lilToon ([#4](https://github.com/hkrn/ndmf-vrm-exporter/pull/4))
- [exporter] Inactive joint/constraint source transform should not be referred ([#3](https://github.com/hkrn/ndmf-vrm-exporter/pull/3))
- [exporter] The root transform should be at origin and rotation identity ([#2](https://github.com/hkrn/ndmf-vrm-exporter/pull/2))

## [1.0.0] - 2025-01-23

### Added

- Initial release

[unreleased]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.5.2...HEAD
[1.5.2]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.5.1...1.5.2
[1.5.1]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.5.0...1.5.1
[1.5.0]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.4.0...1.5.0
[1.4.0]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.3.1...1.4.0
[1.3.1]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.3.0...1.3.1
[1.3.0]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.9...1.3.0
[1.2.9]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.8...1.2.9
[1.2.8]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.7...1.2.8
[1.2.7]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.6...1.2.7
[1.2.6]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.5...1.2.6
[1.2.5]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.4...1.2.5
[1.2.4]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.3...1.2.4
[1.2.3]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.2...1.2.3
[1.2.2]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.1...1.2.2
[1.2.1]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.2.0...1.2.1
[1.2.0]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.1.0...1.2.0
[1.1.0]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.15...1.1.0
[1.0.16]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.15...1.0.16
[1.0.15]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.14...1.0.15
[1.0.14]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.13...1.0.14
[1.0.13]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.12...1.0.13
[1.0.12]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.11...1.0.12
[1.0.11]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.10...1.0.11
[1.0.10]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.9...1.0.10
[1.0.9]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.8...1.0.9
[1.0.8]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.7...1.0.8
[1.0.7]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.6...1.0.7
[1.0.6]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.5...1.0.6
[1.0.5]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.4...1.0.5
[1.0.4]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.3...1.0.4
[1.0.3]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.2...1.0.3
[1.0.2]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.1...1.0.2
[1.0.1]: https://github.com/hkrn/ndmf-vrm-exporter/compare/1.0.0...1.0.1
[1.0.0]: https://github.com/hkrn/ndmf-vrm-exporter/releases/tag/1.0.0
