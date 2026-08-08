using System.IO;
using System.Linq;
using Petalpals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Petalpals.EditorTools
{
    public static class ProjectBootstrap
    {
        private const string FarmScenePath = "Assets/Scenes/FarmScene.unity";

        [MenuItem("Petalpals/Build Part 1 Foundation")]
        public static void Generate()
        {
            ConfigureProject();
            ImportPixelArt();

            Tile grass = CreateOrUpdateTile(
                "Assets/Tiles/Grass.asset",
                "Assets/Art/Environment/grass_tile.png",
                Tile.ColliderType.None
            );
            Tile soil = CreateOrUpdateTile(
                "Assets/Tiles/Soil.asset",
                "Assets/Art/Environment/soil_tile.png",
                Tile.ColliderType.None
            );
            Tile path = CreateOrUpdateTile(
                "Assets/Tiles/Path.asset",
                "Assets/Art/Environment/path_tile.png",
                Tile.ColliderType.None
            );
            Tile fence = CreateOrUpdateTile(
                "Assets/Tiles/Fence.asset",
                "Assets/Art/Environment/fence_tile.png",
                Tile.ColliderType.Grid
            );

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "FarmScene";

            GameObject farmRoot = new GameObject("Farm Foundation");
            GameObject gridObject = new GameObject("Farm Tilemaps", typeof(Grid));
            gridObject.transform.SetParent(farmRoot.transform);

            Tilemap ground = CreateTilemap("Ground", gridObject.transform, 0);
            Tilemap soilLayer = CreateTilemap("Soil", gridObject.transform, 1);
            Tilemap pathLayer = CreateTilemap("Paths", gridObject.transform, 2);
            Tilemap fenceLayer = CreateTilemap("Fences", gridObject.transform, 3);
            fenceLayer.gameObject.AddComponent<TilemapCollider2D>();

            PaintFarm(ground, soilLayer, pathLayer, fenceLayer, grass, soil, path, fence);

            GameObject player = CreatePlayer(farmRoot.transform);
            Camera camera = CreateCamera(player.transform);
            CreateHud(farmRoot.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, FarmScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(FarmScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!Application.isBatchMode)
            {
                RenderFarmPreview(camera);
            }
            Debug.Log("[PETALPALS] Part 1 foundation generated: farm Tilemap, player movement, camera, crop art, and organized folders.");
        }

        private static void ConfigureProject()
        {
            PlayerSettings.companyName = "Eneida Escobar";
            PlayerSettings.productName = "Petalpals";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.colorSpace = ColorSpace.Gamma;

            EditorSettings.serializationMode = SerializationMode.ForceText;

            string codePath = @"C:\Microsoft VS Code\Code.exe";
            if (File.Exists(codePath))
            {
                EditorPrefs.SetString("kScriptsDefaultApp", codePath);
                Debug.Log("[PETALPALS] Visual Studio Code configured as the external script editor.");
            }
            else
            {
                Debug.LogWarning("[PETALPALS] VS Code was not found at the expected path.");
            }
        }

        private static void ImportPixelArt()
        {
            string[] paths =
            {
                "Assets/Art/Environment/grass_tile.png",
                "Assets/Art/Environment/soil_tile.png",
                "Assets/Art/Environment/path_tile.png",
                "Assets/Art/Environment/fence_tile.png",
                "Assets/Art/Crops/PetalpalsStarterCrops.png",
                "Assets/Art/Crops/corn.png",
                "Assets/Art/Crops/strawberry.png",
                "Assets/Art/Crops/carrot.png",
                "Assets/Art/Crops/pumpkin.png",
                "Assets/Art/Crops/turnip.png"
            };

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            foreach (string path in paths)
            {
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    throw new FileNotFoundException("Missing pixel-art source asset.", path);
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 16f;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
        }

        private static Tile CreateOrUpdateTile(string assetPath, string spritePath, Tile.ColliderType colliderType)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                throw new FileNotFoundException("Could not load sprite for Tile.", spritePath);
            }

            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(assetPath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, assetPath);
            }

            tile.sprite = sprite;
            tile.color = Color.white;
            tile.colliderType = colliderType;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        private static Tilemap CreateTilemap(string name, Transform parent, int sortingOrder)
        {
            GameObject layer = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            layer.transform.SetParent(parent);
            TilemapRenderer renderer = layer.GetComponent<TilemapRenderer>();
            renderer.sortingOrder = sortingOrder;
            return layer.GetComponent<Tilemap>();
        }

        private static void PaintFarm(
            Tilemap ground,
            Tilemap soilLayer,
            Tilemap pathLayer,
            Tilemap fenceLayer,
            Tile grass,
            Tile soil,
            Tile path,
            Tile fence
        )
        {
            for (int x = -12; x <= 12; x++)
            {
                for (int y = -8; y <= 8; y++)
                {
                    ground.SetTile(new Vector3Int(x, y, 0), grass);
                }
            }

            for (int x = -10; x <= 10; x++)
            {
                if (x >= -2 && x <= 2)
                {
                    continue;
                }

                for (int y = -4; y <= 3; y++)
                {
                    soilLayer.SetTile(new Vector3Int(x, y, 0), soil);
                }
            }

            for (int y = -7; y <= 7; y++)
            {
                pathLayer.SetTile(new Vector3Int(-1, y, 0), path);
                pathLayer.SetTile(new Vector3Int(0, y, 0), path);
                pathLayer.SetTile(new Vector3Int(1, y, 0), path);
            }

            for (int x = -12; x <= 12; x++)
            {
                fenceLayer.SetTile(new Vector3Int(x, -8, 0), fence);
                fenceLayer.SetTile(new Vector3Int(x, 8, 0), fence);
            }

            for (int y = -7; y <= 7; y++)
            {
                fenceLayer.SetTile(new Vector3Int(-12, y, 0), fence);
                fenceLayer.SetTile(new Vector3Int(12, y, 0), fence);
            }
        }

        private static GameObject CreatePlayer(Transform parent)
        {
            Sprite playerSprite = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Characters/FarmerOptions.png")
                .OfType<Sprite>()
                .FirstOrDefault(sprite => sprite.name == "Boy_Down_Idle")
                ?? AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Characters/FarmerOptions.png").OfType<Sprite>().FirstOrDefault();
            if (playerSprite == null)
            {
                throw new FileNotFoundException("Farmer sprite sheet failed to import.");
            }

            GameObject player = new GameObject(
                "Player",
                typeof(SpriteRenderer),
                typeof(Rigidbody2D),
                typeof(BoxCollider2D),
                typeof(PlayerMovement)
            );
            player.transform.SetParent(parent);
            player.transform.position = new Vector3(0f, -4.5f, 0f);

            SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
            renderer.sprite = playerSprite;
            renderer.sortingOrder = 10;

            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            BoxCollider2D collider = player.GetComponent<BoxCollider2D>();
            collider.size = new Vector2(0.62f, 0.78f);
            collider.offset = new Vector2(0f, -0.08f);
            return player;
        }

        private static Camera CreateCamera(Transform target)
        {
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, -2.5f, -10f);

            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.backgroundColor = new Color32(47, 70, 61, 255);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.nearClipPlane = -1f;
            camera.farClipPlane = 20f;

            CameraFollow follow = cameraObject.GetComponent<CameraFollow>();
            follow.SetTarget(target);
            return camera;
        }

        private static void CreateHud(Transform parent)
        {
            GameObject canvasObject = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(parent);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            CreateText(
                canvas.transform,
                "Title",
                "PETALPALS",
                new Vector2(24f, -20f),
                new Vector2(700f, 56f),
                30,
                FontStyle.Bold
            );
            CreateText(
                canvas.transform,
                "Instructions",
                "Move with WASD or the arrow keys",
                new Vector2(26f, -66f),
                new Vector2(600f, 44f),
                20,
                FontStyle.Normal
            );
        }

        private static void CreateText(
            Transform parent,
            string name,
            string value,
            Vector2 anchoredPosition,
            Vector2 size,
            int fontSize,
            FontStyle style
        )
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
            textObject.transform.SetParent(parent);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            Text text = textObject.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAnchor.UpperLeft;
            text.color = new Color32(255, 246, 216, 255);

            Outline outline = textObject.GetComponent<Outline>();
            outline.effectColor = new Color(0.12f, 0.12f, 0.12f, 0.8f);
            outline.effectDistance = new Vector2(2f, -2f);
        }

        private static void RenderFarmPreview(Camera camera)
        {
            const int width = 960;
            const int height = 540;
            Vector3 originalPosition = camera.transform.position;
            float originalSize = camera.orthographicSize;

            RenderTexture renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);

            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographicSize = 9.6f;
            camera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;
            camera.Render();

            screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            screenshot.Apply();

            string outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "FarmScenePreview.png"));
            File.WriteAllBytes(outputPath, screenshot.EncodeToPNG());

            camera.targetTexture = null;
            camera.transform.position = originalPosition;
            camera.orthographicSize = originalSize;
            RenderTexture.active = null;
            Object.DestroyImmediate(screenshot);
            Object.DestroyImmediate(renderTexture);
            Debug.Log("[PETALPALS] Farm scene preview written to " + outputPath);
        }
    }
}
