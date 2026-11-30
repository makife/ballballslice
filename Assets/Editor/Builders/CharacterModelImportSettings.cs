using System.IO;
using UnityEditor;
using UnityEngine;

namespace BallBallSlice.Editor.Builders
{
    // Kenney "Animated Characters Protagonists" paketindeki model + animasyon FBX'leri Mecanim
    // Humanoid/Generic avatar eslestirmesi gerektirmeden (Blender/Avatar kurulumu olmadan) dogrudan
    // kullanilabilsin diye hepsini Legacy animasyon tipine zorluyor; her animasyon-only FBX'in tek
    // klibini, dosya adiyla (orn. "idle", "run") eslesecek sekilde yeniden adlandiriyor. Boylece
    // PlayerAnimatorBridge klipleri sabit isimlerle Play()/CrossFade() ile cagirabiliyor.
    // Bu dosya her zaman ayni sonucu verdigi icin (import ayarlari .meta'ya degil buraya bagli)
    // M1'deki ".meta commit edilmiyor" kararina uyumlu (bkz. DECISIONS.md).
    public class CharacterModelImportSettings : AssetPostprocessor
    {
        private const string CharactersFolder = "Assets/_Game/Art/Characters/";

        private void OnPreprocessModel()
        {
            var normalizedPath = assetPath.Replace('\\', '/');
            if (!normalizedPath.Contains(CharactersFolder))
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
