using System.IO;
using UnityEditor;
using UnityEngine;

namespace BallBallSlice.Editor.Builders
{
    // Assets/_Game/Art altindaki TUM FBX model'ler (karakter + silahlar) icin ortak import
    // ayarlari: materyal her zaman kodla (SceneBuilder) atandigi icin FBX'in kendi/eksik materyal
    // referanslarindan pembe "missing material" cikmasin diye materialImportMode = None. Karakter
    // paketindeki animasyon-only FBX'ler icin ayrica Legacy animasyon tipine zorlanip tek klibi
    // dosya adiyla (orn. "idle") yeniden adlandiriliyor; animasyonsuz silah modelleri icin bu
    // kisim no-op (klip yok). Bu dosya her zaman ayni sonucu verdigi icin (import ayarlari
    // .meta'ya degil buraya bagli) M1'deki ".meta commit edilmiyor" kararina uyumlu (bkz.
    // DECISIONS.md).
    public class CharacterModelImportSettings : AssetPostprocessor
    {
        private const string ArtFolder = "Assets/_Game/Art/";

        private void OnPreprocessModel()
        {
            var normalizedPath = assetPath.Replace('\\', '/');
            if (!normalizedPath.Contains(ArtFolder))
            {
                return;
            }

            var importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Legacy;
            importer.importAnimation = true;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;

            var defaultClips = importer.defaultClipAnimations;
            if (defaultClips == null || defaultClips.Length == 0)
            {
                return;
            }

            var clipName = Path.GetFileNameWithoutExtension(assetPath);
            var clip = defaultClips[0];
            clip.name = clipName;
            clip.loopTime = clipName != "death" && clipName != "punch";
            clip.wrapMode = clip.loopTime ? WrapMode.Loop : WrapMode.ClampForever;

            importer.clipAnimations = new[] { clip };
        }
    }
}
