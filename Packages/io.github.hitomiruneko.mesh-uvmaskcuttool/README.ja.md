# MeshUVMaskCutTool

[中文](README.md) | **日本語** | [English](README.en.md)

VRChat アバター・単独の衣装・任意の 3D 小物に対応した Unity エディタ改変ツールです。**非破壊メッシュ削除／新規一時メッシュでの面削除、元マテリアル別グループ化によるマテリアルスロット分離、インタラクティブ UV パネル＆UV→3D 逆選択、UV 空間での精密マスク生成**をサポートしています。

本ツールは **@vrcyue** 氏による MIT ライセンスのオープンソースツール **MeshUVCutTool (ちゅんちゅんメッシュカッター)** をベースに、自身の用途に合わせて多くの機能を改修・追加した派生版であり、同じく MIT ライセンスで公開しています。

> **中文 / 日本語 / English** の 3 言語エディタ UI を内蔵（Unity エディタの言語に自動追従、手動切替も可能）。

- **メニューパス**：`Tools → Hitomi's PowerEye → Mesh-UVMaskCutTool`
- **パッケージ ID**：`io.github.hitomiruneko.mesh-uvmaskcuttool`
- **ライセンス**：[MIT License](LICENSE)

---

## インストール（VCC / ALCOM または `.unitypackage`）

- **VPM リスティングページ**：https://hitomiruneko.github.io/MeshUVMaskCutTool/
- **VCC / ALCOM へワンクリック追加**：`vcc://vpm/addRepo?url=https%3A%2F%2Fhitomiruneko.github.io%2FMeshUVMaskCutTool%2Findex.json`
- **`.unitypackage` で導入**：[GitHub Releases](https://github.com/hitomiruneko/MeshUVMaskCutTool/releases) から `MeshUVMaskCutTool-v*.unitypackage` をダウンロードし、ダブルクリックまたは Unity の `Assets` へドラッグ＆ドロップしてインポートします（導入先：`Assets/MeshUVMaskCutTool/`）。
  - **注意**：`.unitypackage` を導入する前に **NDMF（`>= 1.9.0`）** と **Modular Avatar（`>= 1.14.0`）** がプロジェクトに入っていることを確認してください。また、同一プロジェクト内に VCC 版と `.unitypackage` 版を**同時にインストールしないでください**。

### 動作要件
- Unity `2022.3`（VRChat Creator Companion / ALCOM プロジェクト）
- `nadena.dev.ndmf`（`>= 1.9.0 < 2.0.0`）
- `nadena.dev.modular-avatar`（`>= 1.14.0 < 2.0.0`）

---

## 使い方

メニュー `Tools → Hitomi's PowerEye → Mesh-UVMaskCutTool` からツールウィンドウを開き、スタート画面でシーン内の対象オブジェクトを選択（または「選択中を取得」をクリック）すると、メッシュ削除・マテリアルスロット分離・インタラクティブ UV 編集・マスク生成を行えます。

![MeshUVMaskCutTool 日本語 UI](https://raw.githubusercontent.com/hitomiruneko/MeshUVMaskCutTool/main/docs/images/ui-ja.jpg)

*スクリーンショット内のアバターは komado 様の Rusk です。*

---

## 主な機能

1. **非アバター・任意オブジェクト対応（`v1.1.0`）**：アクティブな `VRCAvatarDescriptor` の制約を撤廃し、単独の小物（`MeshRenderer`）、独立した衣装プレハブ、単一メッシュ子オブジェクト、非アクティブオブジェクトの直接編集に対応。スタート画面にはシーン内オブジェクト検索、「非アクティブを含む」フィルタ、「選択中を取得」ワンクリック初期化を備えています。
2. **UI リニューアル**：折りたたみ・検索・可変マルチカラム対応のメッシュ一覧（上部に編集中メッシュ名と選択頂点／三角面数を常時表示）、タブ共通の独立した「メッシュ選択」ツールバー、「メッシュ編集 / UV編集」の 2 タブ構成、一時メッシュ保存セクションのメッシュ編集タブ統合。
3. **選択頂点を削除（新一時メッシュ）**：元の NDMF 非破壊削除に加えて、3 頂点すべてが選択された三角面を削除した `_Cut` 一時メッシュを生成可能。残りのマテリアルスロット、ボーンウェイト、8 チャンネル UV、BlendShape をすべて保持します。
4. **マテリアルスロット分離（一時メッシュ）**：元マテリアルごとにグループ化して新規スロット（`_Slot`）を追加し、新スロット用マテリアルを自動複製。元のメッシュとマテリアルには手を加えません。
5. **インタラクティブ UV パネル＆独立大ウィンドウ**：カーソル中心のホイールズーム・パン、テクスチャ／UV／マスクのレイヤー切替、複数マテリアルスロット切替、三角面単位の正確なハイライト、UV からの 3D クリック選択・範囲選択（`Shift` 追加 / `Ctrl` 除外）。
6. **UV マスク生成**：選択三角面を UV 空間でラスタライズして白黒マスクを生成（元テクスチャ解像度に追従または 512–4096、反転・プレビュー対応）し、非 sRGB・無圧縮 PNG として元アセットのディレクトリに自動保存します。

---

## オリジナル版 MeshUVCutTool との安全な共存

本ツールは独立したパッケージ ID（`io.github.hitomiruneko.mesh-uvmaskcuttool`）、名前空間（`HitomiRuneko.MeshUVMaskCutTool`）、Assembly Definition、NDMF プラグイン ID、Shader 名、`EditorPrefs` キー、および新規再生成された `.meta` GUID を採用しているため、オリジナル版 `jp.vrc-yue.meshuvcuttool` と同一 Unity プロジェクト内で競合せず共存できます。

---

## クレジット・権利表記

本プロジェクトは **MIT License** の下で公開される派生作品であり、以下のオープンソースプロジェクトをベースに構築・改変しています：

1. **MeshUVCutTool (ちゅんちゅんメッシュカッター)** by **@vrcyue**
   - GitHub: https://github.com/vrcyue/MeshUVCutTool
   - Booth: https://vrc-yue.booth.pm/items/7259465
2. **AvatarModifyTools (にゃんにゃんメッシュエディター)** by **@HhotateA_xR**
   - GitHub: https://github.com/HhotateA/AvatarModifyTools

また、UV キャンバスのズーム・パンおよびワイヤーフレーム重ね表示の UX 設計にあたって、**nekobako** 氏の **MaskTextureEditor** を参考にしています。

---

## 免責事項

- [MIT License](LICENSE) に基づき公開されており、著作権表記およびライセンス表記を保持する限り自由に利用・改変・再配布できます。
- 本ツールは「現状有姿」で提供され、いかなる保証も行いません。メッシュ編集前には必ず Unity プロジェクトやアバタープレハブのバックアップをお取りください。
- 本ツールの使用、または今後の Unity / VRChat SDK のアップデートにより生じたいかなる問題についても、作者は一切の責任を負いません。
