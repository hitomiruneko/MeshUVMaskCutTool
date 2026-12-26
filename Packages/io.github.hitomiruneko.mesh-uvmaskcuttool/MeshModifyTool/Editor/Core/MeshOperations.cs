using HitomiRuneko.MeshUVMaskCutTool.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using HitomiRuneko.MeshUVMaskCutTool.MeshModifyTool.Models;

namespace HitomiRuneko.MeshUVMaskCutTool.MeshModifyTool.Core
{
    /// <summary>
    /// メッシュ操作（作成、UV編集、変形など）を管理するクラス
    /// </summary>
    public class MeshOperations
    {
        private TemporaryAssetManager assetManager;
        private TextureEditor textureEditor;
        private MaterialDuplicator materialDuplicator;
        
        // 設定
        private float normalOffset = 0.0f;
        
        public MeshOperations(TemporaryAssetManager assetManager, TextureEditor textureEditor, 
            MaterialDuplicator materialDuplicator)
        {
            this.assetManager = assetManager;
            this.textureEditor = textureEditor;
            this.materialDuplicator = materialDuplicator;
        }
        
        /// <summary>
        /// ノーマルオフセット値
        /// </summary>
        public float NormalOffset
        {
            get => normalOffset;
            set => normalOffset = value;
        }
        
        private static void GetSourceMeshInfo(MeshCreater sourceMeshCreater, out string meshName,
            out string sourceDirectory, out SkinnedMeshRenderer sourceSmr)
        {
            meshName = !string.IsNullOrEmpty(sourceMeshCreater.name) ? sourceMeshCreater.name : "Mesh";
            sourceDirectory = null;
            sourceSmr = null;

            if (sourceMeshCreater.RendBone == null) return;

            sourceSmr = sourceMeshCreater.RendBone.GetComponent<SkinnedMeshRenderer>();
            if (sourceSmr != null && sourceSmr.sharedMesh != null)
            {
                meshName = sourceSmr.sharedMesh.name;
                var smrMeshPath = AssetDatabase.GetAssetPath(sourceSmr.sharedMesh);
                sourceDirectory = !string.IsNullOrEmpty(smrMeshPath) ? Path.GetDirectoryName(smrMeshPath) : null;
                return;
            }

            var sourceMf = sourceMeshCreater.RendBone.GetComponent<MeshFilter>();
            if (sourceMf != null && sourceMf.sharedMesh != null)
            {
                meshName = sourceMf.sharedMesh.name;
                var mfMeshPath = AssetDatabase.GetAssetPath(sourceMf.sharedMesh);
                sourceDirectory = !string.IsNullOrEmpty(mfMeshPath) ? Path.GetDirectoryName(mfMeshPath) : null;
            }
        }

        /// <summary>
        /// 新規一時メッシュの配置先親とローカルTransformを決定する。
        /// ・単独オブジェクト（編集ルート == Renderer自身）の場合は兄弟として配置し、元オブジェクト非表示に巻き込まれないようにする
        /// ・MeshRenderer / ボーン無しSkinnedMeshRenderer は元Rendererの親とローカルTRSを維持する
        /// ・ボーン付きSkinnedMeshRenderer は従来どおり targetRoot 直下にゼロTRSで配置する
        /// </summary>
        private static Transform ResolveSpawnParentAndTransform(
            Transform sourceTransform,
            GameObject targetRoot,
            bool preserveSourceLocalTransform,
            out Vector3 localPos,
            out Quaternion localRot,
            out Vector3 localScale)
        {
            Transform parent;
            if (sourceTransform != null && targetRoot != null && sourceTransform == targetRoot.transform)
            {
                parent = sourceTransform.parent;
            }
            else if (preserveSourceLocalTransform && sourceTransform != null)
            {
                parent = sourceTransform.parent;
            }
            else
            {
                parent = targetRoot != null
                    ? targetRoot.transform
                    : (sourceTransform != null ? sourceTransform.parent : null);
            }

            if (preserveSourceLocalTransform && sourceTransform != null)
            {
                localPos = sourceTransform.localPosition;
                localRot = sourceTransform.localRotation;
                localScale = sourceTransform.localScale;
            }
            else
            {
                localPos = Vector3.zero;
                localRot = Quaternion.identity;
                localScale = Vector3.one;
            }

            return parent;
        }

