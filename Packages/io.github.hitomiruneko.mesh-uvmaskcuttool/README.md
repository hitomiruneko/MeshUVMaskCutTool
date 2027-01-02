# MeshUVMaskCutTool

**中文** | [日本語](README.ja.md) | [English](README.en.md)

面向 VRChat Avatar、独立服装与任意 3D 物件的 Unity 编辑器改模工具，支持**非破坏性网格删除 / 新临时网格删面、按原材质分组分离材质槽、交互式 UV 面板与 UV→3D 反选、UV 空间精准蒙版生成**。

本工具基于 **@vrcyue** 的 MIT 开源工具 **MeshUVCutTool (ちゅんちゅんメッシュカッター)** 改造而来，依据个人使用中的需求修改并新增了多项功能，并同样以 MIT 协议开源。

> 内置 **中文 / 日本語 / English** 三语编辑器界面，自动跟随 Unity 编辑器语言（支持手动切换）。

- **打开路径**：`Tools → Hitomi's PowerEye → Mesh-UVMaskCutTool`
- **包 ID（Package ID）**：`io.github.hitomiruneko.mesh-uvmaskcuttool`
- **开源协议**：[MIT License](LICENSE)

---

## 安装方式（VCC / ALCOM 或 `.unitypackage`）

- **VPM 源页面**：https://hitomiruneko.github.io/MeshUVMaskCutTool/
- **一键添加至 VCC / ALCOM**：`vcc://vpm/addRepo?url=https%3A%2F%2Fhitomiruneko.github.io%2FMeshUVMaskCutTool%2Findex.json`
- **一键导入 `.unitypackage`**：前往 [GitHub Releases](https://github.com/hitomiruneko/MeshUVMaskCutTool/releases) 下载 `MeshUVMaskCutTool-v*.unitypackage`，双击或拖入 Unity `Assets` 导入（安装路径：`Assets/MeshUVMaskCutTool/`）。
  - **注意**：导入 `.unitypackage` 前请确认工程已安装 **NDMF（`>= 1.9.0`）** 与 **Modular Avatar（`>= 1.14.0`）**，且**不要**在同一工程中同时安装 VCC 包版与 `.unitypackage` 版。

### 环境要求
- Unity `2022.3`（VRChat Creator Companion / ALCOM 工程）
- `nadena.dev.ndmf`（`>= 1.9.0 < 2.0.0`）
- `nadena.dev.modular-avatar`（`>= 1.14.0 < 2.0.0`）

---

## 使用方法

通过菜单 `Tools → Hitomi's PowerEye → Mesh-UVMaskCutTool` 打开工具窗口，在启动页选择场景中的目标对象（或点击「使用当前选中」）即可开始网格删面、材质槽分离、交互式 UV 编辑与蒙版生成。

![MeshUVMaskCutTool 中文界面](https://raw.githubusercontent.com/hitomiruneko/MeshUVMaskCutTool/main/docs/images/ui-zh.jpg)

*示意图中的 Avatar 为 komado 老师的 Rusk。*

---

## 功能介绍

1. **支持任意非 Avatar 物件（`v1.1.0`）**：不再限定激活的 `VRCAvatarDescriptor`，支持直接编辑单独道具（`MeshRenderer`）、独立衣服预制体、单网格子节点与未激活对象；启动页内置场景对象搜索、「包含未激活对象」筛选与「使用当前选中」一键初始化。
2. **UI 重构**：可收起/搜索/自适应多列网格列表（顶部常驻当前网格与已选顶点/三角面统计）、独立共享「网格选择」工具条、「网格编辑 / UV 编辑」双分页、保存模块并入网格编辑页。
3. **删除选中顶点（新临时网格）**：在保留原版 NDMF 非破坏性删除的基础上，新增按完整选中三角面生成 `_Cut` 临时网格，保留剩余材质槽、权重、8 组 UV 与 BlendShape。
4. **分离材质槽（临时网格）**：按原材质分组追加新槽（`_Slot`）并自动复制新槽材质，不改动原网格与原材质。
5. **交互式 UV 面板与独立大窗口**：滚轮居中缩放、平移、贴图/UV/蒙版图层开关、多材质槽切换、逐三角面精确高亮、UV→3D 点选与框选（支持 `Shift` 追加 / `Ctrl` 去除）。
6. **UV 蒙版生成**：按三角面光栅化生成黑白蒙版（跟随贴图分辨率或 512–4096，支持反相与预览），自动以非 sRGB 无压缩 PNG 保存到源目录。

---

## 与原版 MeshUVCutTool 安全共存

本工具使用独立的包 ID（`io.github.hitomiruneko.mesh-uvmaskcuttool`）、命名空间（`HitomiRuneko.MeshUVMaskCutTool`）、程序集定义、NDMF 插件 ID、Shader 名称、`EditorPrefs` 键与全新生成的 `.meta` GUID，可与原版 `jp.vrc-yue.meshuvcuttool` 安全共存于同一 Unity 工程。

---

## 致谢与衍生署名

本项目为依据 **MIT License** 发布的衍生作品，直接基于以下开源项目构建与改造：

1. **MeshUVCutTool (ちゅんちゅんメッシュカッター)** by **@vrcyue**
   - GitHub: https://github.com/vrcyue/MeshUVCutTool
   - Booth: https://vrc-yue.booth.pm/items/7259465
2. **AvatarModifyTools (にゃんにゃんメッシュエディター)** by **@HhotateA_xR**
   - GitHub: https://github.com/HhotateA/AvatarModifyTools

UV 画布的缩放、平移与线框叠加交互设计亦参考了 **nekobako** 的 **MaskTextureEditor**。

---

## 免责声明

- 本工具以 [MIT License](LICENSE) 发布，在保留版权与许可声明的前提下可自由使用、修改与再分发。
- 本工具按「原样」提供，不提供任何形式的担保；编辑网格前请务必备份 Unity 工程或 Avatar 预制体。
- 作者不对使用本工具或因后续 Unity / VRChat SDK 更新引发的任何问题承担责任。
