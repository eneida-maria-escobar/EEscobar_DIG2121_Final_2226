using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Petalpals;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Petalpals.EditorTools
{
    public static class Parts2And3Bootstrap
    {
        private const string ScenePath = "Assets/Scenes/FarmScene.unity";
        private const string CropSheetPath = "Assets/Art/Crops/PetalpalsStarterCrops.png";
        private const string PetalpalSheetPath = "Assets/Art/Characters/PetalpalsAnimalSheet.png";
        private const string FarmerOptionsPath = "Assets/Art/Characters/FarmerOptions.png";
        private const string TownsfolkSheetPath = "Assets/Art/Characters/TownsfolkSheet.png";

        [MenuItem("Petalpals/Build Parts 2 and 3 Complete Loop")]
        public static void Generate()
        {
            ProjectBootstrap.Generate();
            ImportGameplaySprites();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject oldHud = GameObject.Find("HUD");
            if (oldHud != null)
            {
                UnityEngine.Object.DestroyImmediate(oldHud);
            }

            CropDefinition[] definitions = CreateCropDefinitions();
            GameObject playerObject = GameObject.Find("Player");
            if (playerObject == null)
            {
                throw new InvalidOperationException("Part 1 Player object was not found.");
            }

            PlayerMovement movement = playerObject.GetComponent<PlayerMovement>();
            SpriteRenderer playerRenderer = playerObject.GetComponent<SpriteRenderer>();
            Sprite[] boyFrames = FindFarmerFrames("Boy");
            Sprite[] girlFrames = FindFarmerFrames("Girl");
            Sprite idle = boyFrames[0];
            playerRenderer.sprite = idle;
            playerRenderer.sortingOrder = 20;
            PlayerPixelAnimator animator = playerObject.GetComponent<PlayerPixelAnimator>();
            if (animator == null)
            {
                animator = playerObject.AddComponent<PlayerPixelAnimator>();
            }
            animator.Configure(boyFrames);

            GameObject systems = new GameObject("Part 2 and 3 Gameplay Systems");
            systems.transform.SetParent(GameObject.Find("Farm Foundation").transform);
            FarmPlot[] plots = CreateFarmPlots(systems.transform);
            CreateVillageShop(systems.transform);

            FarmerChoiceController farmerChoice = systems.AddComponent<FarmerChoiceController>();
            farmerChoice.Configure(
                movement,
                animator,
                boyFrames,
                girlFrames
            );

            PetalpalsGameController controller = systems.AddComponent<PetalpalsGameController>();
            controller.Configure(movement, farmerChoice, definitions, plots, 5f, 5, 50, 40);

            TownsfolkStoryController story = systems.AddComponent<TownsfolkStoryController>();
            story.Configure(
                movement,
                farmerChoice,
                controller,
                AssetDatabase.LoadAssetAtPath<Texture2D>(TownsfolkSheetPath)
            );

            CameraFollow follow = UnityEngine.Object.FindObjectOfType<CameraFollow>();
            if (follow != null)
            {
                follow.SetTarget(playerObject.transform);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!Application.isBatchMode)
            {
                RenderPreview();
            }
            Parts2And3Verifier.Verify();
            Part4Verifier.Verify();
            Debug.Log("[PETALPALS] Parts 1 through 4 generated: farm loop, economy, Petalpals, inheritance story, and four milestone-aware townsfolk.");
        }

        [MenuItem("Petalpals/Build Windows Playable")]
        public static void BuildWindowsPlayable()
        {
            string outputDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Windows"));
            Directory.CreateDirectory(outputDirectory);
            string executablePath = Path.Combine(outputDirectory, "Petalpals.exe");
            BuildReport report = BuildPipeline.BuildPlayer(
                EditorBuildSettings.scenes,
                executablePath,
                BuildTarget.StandaloneWindows64,
                BuildOptions.None
            );

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Windows build failed: " + report.summary.result);
            }

            Debug.Log("[PETALPALS] Windows playable built at " + executablePath);
        }

        private static void ImportGameplaySprites()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureMultipleSpriteSheet(PetalpalSheetPath, BuildPetalpalMetadata(), 24f);
            ConfigureFarmerSpriteSheet(FarmerOptionsPath, BuildFarmerOptionsMetadata());
            ConfigureMultipleSpriteSheet(CropSheetPath, BuildCropMetadata());
            ConfigureSingleSpriteTexture(TownsfolkSheetPath);
        }

        private static void ConfigureSingleSpriteTexture(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException("Townsfolk sprite sheet is missing.", path);
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 24f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        private static void ConfigureMultipleSpriteSheet(string path, SpriteMetaData[] metadata, float pixelsPerUnit = 16f)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException("Gameplay sprite sheet is missing.", path);
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
#pragma warning disable CS0618
            importer.spritesheet = metadata;
#pragma warning restore CS0618
            importer.SaveAndReimport();
        }

        private static void ConfigureFarmerSpriteSheet(string path, SpriteMetaData[] metadata)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException("Texture importer was not found for " + path);
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 24f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();

            SpriteDataProviderFactories factories = new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider dataProvider = factories.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            SpriteRect[] spriteRects = metadata.Select(item => new SpriteRect
            {
                name = item.name,
                rect = item.rect,
                pivot = item.pivot,
                alignment = (SpriteAlignment)item.alignment,
                border = item.border,
                spriteID = GUID.Generate()
            }).ToArray();

            dataProvider.SetSpriteRects(spriteRects);
            ISpriteNameFileIdDataProvider nameProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameProvider.SetNameFileIdPairs(
                spriteRects.Select(item => new SpriteNameFileIdPair(item.name, item.spriteID)).ToList()
            );
            dataProvider.Apply();
            importer.SaveAndReimport();
        }

        private static SpriteMetaData[] BuildPetalpalMetadata()
        {
            string[] names = { "Cornocopia", "Berrybell", "Carrohare", "Pumpkit", "Turnipuff" };
            List<SpriteMetaData> metadata = new List<SpriteMetaData>();
            for (int i = 0; i < names.Length; i++)
            {
                metadata.Add(SpriteMetadata(names[i] + "_Idle", i * 24, 24, 24));
                metadata.Add(SpriteMetadata(names[i] + "_Run", i * 24, 0, 24));
            }
            return metadata.ToArray();
        }

        private static SpriteMetaData[] BuildFarmerOptionsMetadata()
        {
            string[] people = { "Boy", "Girl" };
            string[] directions = { "Down", "Up", "Side" };
            List<SpriteMetaData> metadata = new List<SpriteMetaData>();
            for (int person = 0; person < people.Length; person++)
            {
                for (int direction = 0; direction < directions.Length; direction++)
                {
                    int topRow = person * 3 + direction;
                    int unityY = 120 - topRow * 24;
                    string prefix = people[person] + "_" + directions[direction];
                    metadata.Add(SpriteMetadata(prefix + "_Idle", 0, unityY, 24));
                    metadata.Add(SpriteMetadata(prefix + "_WalkA", 24, unityY, 24));
                    metadata.Add(SpriteMetadata(prefix + "_WalkB", 48, unityY, 24));
                }
            }
            return metadata.ToArray();
        }

        private static SpriteMetaData[] BuildCropMetadata()
        {
            string[] cropNames = { "Corn", "Strawberry", "Carrot", "Pumpkin", "Turnip" };
            List<SpriteMetaData> metadata = new List<SpriteMetaData>();
            for (int crop = 0; crop < cropNames.Length; crop++)
            {
                for (int stage = 0; stage < 4; stage++)
                {
                    metadata.Add(SpriteMetadata(cropNames[crop] + "_Stage" + stage, crop * 16, 48 - stage * 16));
                }
            }
            return metadata.ToArray();
        }

        private static SpriteMetaData SpriteMetadata(string name, int x, int y)
        {
            return SpriteMetadata(name, x, y, 16);
        }

        private static SpriteMetaData SpriteMetadata(string name, int x, int y, int size)
        {
            return new SpriteMetaData
            {
                name = name,
                rect = new Rect(x, y, size, size),
                pivot = new Vector2(0.5f, 0.5f),
                alignment = (int)SpriteAlignment.Center
            };
        }

        private static CropDefinition[] CreateCropDefinitions()
        {
            EnsureAssetFolder("Assets/Data");
            EnsureAssetFolder("Assets/Data/Crops");

            string[] ids = { "corn", "strawberry", "carrot", "pumpkin", "turnip" };
            string[] names = { "Corn", "Strawberry", "Carrot", "Pumpkin", "Turnip" };
            string[] pals = { "Cornocopia", "Berrybell", "Carrohare", "Pumpkit", "Turnipuff" };
            string[] species =
            {
                "Corn-tail squirrel",
                "Strawberry meadow bunny",
                "Carrot-ear hare",
                "Pumpkin patch fox",
                "Turnip-cloud lamb"
            };
            string[] descriptions =
            {
                "A sunny little squirrel whose corn-cob tail rustles when treasure is near.",
                "A shy clay-and-cream bunny that leaves berry-sweet footprints around watered crops.",
                "A speedy garden hare with leafy ears and a talent for finding loose seeds.",
                "A playful orange fox that naps in warm soil and wears a tiny pumpkin cap.",
                "A gentle warm-white lamb with a slate face that bounces when it is happy."
            };
            int[] buyPrices = { 2, 3, 3, 5, 4 };
            int[] sellPrices = { 4, 7, 6, 11, 8 };
            int[] unlockSales = { 0, 1, 2, 3, 4 };
            CropDefinition[] definitions = new CropDefinition[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                string assetPath = "Assets/Data/Crops/" + names[i] + ".asset";
                CropDefinition definition = AssetDatabase.LoadAssetAtPath<CropDefinition>(assetPath);
                if (definition == null)
                {
                    definition = ScriptableObject.CreateInstance<CropDefinition>();
                    AssetDatabase.CreateAsset(definition, assetPath);
                }

                Sprite[] stages = Enumerable.Range(0, 4)
                    .Select(stage => FindSprite(CropSheetPath, names[i] + "_Stage" + stage))
                    .ToArray();
                definition.Configure(
                    ids[i],
                    names[i],
                    pals[i],
                    buyPrices[i],
                    sellPrices[i],
                    unlockSales[i],
                    3,
                    stages,
                    FindSprite(PetalpalSheetPath, pals[i] + "_Idle"),
                    FindSprite(PetalpalSheetPath, pals[i] + "_Run"),
                    species[i],
                    descriptions[i]
                );
                EditorUtility.SetDirty(definition);
                definitions[i] = definition;
            }

            AssetDatabase.SaveAssets();
            return definitions;
        }

        private static FarmPlot[] CreateFarmPlots(Transform parent)
        {
            Sprite soilSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/soil_tile.png");
            List<FarmPlot> plots = new List<FarmPlot>();
            float[] xPositions = { -9f, -7f, -5f, 5f, 7f };
            float[] yPositions = { -2f, 0f, 2f };

            foreach (float y in yPositions)
            {
                foreach (float x in xPositions)
                {
                    GameObject plotObject = new GameObject("Farm Plot " + (plots.Count + 1), typeof(SpriteRenderer), typeof(FarmPlot));
                    plotObject.transform.SetParent(parent);
                    plotObject.transform.position = new Vector3(x, y, 0f);
                    plotObject.transform.localScale = Vector3.one * 1.25f;

                    SpriteRenderer soilRenderer = plotObject.GetComponent<SpriteRenderer>();
                    soilRenderer.sprite = soilSprite;
                    soilRenderer.sortingOrder = 5;

                    GameObject focusObject = new GameObject("Interaction Highlight", typeof(SpriteRenderer));
                    focusObject.transform.SetParent(plotObject.transform, false);
                    focusObject.transform.localScale = Vector3.one * 1.13f;
                    SpriteRenderer focusRenderer = focusObject.GetComponent<SpriteRenderer>();
                    focusRenderer.sprite = soilSprite;
                    focusRenderer.color = new Color32(255, 227, 91, 150);
                    focusRenderer.sortingOrder = 6;
                    focusRenderer.enabled = false;

                    GameObject cropObject = new GameObject("Crop", typeof(SpriteRenderer));
                    cropObject.transform.SetParent(plotObject.transform, false);
                    SpriteRenderer cropRenderer = cropObject.GetComponent<SpriteRenderer>();
                    cropRenderer.sortingOrder = 9;
                    cropRenderer.enabled = false;

                    FarmPlot plot = plotObject.GetComponent<FarmPlot>();
                    plot.Configure(soilRenderer, cropRenderer, focusRenderer);
                    plots.Add(plot);
                }
            }

            return plots.ToArray();
        }

        private static void CreateVillageShop(Transform parent)
        {
            Sprite fenceSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/fence_tile.png");
            GameObject shop = new GameObject("Village Shop Counter", typeof(SpriteRenderer), typeof(BoxCollider2D));
            shop.transform.SetParent(parent);
            shop.transform.position = new Vector3(0f, 5.7f, 0f);
            shop.transform.localScale = new Vector3(3.5f, 1.5f, 1f);

            SpriteRenderer renderer = shop.GetComponent<SpriteRenderer>();
            renderer.sprite = fenceSprite;
            renderer.color = new Color32(211, 145, 76, 255);
            renderer.sortingOrder = 12;

            BoxCollider2D collider = shop.GetComponent<BoxCollider2D>();
            collider.size = new Vector2(1f, 0.65f);

            GameObject label = new GameObject("Shop Label", typeof(TextMesh));
            label.transform.SetParent(shop.transform, false);
            label.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            label.transform.localScale = new Vector3(0.25f, 0.58f, 1f);
            TextMesh text = label.GetComponent<TextMesh>();
            text.text = "VILLAGE SHOP  [B]";
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 32;
            text.characterSize = 0.12f;
            text.color = new Color32(255, 244, 196, 255);
            text.GetComponent<MeshRenderer>().sortingOrder = 13;
        }

        private static Sprite[] FindFarmerFrames(string person)
        {
            string[] directions = { "Down", "Up", "Side" };
            string[] poses = { "Idle", "WalkA", "WalkB" };
            List<Sprite> frames = new List<Sprite>();
            foreach (string direction in directions)
            {
                foreach (string pose in poses)
                {
                    frames.Add(FindSprite(FarmerOptionsPath, person + "_" + direction + "_" + pose));
                }
            }
            return frames.ToArray();
        }

        private static Sprite FindSprite(string assetPath, string spriteName)
        {
            Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(assetPath)
                .OfType<Sprite>()
                .FirstOrDefault(candidate => candidate.name == spriteName);
            if (sprite == null)
            {
                throw new FileNotFoundException("Sprite '" + spriteName + "' was not found in " + assetPath);
            }
            return sprite;
        }

        private static void EnsureAssetFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void RenderPreview()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            const int width = 1280;
            const int height = 720;
            Vector3 originalPosition = camera.transform.position;
            float originalSize = camera.orthographicSize;
            RenderTexture renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);

            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographicSize = 9.4f;
            camera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;
            camera.Render();
            screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            screenshot.Apply();

            string outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "Parts2And3Preview.png"));
            File.WriteAllBytes(outputPath, screenshot.EncodeToPNG());

            camera.targetTexture = null;
            camera.transform.position = originalPosition;
            camera.orthographicSize = originalSize;
            RenderTexture.active = null;
            UnityEngine.Object.DestroyImmediate(screenshot);
            UnityEngine.Object.DestroyImmediate(renderTexture);
        }
    }
}