        /// <summary>
        /// 選択された頂点から新しいメッシュを作成
        /// </summary>
        public GameObject CreateMeshFromSelection(MeshCreater sourceMeshCreater, List<int> selectedVertices, 
            GameObject avatar, string suffix, MeshCreationOptions options = null)
        {
            if (sourceMeshCreater == null || selectedVertices == null || selectedVertices.Count == 0) return null;
            
            if (options == null)
            {
                options = new MeshCreationOptions();
            }

            GetSourceMeshInfo(sourceMeshCreater, out string originalMeshName, out string sourceDirectory, out SkinnedMeshRenderer sourceSmr);
            bool outputAsMeshRenderer = options.RemoveBoneWeights || sourceSmr == null;
            bool copyUsedBonesOnly = !outputAsMeshRenderer && options.CopyUsedBonesOnly;

            var effectiveOptions = new MeshCreationOptions
            {
                Inverse = options.Inverse,
                RemoveBoneWeights = outputAsMeshRenderer,
                CopyUsedBonesOnly = copyUsedBonesOnly,
                ExcludeParentBones = options.ExcludeParentBones,
                RootAdjustment = options.RootAdjustment
            };
            
            // 選択された頂点からメッシュを作成
            var newMeshCreater = sourceMeshCreater.CreateFromSelectedVertices(selectedVertices, effectiveOptions);
            
            // 頂点をノーマル方向にオフセット
            if (Math.Abs(normalOffset) > 0.0001f)
            {
                var vertices = new Vector3[newMeshCreater.VertexsCount()];
                for (int i = 0; i < newMeshCreater.VertexsCount(); i++)
                {
                    var normal = newMeshCreater.GetNormal(i);
                    var vertex = newMeshCreater.GetPosition(i);
                    vertices[i] = vertex + normal * normalOffset;
                }
                newMeshCreater.TransformMesh(vertices);
            }
            
            bool preserveLocalTrs = sourceSmr == null || sourceSmr.bones == null || sourceSmr.bones.Length == 0;
            Transform spawnParent = ResolveSpawnParentAndTransform(
                sourceMeshCreater.RendBone, avatar, preserveLocalTrs,
                out Vector3 localPos, out Quaternion localRot, out Vector3 localScale);

            GameObject newObj;
            GameObject parentObj = null;
            
            // copyUsedBonesOnlyの場合は、親となる空オブジェクトを作成
            if (copyUsedBonesOnly)
            {
                parentObj = new GameObject($"{originalMeshName}_Container_Temp");
                parentObj.transform.SetParent(spawnParent);
                parentObj.transform.localPosition = Vector3.zero;
                parentObj.transform.localRotation = Quaternion.identity;
                parentObj.transform.localScale = Vector3.one;
            }
            
            Transform targetParent = parentObj != null ? parentObj.transform : spawnParent;
            if (outputAsMeshRenderer)
            {
                // ボーンウェイトなし、または元がMeshRendererの場合はMeshRendererとして作成
                newObj = newMeshCreater.ToMesh($"{originalMeshName}{suffix}", targetParent, false, true, true);
            }
            else
            {
                // 通常はSkinnedMeshRendererとして作成
                newObj = newMeshCreater.ToSkinMesh($"{originalMeshName}{suffix}", targetParent, true, true);
            }
            
            if (parentObj == null)
            {
                newObj.transform.localPosition = localPos;
                newObj.transform.localRotation = localRot;
                newObj.transform.localScale = localScale;
            }
            else
            {
                newObj.transform.localPosition = Vector3.zero;
                newObj.transform.localRotation = Quaternion.identity;
                newObj.transform.localScale = Vector3.one;
            }
            
            // メッシュを一時アセットとして管理
            if (outputAsMeshRenderer)
            {
                // MeshRendererの場合
                var meshFilter = newObj.GetComponent<MeshFilter>();
                var meshRenderer = newObj.GetComponent<MeshRenderer>();
                if (meshFilter != null && meshFilter.sharedMesh != null)
                {
                    var tempMesh = UnityEngine.Object.Instantiate(meshFilter.sharedMesh);
                    tempMesh.name = EditorUtils.EnsureSuffix(newObj.name);
                    meshFilter.sharedMesh = tempMesh;
                    
                    // parentObjがある場合はそれを登録、なければnewObjを登録
                    assetManager.AddTemporaryMesh(tempMesh, parentObj != null ? parentObj : newObj, sourceDirectory);
                }
                
                // マテリアルを複製して適用
                if (meshRenderer != null && meshRenderer.sharedMaterials.Length > 0 && meshRenderer.sharedMaterials[0] != null)
                {
                    var newMaterial = materialDuplicator.DuplicateMaterial(meshRenderer.sharedMaterials[0]);
                    materialDuplicator.ApplyMaterialToMesh(newObj, newMaterial);
                }
            }
            else
            {
                // SkinnedMeshRendererの場合
                var renderer = newObj.GetComponent<SkinnedMeshRenderer>();
                if (renderer != null && renderer.sharedMesh != null)
                {
                    var tempMesh = UnityEngine.Object.Instantiate(renderer.sharedMesh);
                    tempMesh.name = EditorUtils.EnsureSuffix(newObj.name);
                    renderer.sharedMesh = tempMesh;
                    
                    // parentObjがある場合はそれを登録、なければnewObjを登録
                    assetManager.AddTemporaryMesh(tempMesh, parentObj != null ? parentObj : newObj, sourceDirectory);
                }
                
                // BlendShapeの値をコピー
                CopyBlendShapeWeights(sourceSmr, renderer);
                
                // マテリアルを複製して適用
                if (renderer != null && renderer.sharedMaterial != null)
                {
                    var newMaterial = materialDuplicator.DuplicateMaterial(renderer.sharedMaterial);
                    materialDuplicator.ApplyMaterialToMesh(newObj, newMaterial);
                }
            }
            
            // parentObjがある場合はそれを返す（Container）、そうでなければnewObjを返す
            return parentObj != null ? parentObj : newObj;
        }
        
