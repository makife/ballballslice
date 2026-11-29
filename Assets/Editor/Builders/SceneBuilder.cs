using System.IO;
using BallBallSlice.Core;
using BallBallSlice.Player;
using BallBallSlice.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BallBallSlice.Editor.Builders
{
    // Sahneler, prefab'lar ve materyaller elle değil tamamen bu script'ten üretilir.
    // -batchmode -executeMethod ile tekrar çalıştırıldığında aynı sonucu verir (idempotent):
    // her çağrıda ilgili sahne/prefab/materyal sıfırdan oluşturulup üzerine yazılır.
    public static class SceneBuilder
    {
        private const string ScenesFolder = "Assets/_Game/Scenes";
        private const string PrefabsFolder = "Assets/_Game/Art/Prefabs";

        private const string BootScenePath = ScenesFolder + "/Boot.unity";
        private const string MainMenuScenePath = ScenesFolder + "/MainMenu.unity";
        private const string GameScenePath = ScenesFolder + "/Game.unity";

        [MenuItem("BallBallSlice/Build All Scenes")]
        public static void BuildAllScenes()
        {
            EnsureFolder(ScenesFolder);
            EnsureFolder(PrefabsFolder);

            var bulletPrefab = BuildBulletPrefab();
            var playerPrefab = BuildPlayerPrefab(bulletPrefab);

            BuildBootScene();
            BuildMainMenuScene();
            BuildGameScene(playerPrefab);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true),
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(GameScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static Material CreateColorMaterial(string name, Color color)
        {
            var path = PrefabsFolder + "/" + name + ".mat";
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject BuildBulletPrefab()
        {
            const string path = PrefabsFolder + "/Bullet.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "Bullet";
            root.transform.localScale = Vector3.one * 0.3f;
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Bullet", new Color(1f, 0.85f, 0.2f));

            var collider = root.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            root.AddComponent<Bullet>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildPlayerPrefab(GameObject bulletPrefab)
        {
            const string path = PrefabsFolder + "/Player.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = "Player";
            root.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Player", new Color(0.2f, 0.7f, 1f));

            root.AddComponent<PlayerController>();

            var firePoint = new GameObject("FirePoint").transform;
            firePoint.SetParent(root.transform);
            firePoint.localPosition = new Vector3(0f, 1f, 0f);

            var autoFire = root.AddComponent<AutoFire>();
            var so = new SerializedObject(autoFire);
            so.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab.GetComponent<Bullet>();
            so.FindProperty("firePoint").objectReferenceValue = firePoint;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void BuildBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var loader = new GameObject("BootLoader");
            loader.AddComponent<BootLoader>();

            EditorSceneManager.SaveScene(scene, BootScenePath);
        }

        private static void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera(new Color(0.08f, 0.1f, 0.18f));

            var menuGo = new GameObject("MainMenuStub");
            menuGo.AddComponent<MainMenuStub>();

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void BuildGameScene(GameObject playerPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = CreateCamera(new Color(0.45f, 0.65f, 0.95f));
            cameraGo.transform.position = new Vector3(0f, 1.5f, -10f);
            cameraGo.transform.rotation = Quaternion.Euler(5f, 0f, 0f);

            var lightGo = new GameObject("DirectionalLight");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

            var groundGo = GameObject.CreatePrimitive(PrimitiveType.Plane);
            groundGo.name = "Ground";
            groundGo.transform.position = new Vector3(0f, -1f, 2f);
            groundGo.transform.localScale = new Vector3(0.8f, 1f, 1.6f);
            groundGo.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Ground", new Color(0.3f, 0.75f, 0.35f));

            if (playerPrefab != null)
            {
                var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
                playerInstance.transform.position = new Vector3(0f, -0.5f, 0f);
            }

            EditorSceneManager.SaveScene(scene, GameScenePath);
        }

        private static GameObject CreateCamera(Color background)
        {
            var cameraGo = new GameObject("MainCamera") { tag = "MainCamera" };
            var camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            camera.fieldOfView = 55f;
            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            cameraGo.AddComponent<AudioListener>();
            return cameraGo;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
