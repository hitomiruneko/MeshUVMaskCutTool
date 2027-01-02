# Changelog

All notable changes to **MeshUVMaskCutTool** are documented in this file.

## [1.1.1] - 2027-01-02

### Changed
- **Unity Editor Language Auto-Follow**: Default editor UI language now automatically follows the active Unity Editor language (`LocalizationDatabase.currentEditorLanguage`, falling back to `Application.systemLanguage`), while still supporting manual override (`中文` / `日本語` / `English`, persisted via `MeshUVMaskCutTool_LanguageMode`).
- **Trilingual Documentation**: Split documentation into full-parity Chinese (`README.md`), Japanese (`README.ja.md`), and English (`README.en.md`) with per-language UI screenshots.

### Fixed
- **Multilingual IMGUI Width Clipping**: Fixed `MeshListPanel` collapse button (`折りたたむ` / `Collapse`) clipping under Japanese/English UI and widened the header language dropdown for `Auto (Unity)` labels.

## [1.1.0] - 2026-12-26

### Added
- **Non-Avatar & Standalone Object Editing**: Removed the VRChat Avatar-only restriction on the start screen. Any scene object containing `SkinnedMeshRenderer` or `MeshRenderer` (standalone outfits, props, accessories, single mesh child objects, and Prefab Stage roots) can now be edited directly.
- **Smart Scene Target Picker**: Automatically lists Avatars (`[Avatar]`), standalone outfits/prefabs, and prop/mesh objects across loaded scenes (recursing cleanly through empty folder containers), with keyword search, scrollable list state, an **Include Inactive** toggle, and a one-click **Use Selected** button for the current Hierarchy selection.
- **Inactive Target & Child Mesh Support**: Includes inactive child meshes in the mesh list and displays an inline warning with a one-click **Activate Hierarchy** button (Undo-supported) when an ancestor of the active mesh is inactive.

### Fixed
- **Full `MeshRenderer` Compatibility**: Fixed `NullReferenceException` when extracting selected vertices (`_Temp`) or separating material slots (`_Slot`) on static `MeshRenderer` objects; outputs now remain `MeshRenderer` with preserved material slots and original asset save directory.
- **Standalone Single-Object Spawning & Transform Preservation**: When the selected root itself is the target `Renderer`, temporary meshes (`_Cut` / `_Slot` / `_Temp`) now spawn as siblings so hiding the original object no longer hides the newly created mesh; `MeshRenderer` and boneless `SkinnedMeshRenderer` outputs preserve parent and local position/rotation/scale.
- **Safe Input & Asset Path Guards**: Added validation dialogs for empty selections, Project assets (Prefabs/FBX not yet placed in a scene), and objects without editable meshes; guarded `Path.GetDirectoryName("")` for in-memory meshes/materials, fallback save directories for Unity built-in primitives, null `MeshFilter`/material slots, `AvatarMonitor` zero-size bounds/cleanup, and `ToMesh` `sharedMaterials` assignment.

## [1.0.0] - 2026-11-25

Initial public derivative release based on [MeshUVCutTool](https://github.com/vrcyue/MeshUVCutTool) (@vrcyue) and [AvatarModifyTools](https://github.com/HhotateA/AvatarModifyTools) (@HhotateA_xR).

### Added
- **Trilingual Localization (`日本語` / `English` / `中文`)**: Full UI translation including `MeshListPanel` and `MeshRemovalDataEditor`, persisted via `MeshUVMaskCutTool_Language`.
- **Remove Selected Vertices (New Temp Mesh)**: Creates a non-destructive `_Cut` temporary mesh deleting fully selected triangles while preserving remaining material slots, bone weights, 8 UV channels, and BlendShapes.
- **Separate Material Slots (Temporary Mesh)**: Groups selected triangles by original material into new slots (`_Slot`) with duplicated materials while preserving original slot indices.
- **Interactive UV Canvas & Separate UV Window**: Mouse-centered zoom, panning, Texture/UV/Mask layer toggles, per-slot material switching, exact per-triangle highlight, and UV→3D reverse picking (click, box drag, Shift add, Ctrl remove).
- **UV Mask Generator**: Rasterizes selected triangles in UV space (following source texture resolution or 512–4096), supports inversion, and exports uncompressed non-sRGB PNG masks.
- **Full Co-Existence Isolation**: Dedicated package ID (`io.github.hitomiruneko.mesh-uvmaskcuttool`), namespace (`HitomiRuneko.MeshUVMaskCutTool`), assembly definitions, NDMF plugin ID, shader names, and regenerated `.meta` GUIDs.

### Changed
- **Redesigned Editor Window Layout**:
  - Collapsible, searchable, adaptive multi-column Mesh List with permanent selected-mesh summary and vertex/triangle counters.
  - Standalone shared Mesh Selection toolbar visible across all tabs.
  - Dual-tab layout (`Mesh Edit` / `UV Edit`) with an unsaved-temp-mesh indicator dot and integrated Save card.
  - Menu path placed under `Tools/Hitomi's PowerEye/Mesh-UVMaskCutTool`.