        /// <summary>
        /// 選択部分だけマテリアルスロットを分離した一時メッシュを作成する（元メッシュは変更しない）
        /// </summary>
        /// <param name="sourceMeshCreater">元のメッシュ</param>
        /// <param name="selectedVertices">選択されている頂点</param>
        /// <param name="avatar">編集対象ルート</param>
        /// <param name="suffix">生成オブジェクト名の接尾辞</param>
        /// <returns>生成された GameObject（失敗時は null）</returns>
        public GameObject CreateMeshWithSeparatedMaterialSlots(MeshCreater sourceMeshCreater,
            List<int> selectedVertices, GameObject avatar, string suffix)
        {
            if (sourceMeshCreater == null || sourceMeshCreater.RendBone == null) return null;
            if (selectedVertices == null || selectedVertices.Count == 0) return null;

            var sourceRenderer = sourceMeshCreater.RendBone.GetComponent<Renderer>();
            if (sourceRenderer == null) return null;

            // 新しいスロットには元マテリアルの複製を割り当てる（保存可能な一時アセットとして登録される）
            Func<Material, Material> materialFactory = mat =>
                mat != null ? materialDuplicator.DuplicateMaterial(mat) : null;

            List<int> newSubmeshIndices;
            var newMeshCreater = sourceMeshCreater.CloneWithSeparatedMaterialSlots(selectedVertices, materialFactory, out newSubmeshIndices);
            if (newMeshCreater == null || newSubmeshIndices.Count == 0)
            {
                return null;
            }

            GetSourceMeshInfo(sourceMeshCreater, out string originalMeshName, out string sourceDirectory, out SkinnedMeshRenderer sourceSmr);
            bool preserveLocalTrs = sourceSmr == null || sourceSmr.bones == null || sourceSmr.bones.Length == 0;
            var parent = ResolveSpawnParentAndTransform(
                sourceMeshCreater.RendBone, avatar, preserveLocalTrs,
                out Vector3 localPos, out Quaternion localRot, out Vector3 localScale);

            var objName = string.Format("{0}{1}", originalMeshName, suffix);

            if (sourceSmr != null)
            {
                var newObj = newMeshCreater.ToSkinMesh(objName, parent, true, true);
                if (newObj == null) return null;

                newObj.transform.localPosition = localPos;
                newObj.transform.localRotation = localRot;
                newObj.transform.localScale = localScale;

                var renderer = newObj.GetComponent<SkinnedMeshRenderer>();
                if (renderer == null) return null;

                if (renderer.sharedMesh != null)
                {
                    var tempMesh = UnityEngine.Object.Instantiate(renderer.sharedMesh);
                    tempMesh.name = EditorUtils.EnsureSuffix(newObj.name);
                    renderer.sharedMesh = tempMesh;
                    assetManager.AddTemporaryMesh(tempMesh, newObj, sourceDirectory);
                }

                // BlendShape の現在値をコピー
                CopyBlendShapeWeights(sourceSmr, renderer);

                return newObj;
            }
            else
            {
                var newObj = newMeshCreater.ToMesh(objName, parent, false, true, true);
                if (newObj == null) return null;

                newObj.transform.localPosition = localPos;
                newObj.transform.localRotation = localRot;
                newObj.transform.localScale = localScale;

                var mf = newObj.GetComponent<MeshFilter>();
                var mr = newObj.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterials = newMeshCreater.GetMaterials();
                }

                if (mf != null && mf.sharedMesh != null)
                {
                    var tempMesh = UnityEngine.Object.Instantiate(mf.sharedMesh);
                    tempMesh.name = EditorUtils.EnsureSuffix(newObj.name);
                    mf.sharedMesh = tempMesh;
                    assetManager.AddTemporaryMesh(tempMesh, newObj, sourceDirectory);
                }

                return newObj;
            }
        }

