using System.IO;
using BallBallSlice.Core;
using BallBallSlice.Equipment;
using BallBallSlice.Equipment.Weapons;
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
        private const string TexturesFolder = "Assets/_Game/Art/Textures";

        private const string BootScenePath = ScenesFolder + "/Boot.unity";
        private const string MainMenuScenePath = ScenesFolder + "/MainMenu.unity";
        private const string GameScenePath = ScenesFolder + "/Game.unity";
        private const string CharacterScenePath = ScenesFolder + "/Character.unity";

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
            BuildCharacterScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true),
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(GameScenePath, true),
                new EditorBuildSettingsScene(CharacterScenePath, true)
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

        // Kenney Pattern Pack'teki (CC0, bkz. ASSETS.md) siyah-beyaz desenleri renk uzerine
        // dokuyarak ("renkli sekiller + siyah zemin") flat/stilize bir gorunum veriyor - ayri bir
        // shader/transparanlik kurulumu gerekmiyor, URP Lit zaten texture*color carpiyor.
        private static Material CreateColorMaterial(string name, Color color, string texturePath, float tiling)
        {
            var material = CreateColorMaterial(name, color);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            material.mainTexture = texture;
            material.mainTextureScale = new Vector2(tiling, tiling);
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

            var root = new GameObject("Player");
            root.tag = "Player";

            var capsuleCollider = root.AddComponent<CapsuleCollider>();
            capsuleCollider.isTrigger = true;
            capsuleCollider.height = 2f;
            capsuleCollider.radius = 0.4f;

            BuildPlayerVisual(root.transform);
            BuildWeaponHolder(root.transform);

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

            var ulti = root.AddComponent<UltimateController>();
            var ultiSo = new SerializedObject(ulti);
            ultiSo.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab.GetComponent<Bullet>();
            ultiSo.FindProperty("firePoint").objectReferenceValue = firePoint;
            ultiSo.FindProperty("halfRangeX").floatValue = HalfRangeX;
            ultiSo.ApplyModifiedPropertiesWithoutUndo();

            var drone = root.AddComponent<DroneController>();
            var droneSo = new SerializedObject(drone);
            droneSo.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab.GetComponent<Bullet>();
            droneSo.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private const string PlayerCharacterFolder = "Assets/_Game/Art/Characters/Player";

        // Kenney "Animated Characters Protagonists" modelini (CC0, bkz. ASSETS.md) kusanir;
        // asset(ler) herhangi bir nedenle eksikse (orn. silinmis) build'i kirmamak icin eski
        // prosedurel capsule'a geri duser.
        private static void BuildPlayerVisual(Transform parent)
        {
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerCharacterFolder + "/character-medium.fbx");
            if (modelAsset == null)
            {
                var fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fallback.name = "PlayerVisual";
                fallback.transform.SetParent(parent, false);
                fallback.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
                fallback.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial("Mat_Player", new Color(0.2f, 0.7f, 1f));
                Object.DestroyImmediate(fallback.GetComponent<Collider>());
                return;
            }

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, parent);
            visual.name = "PlayerVisual";
            visual.transform.localPosition = new Vector3(0f, -1f, 0f);
            visual.transform.localRotation = Quaternion.identity;

            foreach (var col in visual.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(col);
            }

            var skin = AssetDatabase.LoadAssetAtPath<Texture2D>(PlayerCharacterFolder + "/adventurer.png");
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader) { mainTexture = skin };

            var skinnedRenderers = visual.GetComponentsInChildren<SkinnedMeshRenderer>();
            var meshRenderers = visual.GetComponentsInChildren<MeshRenderer>();
            Debug.Log($"BuildPlayerVisual: skin={(skin != null)} skinnedRenderers={skinnedRenderers.Length} meshRenderers={meshRenderers.Length}");

            // Submesh sayisi kadar slot olabilir (hepsi bos kalirsa Unity pembe "missing material"
            // gosteriyordu) - tek bir sharedMaterial yerine TUM slotlari ayni materyalle dolduruyoruz.
            foreach (var renderer in skinnedRenderers)
            {
                var slots = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                for (var i = 0; i < slots.Length; i++)
                {
                    slots[i] = material;
                }

                renderer.sharedMaterials = slots;
            }

            foreach (var renderer in meshRenderers)
            {
                var slots = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                for (var i = 0; i < slots.Length; i++)
                {
                    slots[i] = material;
                }

                renderer.sharedMaterials = slots;
            }

            // NOT: Ayri FBX'lerden klipleri tek bir Animation bilesenine Animation.AddClip ile
            // eklemek "Source and Destination Types do not match" hatasi veriyordu (muhtemelen
            // model ile animasyon-only FBX'lerin transform hiyerarsisi tam eslesmiyor, bkz.
            // DECISIONS.md) - bu yuzden runtime Animation component yerine, idle klibinin ilk
            // karesini AnimationClip.SampleAnimation ile DOGRUDAN pozlara uyguluyoruz: calisirsa
            // en azindan T-pose yerine duzgun duran statik bir poz elde ediyoruz, calismazsa (hic
            // kemik eslesmezse) sessizce hicbir sey degismiyor (hata firlatmiyor).
            var idleClip = LoadClip("idle");
            if (idleClip != null)
            {
                idleClip.SampleAnimation(visual, 0f);
            }
        }

        private static AnimationClip LoadClip(string clipName)
        {
            var fbxPath = PlayerCharacterFolder + "/Animations/" + clipName + ".fbx";
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (asset is AnimationClip clip)
                {
                    return clip;
                }
            }

            return null;
        }

        private const string WeaponsFolder = "Assets/_Game/Art/Weapons";

        // Kenney Blaster Kit'ten (CC0, bkz. ASSETS.md) 6 silah turune birer model secildi; hepsi
        // ayni "colormap" dokusunu paylasiyor (parcalar UV'de onceden renklendirilmis, materyale
        // ayrica renk carpmaya gerek yok). Hangisinin gosterilecegi runtime'da (kusanilan silaha
        // gore) WeaponVisual tarafindan secilir.
        private static void BuildWeaponHolder(Transform parent)
        {
            var weaponMaterial = CreateColorMaterial("Mat_Weapons", Color.white, WeaponsFolder + "/colormap.png", 1f);

            var holderGo = new GameObject("WeaponHold");
            holderGo.transform.SetParent(parent, false);
            holderGo.transform.localPosition = new Vector3(0.35f, 0.9f, 0.1f);

            var weaponTypes = new[]
            {
                WeaponType.Classic, WeaponType.Shotgun, WeaponType.Boomerang,
                WeaponType.Saw, WeaponType.Rocket, WeaponType.Laser
            };
            var weaponFiles = new[] { "blaster-a", "blaster-h", "blaster-o", "blaster-k", "blaster-b", "blaster-f" };

            var visual = holderGo.AddComponent<WeaponVisual>();
            var so = new SerializedObject(visual);
            var entriesProp = so.FindProperty("entries");
            entriesProp.arraySize = weaponTypes.Length;

            for (var i = 0; i < weaponTypes.Length; i++)
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(WeaponsFolder + "/" + weaponFiles[i] + ".fbx");
                var element = entriesProp.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("type").enumValueIndex = (int)weaponTypes[i];
                element.FindPropertyRelative("model").objectReferenceValue = model;
            }

            so.FindProperty("sharedMaterial").objectReferenceValue = weaponMaterial;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject BuildBallPrefab(GameObject coinPickupPrefab)
        {
            const string path = PrefabsFolder + "/BallTarget.prefab";

            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "BallTarget";
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(
                "Mat_Ball", new Color(0.9f, 0.3f, 0.3f), TexturesFolder + "/ball_hex.png", 2f);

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
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(
                "Mat_Block", new Color(0.55f, 0.4f, 0.75f), TexturesFolder + "/block_brick.png", 1f);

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
            root.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(
                "Mat_Snake", new Color(0.3f, 0.8f, 0.5f), TexturesFolder + "/snake_scale.png", 1f);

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

            var canvasGo = new GameObject("MenuCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 2400f);
            canvasGo.AddComponent<GraphicRaycaster>();

            CreateUiText(canvasGo.transform, "TitleText", new Vector2(0.5f, 0.75f), Vector2.zero, 90, TextAnchor.MiddleCenter).text = "BALL BALL SLICE";

            BuildMenuButton(canvasGo.transform, "BATTLE", new Vector2(0f, -120f), new Color(0.2f, 0.75f, 0.35f), GameScenePath);
            BuildMenuButton(canvasGo.transform, "KARAKTER", new Vector2(0f, -320f), new Color(0.3f, 0.5f, 0.85f), CharacterScenePath);

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void BuildMenuButton(Transform canvasTransform, string label, Vector2 anchoredPosition, Color color, string targetScenePath)
        {
            var buttonGo = new GameObject(label + "Button");
            buttonGo.transform.SetParent(canvasTransform, false);
            var rect = buttonGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(420f, 140f);

            var image = buttonGo.AddComponent<Image>();
            image.color = color;
            var button = buttonGo.AddComponent<Button>();

            var text = CreateUiText(buttonGo.transform, "Text", Vector2.zero, Vector2.zero, 44, TextAnchor.MiddleCenter);
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            text.text = label;

            var loader = buttonGo.AddComponent<SceneLoadButton>();
            var so = new SerializedObject(loader);
            so.FindProperty("button").objectReferenceValue = button;
            so.FindProperty("sceneName").stringValue = Path.GetFileNameWithoutExtension(targetScenePath);
            so.ApplyModifiedPropertiesWithoutUndo();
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
            groundGo.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(
                "Mat_Ground", new Color(0.3f, 0.75f, 0.35f), TexturesFolder + "/ground_checker.png", 6f);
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

        private static void BuildCharacterScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = CreateCamera(new Color(0.1f, 0.12f, 0.2f));
            cameraGo.transform.position = new Vector3(0f, 0.2f, -5f);

            var lightGo = new GameObject("DirectionalLight");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            var previewAnchor = new GameObject("PreviewAnchor").transform;
            previewAnchor.position = new Vector3(0f, 0.3f, 0f);

            var coinWalletGo = new GameObject("CoinWallet");
            coinWalletGo.AddComponent<CoinWallet>();

            var canvasGo = new GameObject("CharacterCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 2400f);
            canvasGo.AddComponent<GraphicRaycaster>();

            BuildMenuButton(canvasGo.transform, "GERI", new Vector2(-370f, 1120f), new Color(0.5f, 0.2f, 0.25f), MainMenuScenePath);
            var backButtonGo = canvasGo.transform.Find("GERIButton");
            if (backButtonGo != null)
            {
                var backRect = (RectTransform)backButtonGo;
                backRect.sizeDelta = new Vector2(220f, 110f);
            }

            var coinsText = CreateUiText(canvasGo.transform, "CoinsText", new Vector2(1f, 1f), new Vector2(-160f, -60f), 36, TextAnchor.UpperRight);
            var coinsDisplayGo = new GameObject("CoinsDisplay");
            coinsDisplayGo.transform.SetParent(canvasGo.transform, false);
            var coinsDisplay = coinsDisplayGo.AddComponent<CoinsDisplay>();
            var coinsSo = new SerializedObject(coinsDisplay);
            coinsSo.FindProperty("coinsText").objectReferenceValue = coinsText;
            coinsSo.ApplyModifiedPropertiesWithoutUndo();

            var statsText = CreateUiText(canvasGo.transform, "StatsText", new Vector2(1f, 1f), new Vector2(-40f, -170f), 26, TextAnchor.UpperRight);
            statsText.GetComponent<RectTransform>().sizeDelta = new Vector2(540f, 520f);
            statsText.horizontalOverflow = HorizontalWrapMode.Wrap;
            statsText.alignment = TextAnchor.UpperRight;

            // Alt panel (sekmeler + kaydirmali item listesi); ustteki bosluk kamera 3D onizlemesinin
            // gorunmesini sagliyor (bkz. PROMPT S5 "3D onizleme: donen karakter").
            var panelGo = new GameObject("BottomPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            var panelRect = panelGo.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 0f);
            panelRect.anchorMax = new Vector2(1f, 0.6f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            panelGo.AddComponent<Image>().color = new Color(0.07f, 0.08f, 0.12f, 0.92f);

            var tabsGo = new GameObject("TabsContainer");
            tabsGo.transform.SetParent(panelGo.transform, false);
            var tabsRect = tabsGo.AddComponent<RectTransform>();
            tabsRect.anchorMin = new Vector2(0f, 1f);
            tabsRect.anchorMax = new Vector2(1f, 1f);
            tabsRect.pivot = new Vector2(0.5f, 1f);
            tabsRect.sizeDelta = new Vector2(0f, 100f);
            var tabsLayout = tabsGo.AddComponent<HorizontalLayoutGroup>();
            tabsLayout.childAlignment = TextAnchor.MiddleCenter;
            tabsLayout.spacing = 6f;
            tabsLayout.padding = new RectOffset(10, 10, 6, 6);

            var slotTitleText = CreateUiText(panelGo.transform, "SlotTitleText", new Vector2(0.5f, 1f), new Vector2(0f, -110f), 36, TextAnchor.MiddleCenter);

            var scrollViewGo = new GameObject("ScrollView");
            scrollViewGo.transform.SetParent(panelGo.transform, false);
            var scrollRect = scrollViewGo.AddComponent<RectTransform>();
            scrollRect.anchorMin = new Vector2(0f, 0f);
            scrollRect.anchorMax = new Vector2(1f, 1f);
            scrollRect.offsetMin = new Vector2(20f, 20f);
            scrollRect.offsetMax = new Vector2(-20f, -170f);
            var scroll = scrollViewGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;

            var viewportGo = new GameObject("Viewport");
            viewportGo.transform.SetParent(scrollViewGo.transform, false);
            var viewportRect = viewportGo.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;
            viewportGo.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            viewportGo.AddComponent<Mask>().showMaskGraphic = false;

            var contentGo = new GameObject("Content");
            contentGo.transform.SetParent(viewportGo.transform, false);
            var contentRect = contentGo.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            var contentLayout = contentGo.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 12f;
            contentLayout.childControlHeight = false;
            contentLayout.childControlWidth = true;
            contentLayout.childForceExpandHeight = false;
            contentLayout.childForceExpandWidth = true;
            var contentFitter = contentGo.AddComponent<ContentSizeFitter>();
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewportRect;
            scroll.content = contentRect;

            var controller = canvasGo.AddComponent<CharacterScreenController>();
            var controllerSo = new SerializedObject(controller);
            controllerSo.FindProperty("tabsContainer").objectReferenceValue = tabsRect;
            controllerSo.FindProperty("listContent").objectReferenceValue = contentRect;
            controllerSo.FindProperty("slotTitleText").objectReferenceValue = slotTitleText;
            controllerSo.FindProperty("statsText").objectReferenceValue = statsText;
            controllerSo.FindProperty("previewAnchor").objectReferenceValue = previewAnchor;
            controllerSo.ApplyModifiedPropertiesWithoutUndo();

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();

            EditorSceneManager.SaveScene(scene, CharacterScenePath);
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

            BuildUltiButton(canvasGo.transform);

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

        private static void BuildUltiButton(Transform canvasTransform)
        {
            var buttonGo = new GameObject("UltiButton");
            buttonGo.transform.SetParent(canvasTransform, false);
            var rect = buttonGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 160f);
            rect.sizeDelta = new Vector2(190f, 190f);

            var image = buttonGo.AddComponent<Image>();
            image.color = new Color(0.35f, 0.35f, 0.4f);
            var button = buttonGo.AddComponent<Button>();

            var text = CreateUiText(buttonGo.transform, "Text", Vector2.zero, Vector2.zero, 34, TextAnchor.MiddleCenter);
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            text.text = "0%";

            var controller = buttonGo.AddComponent<UltiButtonController>();
            var so = new SerializedObject(controller);
            so.FindProperty("button").objectReferenceValue = button;
            so.FindProperty("fillText").objectReferenceValue = text;
            so.FindProperty("fillImage").objectReferenceValue = image;
            so.ApplyModifiedPropertiesWithoutUndo();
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
