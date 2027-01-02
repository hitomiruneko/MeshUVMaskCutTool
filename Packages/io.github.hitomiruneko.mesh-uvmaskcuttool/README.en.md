# MeshUVMaskCutTool

[中文](README.md) | [日本語](README.ja.md) | **English**

A Unity Editor modding tool for VRChat avatars, standalone outfits, and arbitrary 3D objects, supporting **non-destructive mesh removal / new temporary mesh triangle deletion, material slot splitting grouped by original material, an interactive UV panel with UV→3D reverse picking, and exact UV-space mask generation**.

This tool is a customized derivative of **MeshUVCutTool (ちゅんちゅんメッシュカッター)** by **@vrcyue** (MIT License), modified and expanded with features tailored to practical avatar/outfit editing workflows, and released under the same MIT License.

> Built-in **中文 / 日本語 / English** trilingual editor UI — automatically follows your Unity Editor language (with manual override).

- **Menu Path**: `Tools → Hitomi's PowerEye → Mesh-UVMaskCutTool`
- **Package ID**: `io.github.hitomiruneko.mesh-uvmaskcuttool`
- **License**: [MIT License](LICENSE)

---

## Install (VCC / ALCOM or `.unitypackage`)

- **VPM Listing Page**: https://hitomiruneko.github.io/MeshUVMaskCutTool/
- **Direct VCC / ALCOM Add Link**: `vcc://vpm/addRepo?url=https%3A%2F%2Fhitomiruneko.github.io%2FMeshUVMaskCutTool%2Findex.json`
- **One-Click `.unitypackage`**: Download `MeshUVMaskCutTool-v*.unitypackage` from [GitHub Releases](https://github.com/hitomiruneko/MeshUVMaskCutTool/releases) and double-click (or drag into Unity `Assets`). Installs to `Assets/MeshUVMaskCutTool/`.
  - **Important**: Make sure **NDMF (`>= 1.9.0`)** and **Modular Avatar (`>= 1.14.0`)** are already installed in your project, and do **not** install both the VCC package and `.unitypackage` versions simultaneously.

### Requirements
- Unity `2022.3` (VRChat Creator Companion / ALCOM project)
- `nadena.dev.ndmf` (`>= 1.9.0 < 2.0.0`)
- `nadena.dev.modular-avatar` (`>= 1.14.0 < 2.0.0`)

---

## Usage

Open `Tools → Hitomi's PowerEye → Mesh-UVMaskCutTool`, pick any target object in the scene (or click **Use Selected**) on the start screen, and start mesh cutting, material slot splitting, interactive UV editing, or UV mask generation.

![MeshUVMaskCutTool English UI](https://raw.githubusercontent.com/hitomiruneko/MeshUVMaskCutTool/main/docs/images/ui-en.jpg)

*Avatar shown in the screenshot: Rusk by komado.*

---

## Features

1. **Universal Non-Avatar Object Support (`v1.1.0`)**: No longer restricted to active objects with a `VRCAvatarDescriptor` — directly edit standalone props (`MeshRenderer`), standalone outfit prefabs, single-mesh child objects, and inactive objects. The start screen includes scene object search, an **Include Inactive** filter, and one-click **Use Selected** setup.
2. **Redesigned Editor UI**: Collapsible, searchable, adaptive multi-column mesh list (with a persistent header showing the active mesh and selected vertex/triangle counts), a shared standalone **Mesh Selection** toolbar, dual **Mesh Edit / UV Edit** tabs, and the save section integrated directly into the Mesh Edit tab.
3. **Remove Selected (New Temp Mesh)**: Alongside NDMF non-destructive removal, deletes triangles whose 3 vertices are all selected to generate a `_Cut` temporary mesh while preserving all remaining material slots, bone weights, 8 UV channels, and BlendShapes.
4. **Separate Material Slots (Temporary Mesh)**: Appends new material slots (`_Slot`) grouped by original material and automatically duplicates materials for the new slots without touching the original mesh or materials.
5. **Interactive UV Panel & Standalone Large Window**: Cursor-centered scroll-wheel zoom and pan, independent Texture / UV / Mask layer toggles, multi-material slot switching, exact per-triangle highlighting, and UV→3D single-click & box-drag picking (`Shift` to add / `Ctrl` to remove).
6. **Exact UV Mask Generation**: Rasterizes selected triangles in UV space into black-and-white masks (matching source texture resolution or fixed `512`–`4096`, with invert and live preview), automatically exported as non-sRGB uncompressed PNGs in the source asset directory.

---

## Safe Co-Existence with Upstream MeshUVCutTool

This tool uses an independent Package ID (`io.github.hitomiruneko.mesh-uvmaskcuttool`), namespace (`HitomiRuneko.MeshUVMaskCutTool`), assembly definitions, NDMF plugin ID, shader names, `EditorPrefs` key, and freshly regenerated `.meta` GUIDs so it can coexist safely in the same Unity project alongside upstream `jp.vrc-yue.meshuvcuttool`.

---

## Credits & Attribution

This project is a derivative work released under the **MIT License**. It builds directly upon:

1. **MeshUVCutTool (ちゅんちゅんメッシュカッター)** by **@vrcyue**
   - GitHub: https://github.com/vrcyue/MeshUVCutTool
   - Booth: https://vrc-yue.booth.pm/items/7259465
2. **AvatarModifyTools (にゃんにゃんメッシュエディター)** by **@HhotateA_xR**
   - GitHub: https://github.com/HhotateA/AvatarModifyTools

UX inspiration for UV canvas zooming, panning, and wireframe overlay rendering also came from **MaskTextureEditor** by **nekobako**.

---

## Disclaimer

- Released under the [MIT License](LICENSE); free to use, modify, and redistribute with copyright and license notices preserved.
- Provided "as is", without warranty of any kind. Please back up your Unity project or avatar prefabs before editing meshes.
- The authors are not responsible for any issues caused by using this tool or by future Unity / VRChat SDK updates.
