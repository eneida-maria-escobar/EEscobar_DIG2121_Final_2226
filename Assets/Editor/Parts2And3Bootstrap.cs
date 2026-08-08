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
        private const string FarmerHousePath = "Assets/Art/Buildings/farmer_house.png";
        private const string VillageShopPath = "Assets/Art/Buildings/village_shop.png";
        private const string BirdAmbiencePath = "Assets/Audio/JuneSongbirds.ogg";

        [MenuItem("Petalpals/Build Parts 2 and 3 Complete Loop")]
        public static void Generate()
        {
            FinalArtGenerator.GenerateAll();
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

            FarmerChoiceController farmerChoice = systems.AddComponent<FarmerChoiceController>();
            farmerChoice.Configure(
                movement,
                animator,
                boyFrames,
                girlFrames
            );
            CreateVillageBuildings(systems.transform, farmerChoice);

            PetalpalsGameController controller = systems.AddComponent<PetalpalsGameController>();
            controller.Configure(movement, farmerChoice, definitions, plots, 5f, 5, 50, 40);

            TownsfolkStoryController story = systems.AddComponent<TownsfolkStoryController>();
            story.Configure(
                movement,
                farmerChoice,
                controller,
                AssetDatabase.LoadAssetAtPath<Texture2D>(TownsfolkSheetPath)
            );
            ConfigureVillagePositions(story);
            ConfigureBirdAmbience(systems.transform);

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
            RefreshCharacterArtImports();
            ConfigureMultipleSpriteSheet(CropSheetPath, BuildCropMetadata());
            ConfigureSingleSpriteTexture(FarmerHousePath, 16f);
            ConfigureSingleSpriteTexture(VillageShopPath, 16f);
        }

        /// <summary>
        /// Applies only the importer settings and slicing used by the 48-pixel
        /// farmer and townsfolk sheets. This is safe to call after regenerating
        /// character PNGs without rebuilding the scene or other project assets.
        /// </summary>
        public static void RefreshCharacterArtImports()
        {
            ConfigureFarmerSpriteSheet(FarmerOptionsPath, BuildFarmerOptionsMetadata());
            ConfigureSingleSpriteTexture(TownsfolkSheetPath, 48f);
        }

        private static void ConfigureSingleSpriteTexture(string path, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException("Pixel-art texture is missing.", path);
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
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
            // 48 pixels at 48 PPU keeps the farmer exactly one world unit tall
            // while giving the face, hair, hands, and feet room for soft detail.
            importer.spritePixelsPerUnit = 48f;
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
                    int unityY = 240 - topRow * 48;
                    string prefix = people[person] + "_" + directions[direction];
                    metadata.Add(SpriteMetadata(prefix + "_Idle", 0, unityY, 48));
                    metadata.Add(SpriteMetadata(prefix + "_WalkA", 48, unityY, 48));
                    metadata.Add(SpriteMetadata(prefix + "_WalkB", 96, unityY, 48));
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
                "Cobkin",
                "Berribloom",
                "Rootrunner",
                "Gourdling",
                "Cloudroot"
            };
            string[] descriptions =
            {
                "A sunny Cobkin whose curled corn-tail rustles whenever a hidden seed is near.",
                "A shy clay-and-cream Berribloom that leaves sweet berry-shaped prints by watered crops.",
                "A speedy Rootrunner with leafy feelers and a gift for uncovering loose seeds.",
                "A playful Gourdling that naps in warm soil beneath its tiny pumpkin crown.",
                "A gentle Cloudroot whose soft turnip tufts bounce whenever it feels safe and happy."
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
            float[] xPositions = { -9f, -7f, -5f, 5f, 7f, 9f };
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

        private static void CreateVillageBuildings(Transform parent, FarmerChoiceController farmerChoice)
        {
            TextMesh farmhouseLabel = CreateBuilding(
                parent,
                "Marianna's Farmhouse",
                FarmerHousePath,
                new Vector2(-9f, 6.7f),
                "MARIANNA'S COTTAGE"
            );
            DynamicBuildingLabel dynamicHomeLabel = farmhouseLabel.gameObject.AddComponent<DynamicBuildingLabel>();
            dynamicHomeLabel.Configure(farmerChoice, farmhouseLabel);

            CreateBuilding(
                parent,
                "Willowroot Village Shop",
                VillageShopPath,
                new Vector2(9f, 6.7f),
                "WILLOWROOT MARKET  [B]"
            );
        }

        private static void ConfigureVillagePositions(TownsfolkStoryController story)
        {
            // Keep the neighbors in a welcoming row above the highest crop
            // plots, with enough breathing room for the player's collider and
            // the interaction prompt. Rowan is nearest the shop because his
            // orchard supplies it; the fourth slot swaps Theo/Nora at runtime.
            Vector2[] positions =
            {
                new Vector2(5.3f, 4.9f),
                new Vector2(-5.3f, 4.9f),
                new Vector2(-1.8f, 4.9f),
                new Vector2(1.8f, 4.9f)
            };

            SerializedObject serializedStory = new SerializedObject(story);
            SerializedProperty villagePositions = serializedStory.FindProperty("villagePositions");
            if (villagePositions == null)
            {
                throw new InvalidOperationException("TownsfolkStoryController.villagePositions could not be serialized.");
            }

            villagePositions.arraySize = positions.Length;
            for (int i = 0; i < positions.Length; i++)
            {
                villagePositions.GetArrayElementAtIndex(i).vector2Value = positions[i];
            }
            serializedStory.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(story);
        }

        private static void ConfigureBirdAmbience(Transform parent)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(BirdAmbiencePath);
            if (clip == null)
            {
                throw new InvalidOperationException(
                    "June Songbirds must be imported as an AudioClip at " + BirdAmbiencePath
                    + ". Confirm the OGG file is valid, let Unity finish importing it, and rebuild the scene."
                );
            }

            GameObject ambienceObject = new GameObject(
                "June Songbirds Ambience",
                typeof(AudioSource),
                typeof(BirdAmbiencePlayer)
            );
            ambienceObject.transform.SetParent(parent, false);

            BirdAmbiencePlayer ambience = ambienceObject.GetComponent<BirdAmbiencePlayer>();
            ambience.Configure(clip, 0.18f);
        }

        private static TextMesh CreateBuilding(Transform parent, string objectName, string spritePath, Vector2 position, string labelText)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                throw new FileNotFoundException("Building sprite was not imported.", spritePath);
            }

            GameObject building = new GameObject(objectName, typeof(SpriteRenderer), typeof(BoxCollider2D));
            building.transform.SetParent(parent);
            building.transform.position = new Vector3(position.x, position.y, 0f);

            SpriteRenderer renderer = building.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 12;

            BoxCollider2D collider = building.GetComponent<BoxCollider2D>();
            // The visible 64px building is four world units wide. This lower-body
            // collider blocks the walls and counters while leaving roof overhangs
            // out of the walking collision area.
            collider.size = new Vector2(3.6f, 1.9f);
            collider.offset = new Vector2(0f, -0.95f);

            GameObject label = new GameObject("Building Label", typeof(TextMesh));
            label.transform.SetParent(building.transform, false);
            label.transform.localPosition = new Vector3(0f, -2.1f, 0f);
            TextMesh text = label.GetComponent<TextMesh>();
            text.text = labelText;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 34;
            text.characterSize = 0.075f;
            text.color = new Color32(238, 233, 218, 255);
            text.GetComponent<MeshRenderer>().sortingOrder = 13;
            return text;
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
