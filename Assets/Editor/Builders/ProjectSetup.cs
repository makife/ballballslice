using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BallBallSlice.Editor.Builders
{
    // CI'da her build öncesi çalışır; Unity Editor hiç interaktif açılmadığı için
    // URP pipeline asset'i elle Inspector'dan değil, burada kod üzerinden kuruluyor.
    public static class ProjectSetup
    {
        private const string RenderingFolder = "Assets/_Game/Rendering";
        private const string RendererDataPath = RenderingFolder + "/BallBallSliceRendererData.asset";
        private const string PipelineAssetPath = RenderingFolder + "/BallBallSlicePipelineAsset.asset";

        [MenuItem("BallBallSlice/Ensure Render Pipeline")]
        public static void EnsureRenderPipeline()
        {
            EnsureFolder();

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererDataPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererDataPath);
            }

            var pipelineAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            if (pipelineAsset == null)
            {
                pipelineAsset = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(pipelineAsset, PipelineAssetPath);
            }

            if (!AssignRendererData(pipelineAsset, rendererData))
            {
                Debug.LogWarning(
                    "BallBallSlice: UniversalRenderPipelineAsset.m_RendererDataList alanına erişilemedi. " +
                    "URP sürümü değişmiş olabilir; DECISIONS.md'deki not uyarınca CI loguna bakıp düzeltilmeli.");
            }

            GraphicsSettings.defaultRenderPipeline = pipelineAsset;
            QualitySettings.renderPipeline = pipelineAsset;

            EditorUtility.SetDirty(pipelineAsset);
            EditorUtility.SetDirty(rendererData);
            AssetDatabase.SaveAssets();
        }

        private static bool AssignRendererData(UniversalRenderPipelineAsset pipelineAsset, UniversalRendererData rendererData)
        {
            var serialized = new SerializedObject(pipelineAsset);
            var rendererList = serialized.FindProperty("m_RendererDataList");
            if (rendererList == null)
            {
                return false;
            }

            rendererList.arraySize = 1;
            rendererList.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;

            var defaultIndex = serialized.FindProperty("m_DefaultRendererIndex");
            if (defaultIndex != null)
            {
                defaultIndex.intValue = 0;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(RenderingFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Game", "Rendering");
            }
        }
    }
}