        /// <summary>
        /// 選択された三角面（3頂点すべて選択）を削除した新しい一時メッシュを作成する。
        /// 元メッシュ・元マテリアルは変更せず、残存サブメッシュの全マテリアルスロット・BlendShape・ウェイトを保持する。
        /// </summary>
        public GameObject CreateMeshWithRemovedVertices(MeshCreater sourceMeshCreater,
            List<int> selectedVertices, GameObject avatar, string suffix)
        {
            if (sourceMeshCreater == null || sourceMeshCreater.RendBone == null) return null;
            if (selectedVertices == null || selectedVertices.Count == 0) return null;

            var sourceRenderer = sourceMeshCreater.RendBone.GetComponent<Renderer>();
            if (sourceRenderer == null) return null;

            var options = new MeshCreationOptions { Inverse = true };
            var newMeshCreater = sourceMeshCreater.CreateFromSelectedVertices(selectedVertices, options);
            if (newMeshCreater == null || newMeshCreater.VertexsCount() == 0 || newMeshCreater.SubMeshCount() == 0)
            {
                return null;
            }

            GetSourceMeshInfo(sourceMeshCreater, out string originalMeshName, out string sourceDirectory, out SkinnedMeshRenderer sourceSmr);
            bool preserveLocalTrs = sourceSmr == null || sourceSmr.bones == null || sourceSmr.bones.Length == 0;
            var parent = ResolveSpawnParentAndTransform(
                sourceMeshCreater.RendBone, avatar, preserveLocalTrs,
                out Vector3 localPos, out Quaternion localRot, out Vector3 localScale);

            var objName = string.Format("{0}{1}", originalMeshName, suffix);

            if (sourceSmr != null)
            {
                var newObj = newMeshCreater.ToSkinMesh(objName, parent, true, true);
                if (newObj == null) return null;

                newObj.transform.localPosition = localPos;
                newObj.transform.localRotation = localRot;
                newObj.transform.localScale = localScale;

                var renderer = newObj.GetComponent<SkinnedMeshRenderer>();
                if (renderer == null) return null;

                if (renderer.sharedMesh != null)
                {
                    var tempMesh = UnityEngine.Object.Instantiate(renderer.sharedMesh);
                    tempMesh.name = EditorUtils.EnsureSuffix(newObj.name);
                    renderer.sharedMesh = tempMesh;
                    assetManager.AddTemporaryMesh(tempMesh, newObj, sourceDirectory);
                }

                CopyBlendShapeWeights(sourceSmr, renderer);
                return newObj;
            }
            else
            {
                var newObj = newMeshCreater.ToMesh(objName, parent, false, true, true);
                if (newObj == null) return null;

                newObj.transform.localPosition = localPos;
                newObj.transform.localRotation = localRot;
                newObj.transform.localScale = localScale;

                var mf = newObj.GetComponent<MeshFilter>();
                var mr = newObj.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterials = newMeshCreater.GetMaterials();
                }

                if (mf != null && mf.sharedMesh != null)
                {
                    var tempMesh = UnityEngine.Object.Instantiate(mf.sharedMesh);
                    tempMesh.name = EditorUtils.EnsureSuffix(newObj.name);
                    mf.sharedMesh = tempMesh;
                    assetManager.AddTemporaryMesh(tempMesh, newObj, sourceDirectory);
                }

                return newObj;
            }
        }

        /// <summary>
        /// UV編集操作（フィット、再構築）
        /// </summary>
        public void UpdateMeshUV(MeshCreater meshCreater, bool refit = false, bool reconstruct = false)
        {
            if (meshCreater == null) return;
            
            // SkinnedMeshRendererまたはMeshRendererを取得
            var renderer = meshCreater.RendBone.GetComponent<Renderer>();
            if (renderer == null) return;
            
            // 全頂点のUV範囲を計算
            var vertexIndices = Enumerable.Range(0, meshCreater.VertexsCount());
            var (minUV, maxUV) = CalculateUVRange(meshCreater, vertexIndices);
            
            Mesh meshForTexConvert = null;
            
            if (refit)
            {
                // UVを0-1の範囲に再マッピング
                ApplyUVRefit(meshCreater, minUV, maxUV);
            }
            else if (reconstruct)
            {
                meshForTexConvert = meshCreater.GenerateUVWithoutDuplication();
            }
            
            // テクスチャの処理
            ProcessTextures(renderer, meshCreater, refit, reconstruct, minUV, maxUV, meshForTexConvert);
            
            // メッシュを更新
            renderer.SetMesh(meshCreater.Create(false));
        }
        
        /// <summary>
        /// UV変換操作（反転、回転）
        /// </summary>
        public void TransformUV(MeshCreater meshCreater, TransformType type)
        {
            if (meshCreater == null) return;
            
            switch (type)
            {
                case TransformType.FlipHorizontal:
                    meshCreater.FlipUV(true, false);
                    break;
                case TransformType.FlipVertical:
                    meshCreater.FlipUV(false, true);
                    break;
                case TransformType.Rotate90:
                    meshCreater.RotateUV(90);
                    break;
                case TransformType.RotateMinus90:
                    meshCreater.RotateUV(-90);
                    break;
            }
            
            UpdateMeshUV(meshCreater);
        }
        
        /// <summary>
        /// UV変換タイプ
        /// </summary>
        public enum TransformType
        {
            FlipHorizontal,
            FlipVertical,
            Rotate90,
            RotateMinus90
        }
        
        /// <summary>
        /// UV範囲を計算
        /// </summary>
        public (Vector2 min, Vector2 max) CalculateUVRange(MeshCreater meshCreater, IEnumerable<int> vertexIndices)
        {
            Vector2 minUV = Vector2.one * float.MaxValue;
            Vector2 maxUV = Vector2.one * float.MinValue;
            
            foreach (var vertexIndex in vertexIndices)
            {
                var uvs = meshCreater.GetUVs(vertexIndex);
                if (uvs != null && uvs.Length > 0)
                {
                    var uv = uvs[0]; // UV channel 0を使用
                    minUV.x = Mathf.Min(minUV.x, uv.x);
                    minUV.y = Mathf.Min(minUV.y, uv.y);
                    maxUV.x = Mathf.Max(maxUV.x, uv.x);
                    maxUV.y = Mathf.Max(maxUV.y, uv.y);
                }
            }
            
            return (minUV, maxUV);
        }
        
        /// <summary>
        /// BlendShapeの重みをコピー
        /// </summary>
        private void CopyBlendShapeWeights(SkinnedMeshRenderer source, SkinnedMeshRenderer destination)
        {
            if (source == null || destination == null) return;
            
            for (int i = 0; i < destination.sharedMesh.blendShapeCount; i++)
            {
                var blendShapeName = destination.sharedMesh.GetBlendShapeName(i);
                for (int j = 0; j < source.sharedMesh.blendShapeCount; j++)
                {
                    if (source.sharedMesh.GetBlendShapeName(j) == blendShapeName)
                    {
                        destination.SetBlendShapeWeight(i, source.GetBlendShapeWeight(j));
                        break;
                    }
                }
            }
        }
        
        /// <summary>
        /// UVリフィットを適用
        /// </summary>
        private void ApplyUVRefit(MeshCreater meshCreater, Vector2 minUV, Vector2 maxUV)
        {
            float uvWidth = maxUV.x - minUV.x;
            float uvHeight = maxUV.y - minUV.y;
            
            var uvScale = new Vector2(
                uvWidth > 0.0001f ? 1f / uvWidth : 1f,
                uvHeight > 0.0001f ? 1f / uvHeight : 1f
            );
            
            var uvCenter = new Vector2(
                (maxUV.x + minUV.x) * 0.5f,
                (maxUV.y + minUV.y) * 0.5f
            );
            
            var uvPosition = new Vector2(0.5f, 0.5f) - uvCenter * uvScale;
            
            meshCreater.TransformUV(uvScale, uvPosition);
        }
        
        /// <summary>
        /// テクスチャ処理
        /// </summary>
        private void ProcessTextures(Renderer renderer, MeshCreater meshCreater, 
            bool refit, bool reconstruct, Vector2 minUV, Vector2 maxUV, Mesh meshForTexConvert)
        {
            var materials = renderer.sharedMaterials;
            var materialTextureInfos = materialDuplicator.GetMaterialTextureInfos(materials);
            
            if (refit || reconstruct)
            {
                var uniqueTextures = materialTextureInfos
                    .SelectMany(info => info.TexturesByProperty.Values)
                    .Distinct()
                    .ToArray();
                
                Dictionary<Texture, Texture> processedTextures = new Dictionary<Texture, Texture>();
                
                if (refit)
                {
                    var processed = textureEditor.CropTexturesByUV(uniqueTextures, minUV, maxUV);
                    for (int i = 0; i < uniqueTextures.Length; i++)
                    {
                        processedTextures[uniqueTextures[i]] = processed[i];
                    }
                }
                else if (reconstruct && meshForTexConvert != null)
                {
                    var processed = textureEditor.BakeToUVs(uniqueTextures, meshForTexConvert);
                    for (int i = 0; i < uniqueTextures.Length; i++)
                    {
                        processedTextures[uniqueTextures[i]] = processed[i];
                    }
                }
                
                materialDuplicator.ApplyProcessedTextures(materialTextureInfos, processedTextures);
            }
        }
        
    }
}