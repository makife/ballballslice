using System.IO;
using BallBallSlice.Core;
using BallBallSlice.Gameplay;
using BallBallSlice.Modes.Boss;
using BallBallSlice.Modes.BouncingBalls;
using BallBallSlice.Modes.FallingBlocks;
using BallBallSlice.Modes.Snake;
using BallBallSlice.Player;
using BallBallSlice.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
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
        private const float HalfRangeX = 3.2f;

        private const string BootScenePath = ScenesFolder + "/Boot.unity";
        private const string MainMenuScenePath = ScenesFolder + "/MainMenu.unity";
        private const string GameScenePath = ScenesFolder + "/Game.unity";

        [MenuItem("BallBallSlice/Build All Scenes")]
        public static void BuildAllScenes()
        {
            EnsureFolder(ScenesFolder);
            EnsureFolder(PrefabsFolder);

            var bulletPrefab = BuildBulletPrefab();
            var coinPickupPrefab = BuildCoinPickupPrefab();
            var powerUpPickupPrefab = BuildPowerUpPickupPrefab();
            var playerPrefab = BuildPlayerPrefab(bulletPrefab);
            var ballPrefab = BuildBallPrefab(coinPickupPrefab);
            var blockPrefab = BuildFallingBlockPrefab();
            var snakeSegmentPrefab = BuildSnakeSegmentPrefab();
            var bossProjectilePrefab = BuildBossProjectilePrefab();
            var bossPrefab = BuildBossPrefab();

            BuildBootScene();
            BuildMainMenuScene();
            BuildGameScene(
                playerPrefab,
                ballPrefab,
                blockPrefab,
                snakeSegmentPrefab,
                bossPrefab,
                bossProjectilePrefab,
                coinPickupPrefab,
                powerUpPickupPrefab);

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

        // Sekme BallTarget.OnCollisionEnter'da scriptle (hiz aynalama) yapiliyor; bu materyal
        // Unity'nin kendi fizik motorunun ustune ekstra/cakisan bir sekme eklememesi icin
        // bounciness=0 tutuluyor, surtunme de yatay hizi yavaslatmasin diye dusuk.
        private static PhysicsMaterial CreatePlayPhysicsMaterial()
        {
            const string path = PrefabsFolder + "/Phys_Play.physicMaterial";

            var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (mat == null)
            {
                mat = new PhysicsMaterial("PlayPhysics");
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.bounciness = 0f;
            mat.dynamicFriction = 0.05f;
            mat.staticFriction = 0.05f;
            mat.bounceCombine = PhysicsMaterialCombine.Minimum;
            mat.frictionCombine = PhysicsMaterialCombine.Minimum;
            EditorUtility.SetDirty(mat);
            return mat;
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

        private static GameObject BuildCoinPickupPrefab()
        {
            const string path = PrefabsFolder + "/CoinPickup.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "CoinPickup";
            root.transform.localScale = Vector3.one * 0.25f;
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Coin", new Color(1f, 0.84f, 0.1f));

            var collider = root.GetComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius *= 2f;

            // Oyuncunun kendi collider'i da trigger ve Rigidbody'siz; Unity iki Rigidbody'siz
            // trigger collider arasinda OnTriggerEnter uretmiyor. En az bir tarafta kinematic
            // Rigidbody olmasi gerekiyor (bkz. DECISIONS.md).
            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            root.AddComponent<CoinPickup>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildPowerUpPickupPrefab()
        {
            const string path = PrefabsFolder + "/PowerUpPickup.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "PowerUpPickup";
            root.transform.localScale = Vector3.one * 0.4f;
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_PowerUp", new Color(0.7f, 0.3f, 0.95f));

            var collider = root.GetComponent<BoxCollider>();
            collider.isTrigger = true;

            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            root.AddComponent<PowerUpPickup>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildPlayerPrefab(GameObject bulletPrefab)
        {
            const string path = PrefabsFolder + "/Player.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = "Player";
            root.tag = "Player";
            root.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Player", new Color(0.2f, 0.7f, 1f));

            var capsuleCollider = root.GetComponent<CapsuleCollider>();
            capsuleCollider.isTrigger = true;

            root.AddComponent<PlayerController>();
            root.AddComponent<PlayerHealth>();
            root.AddComponent<PlayerPowerUps>();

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

        private static GameObject BuildBallPrefab(GameObject coinPickupPrefab)
        {
            const string path = PrefabsFolder + "/BallTarget.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "BallTarget";
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Ball", new Color(0.9f, 0.3f, 0.3f));

            var collider = root.GetComponent<SphereCollider>();
            collider.sharedMaterial = CreatePlayPhysicsMaterial();

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1f;

            root.AddComponent<BallTarget>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);

            var so = new SerializedObject(prefab.GetComponent<BallTarget>());
            so.FindProperty("coinPickupPrefab").objectReferenceValue = coinPickupPrefab;
            so.ApplyModifiedPropertiesWithoutUndo();

            return prefab;
        }

        private static GameObject BuildFallingBlockPrefab()
        {
            const string path = PrefabsFolder + "/FallingBlock.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "FallingBlock";
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Block", new Color(0.55f, 0.4f, 0.75f));

            var collider = root.GetComponent<BoxCollider>();
            collider.isTrigger = true;

            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            root.AddComponent<FallingBlockTarget>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildSnakeSegmentPrefab()
        {
            const string path = PrefabsFolder + "/SnakeSegment.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "SnakeSegment";
            root.transform.localScale = Vector3.one * 0.55f;
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Snake", new Color(0.3f, 0.8f, 0.5f));

            var collider = root.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            root.AddComponent<SnakeSegment>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildBossProjectilePrefab()
        {
            const string path = PrefabsFolder + "/BossProjectile.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "BossProjectile";
            root.transform.localScale = Vector3.one * 0.35f;
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_BossProjectile", new Color(0.95f, 0.2f, 0.6f));

            var collider = root.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            root.AddComponent<BossProjectile>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildBossPrefab()
        {
            const string path = PrefabsFolder + "/Boss.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "Boss";
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Boss", new Color(0.6f, 0.6f, 0.6f));

            var collider = root.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            root.AddComponent<BossTarget>();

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

        private static void BuildGameScene(
            GameObject playerPrefab,
            GameObject ballPrefab,
            GameObject blockPrefab,
            GameObject snakeSegmentPrefab,
            GameObject bossPrefab,
            GameObject bossProjectilePrefab,
            GameObject coinPickupPrefab,
            GameObject powerUpPickupPrefab)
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

            var playMaterial = CreatePlayPhysicsMaterial();

            var groundGo = GameObject.CreatePrimitive(PrimitiveType.Plane);
            groundGo.name = "Ground";
            groundGo.transform.position = new Vector3(0f, -1f, 2f);
            groundGo.transform.localScale = new Vector3(0.8f, 1f, 1.6f);
            groundGo.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Ground", new Color(0.3f, 0.75f, 0.35f));
            groundGo.GetComponent<MeshCollider>().sharedMaterial = playMaterial;

            CreateWall("WallLeft", new Vector3(-(HalfRangeX + 0.4f), 3f, 2f), playMaterial);
            CreateWall("WallRight", new Vector3(HalfRangeX + 0.4f, 3f, 2f), playMaterial);

            if (playerPrefab != null)
            {
                var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
                playerInstance.transform.position = new Vector3(0f, -0.5f, 0f);
            }

            var ballsSpawnerGo = new GameObject("BouncingBallsSpawner");
            var ballsSpawner = ballsSpawnerGo.AddComponent<BouncingBallsSpawner>();
            var ballsSo = new SerializedObject(ballsSpawner);
            ballsSo.FindProperty("ballPrefab").objectReferenceValue = ballPrefab != null ? ballPrefab.GetComponent<BallTarget>() : null;
            ballsSo.FindProperty("halfRangeX").floatValue = HalfRangeX;
            ballsSo.ApplyModifiedPropertiesWithoutUndo();

            var blocksSpawnerGo = new GameObject("FallingBlocksSpawner");
            var blocksSpawner = blocksSpawnerGo.AddComponent<FallingBlocksSpawner>();
            var blocksSo = new SerializedObject(blocksSpawner);
            blocksSo.FindProperty("blockPrefab").objectReferenceValue = blockPrefab != null ? blockPrefab.GetComponent<FallingBlockTarget>() : null;
            blocksSo.FindProperty("coinPickupPrefab").objectReferenceValue = coinPickupPrefab;
            blocksSo.FindProperty("powerUpPickupPrefab").objectReferenceValue = powerUpPickupPrefab;
            blocksSo.FindProperty("halfRangeX").floatValue = HalfRangeX;
            blocksSo.ApplyModifiedPropertiesWithoutUndo();

            var snakeSpawnerGo = new GameObject("SnakeSpawner");
            var snakeSpawner = snakeSpawnerGo.AddComponent<SnakeSpawner>();
            var snakeSo = new SerializedObject(snakeSpawner);
            snakeSo.FindProperty("segmentPrefab").objectReferenceValue = snakeSegmentPrefab != null ? snakeSegmentPrefab.GetComponent<SnakeSegment>() : null;
            snakeSo.FindProperty("coinPickupPrefab").objectReferenceValue = coinPickupPrefab;
            snakeSo.FindProperty("powerUpPickupPrefab").objectReferenceValue = powerUpPickupPrefab;
            snakeSo.ApplyModifiedPropertiesWithoutUndo();

            var bossSpawnerGo = new GameObject("BossSpawner");
            var bossSpawner = bossSpawnerGo.AddComponent<BossSpawner>();
            var bossSo = new SerializedObject(bossSpawner);
            bossSo.FindProperty("bossPrefab").objectReferenceValue = bossPrefab != null ? bossPrefab.GetComponent<BossTarget>() : null;
            bossSo.FindProperty("projectilePrefab").objectReferenceValue = bossProjectilePrefab;
            bossSo.FindProperty("minionBallPrefab").objectReferenceValue = ballPrefab != null ? ballPrefab.GetComponent<BallTarget>() : null;
            bossSo.FindProperty("halfRangeX").floatValue = HalfRangeX;
            bossSo.ApplyModifiedPropertiesWithoutUndo();

            var canvasGo = CreateHudCanvas(out var levelEndPanel);

            var levelManagerGo = new GameObject("LevelManager");
            var levelManager = levelManagerGo.AddComponent<LevelManager>();
            var lmSo = new SerializedObject(levelManager);
            lmSo.FindProperty("ballsSpawner").objectReferenceValue = ballsSpawner;
            lmSo.FindProperty("blocksSpawner").objectReferenceValue = blocksSpawner;
            lmSo.FindProperty("snakeSpawner").objectReferenceValue = snakeSpawner;
            lmSo.FindProperty("bossSpawner").objectReferenceValue = bossSpawner;
            lmSo.FindProperty("levelEndPanel").objectReferenceValue = levelEndPanel;
            lmSo.ApplyModifiedPropertiesWithoutUndo();

            var coinWalletGo = new GameObject("CoinWallet");
            coinWalletGo.AddComponent<CoinWallet>();

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();

            EditorSceneManager.SaveScene(scene, GameScenePath);
        }

        private static void CreateWall(string name, Vector3 position, PhysicsMaterial material)
        {
            var wallGo = new GameObject(name) { transform = { position = position } };
            var collider = wallGo.AddComponent<BoxCollider>();
            collider.size = new Vector3(0.5f, 10f, 6f);
            collider.sharedMaterial = material;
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

        private static GameObject CreateHudCanvas(out LevelEndPanel levelEndPanel)
        {
            var canvasGo = new GameObject("HudCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 2400f);
            canvasGo.AddComponent<GraphicRaycaster>();

            var levelText = CreateUiText(canvasGo.transform, "LevelText", new Vector2(0f, 1f), new Vector2(160f, -60f), 48, TextAnchor.UpperLeft);
            var livesText = CreateUiText(canvasGo.transform, "LivesText", new Vector2(0f, 1f), new Vector2(160f, -140f), 40, TextAnchor.UpperLeft);
            var coinsText = CreateUiText(canvasGo.transform, "CoinsText", new Vector2(1f, 1f), new Vector2(-160f, -60f), 40, TextAnchor.UpperRight);

            var hud = canvasGo.AddComponent<HudController>();
            var hudSo = new SerializedObject(hud);
            hudSo.FindProperty("levelText").objectReferenceValue = levelText;
            hudSo.FindProperty("livesText").objectReferenceValue = livesText;
            hudSo.FindProperty("coinsText").objectReferenceValue = coinsText;
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            var panelGo = new GameObject("LevelEndPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            var panelRect = panelGo.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            var panelImage = panelGo.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.75f);

            var titleText = CreateUiText(panelGo.transform, "TitleText", new Vector2(0.5f, 0.6f), Vector2.zero, 64, TextAnchor.MiddleCenter);
            var endCoinsText = CreateUiText(panelGo.transform, "CoinsText", new Vector2(0.5f, 0.5f), Vector2.zero, 40, TextAnchor.MiddleCenter);

            var buttonGo = new GameObject("ActionButton");
            buttonGo.transform.SetParent(panelGo.transform, false);
            var buttonRect = buttonGo.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.4f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.4f);
            buttonRect.sizeDelta = new Vector2(320f, 110f);
            var buttonImage = buttonGo.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.75f, 0.35f);
            var button = buttonGo.AddComponent<Button>();

            var buttonText = CreateUiText(buttonGo.transform, "Text", Vector2.zero, Vector2.zero, 36, TextAnchor.MiddleCenter);
            var buttonTextRect = buttonText.GetComponent<RectTransform>();
            buttonTextRect.anchorMin = Vector2.zero;
            buttonTextRect.anchorMax = Vector2.one;
            buttonTextRect.offsetMin = Vector2.zero;
            buttonTextRect.offsetMax = Vector2.zero;
            buttonText.text = "Devam";

            panelGo.SetActive(false);

            levelEndPanel = canvasGo.AddComponent<LevelEndPanel>();
            var lepSo = new SerializedObject(levelEndPanel);
            lepSo.FindProperty("root").objectReferenceValue = panelGo;
            lepSo.FindProperty("titleText").objectReferenceValue = titleText;
            lepSo.FindProperty("coinsText").objectReferenceValue = endCoinsText;
            lepSo.FindProperty("actionButton").objectReferenceValue = button;
            lepSo.FindProperty("actionButtonText").objectReferenceValue = buttonText;
            lepSo.ApplyModifiedPropertiesWithoutUndo();

            return canvasGo;
        }

        private static Text CreateUiText(Transform parent, string name, Vector2 anchor, Vector2 anchoredPosition, int fontSize, TextAnchor alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(600f, 90f);

            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = name;
            return text;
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
