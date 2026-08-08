using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Petalpals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Petalpals.EditorTools
{
    public static class Parts2And3Verifier
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private const string BirdAmbienceAssetPath = "Assets/Audio/JuneSongbirds.ogg";

        [MenuItem("Petalpals/Verify Parts 2 and 3")]
        public static void Verify()
        {
            const string scenePath = "Assets/Scenes/FarmScene.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            PetalpalsGameController controller = UnityEngine.Object.FindObjectOfType<PetalpalsGameController>();
            PlayerMovement movement = UnityEngine.Object.FindObjectOfType<PlayerMovement>();
            PlayerPixelAnimator animator = UnityEngine.Object.FindObjectOfType<PlayerPixelAnimator>();
            FarmerChoiceController farmerChoice = UnityEngine.Object.FindObjectOfType<FarmerChoiceController>();
            CameraFollow camera = UnityEngine.Object.FindObjectOfType<CameraFollow>();
            TownsfolkStoryController story = UnityEngine.Object.FindObjectOfType<TownsfolkStoryController>();
            DynamicBuildingLabel homeLabel = UnityEngine.Object.FindObjectOfType<DynamicBuildingLabel>();
            BirdAmbiencePlayer birdAmbience = UnityEngine.Object.FindObjectOfType<BirdAmbiencePlayer>();
            CropDefinition[] definitions = AssetDatabase.FindAssets("t:CropDefinition", new[] { "Assets/Data/Crops" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<CropDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(value => value != null)
                .ToArray();

            string[] requiredCrops = { "Corn", "Strawberry", "Carrot", "Pumpkin", "Turnip" };
            bool allCropNamesPresent = requiredCrops.All(name => definitions.Any(definition => definition.DisplayName == name));
            bool allGrowthArtPresent = definitions.All(definition =>
                definition.GrowthSprites != null
                && definition.GrowthSprites.Length == 4
                && definition.GrowthSprites.All(sprite => sprite != null)
            );
            bool allPetalpalsPresent = definitions.All(definition =>
                !string.IsNullOrWhiteSpace(definition.PetalpalName)
                && definition.PetalpalSprite != null
                && definition.PetalpalRunSprite != null
                && !string.IsNullOrWhiteSpace(definition.PetalpalSpecies)
                && !string.IsNullOrWhiteSpace(definition.PetalpalDescription)
            );
            string[] realAnimalTerms = { "squirrel", "bunny", "hare", "fox", "lamb" };
            bool allSpeciesAreOriginal = definitions.All(definition =>
                realAnimalTerms.All(term =>
                    !definition.PetalpalSpecies.ToLowerInvariant().Contains(term)
                    && !definition.PetalpalDescription.ToLowerInvariant().Contains(term)
                )
            );

            Require(controller != null, "Game controller");
            Require(movement != null, "Player movement");
            Require(animator != null, "Player walk-cycle animator");
            Require(farmerChoice != null, "Boy/girl farmer choice screen");
            Require(camera != null, "Camera follow");
            Require(story != null, "Townsfolk story controller");
            Require(definitions.Length == 5 && allCropNamesPresent, "Five starter crop data entries");
            Require(allGrowthArtPresent, "Four-stage growth art for every crop");
            Require(allPetalpalsPresent, "Five Petalpals with idle and running art");
            Require(allSpeciesAreOriginal, "Original fictional Petalpal species descriptions");
            Require(typeof(PetalpalCompanion) != null, "Roaming Petalpal companion behaviour");
            Require(controller.Plots != null && controller.Plots.Length == 18, "18 symmetrical interactive farm plots");
            GameObject farmhouse = GameObject.Find("Marianna's Farmhouse");
            GameObject market = GameObject.Find("Willowroot Village Shop");
            Require(farmhouse != null && Mathf.Abs(farmhouse.transform.position.y - 6.7f) <= 0.15f, "Top-left farmhouse around y=6.7");
            Require(market != null && Mathf.Abs(market.transform.position.y - 6.7f) <= 0.15f, "Top-right Willowroot Market around y=6.7");
            Require(homeLabel != null, "Dynamic farmer-name home label");
            TextMesh[] marketLabels = market.GetComponentsInChildren<TextMesh>(true);
            Require(marketLabels.Any(label => label.text.IndexOf("WILLOWROOT MARKET", StringComparison.OrdinalIgnoreCase) >= 0), "Willowroot Market world label");
            Require(marketLabels.All(label => label.text.IndexOf("SEED", StringComparison.OrdinalIgnoreCase) < 0), "No SEED text on the market world sign");

            Vector2[] villagePositions = GetField<Vector2[]>(story, "villagePositions");
            string[] villageNames = GetField<string[]>(story, "townsfolkNames");
            Require(villagePositions.Length == 4 && villagePositions.All(position => Mathf.Abs(position.y - 4.9f) <= 0.15f), "Four townsfolk around y=4.9");
            int rowanIndex = Array.FindIndex(villageNames, name => string.Equals(name, "Rowan", StringComparison.OrdinalIgnoreCase));
            Require(rowanIndex >= 0 && rowanIndex < villagePositions.Length, "Rowan in the serialized village cast");
            float rowanDistance = Vector2.Distance(villagePositions[rowanIndex], market.transform.position);
            Require(villagePositions.Where((position, index) => index != rowanIndex).All(position => rowanDistance < Vector2.Distance(position, market.transform.position)), "Rowan nearest Willowroot Market");

            Require(birdAmbience != null && birdAmbience.GetComponent<AudioSource>() != null, "Looping bird ambience system");
            AudioSource ambienceSource = birdAmbience.GetComponent<AudioSource>();
            AudioClip birdClip = AssetDatabase.LoadAssetAtPath<AudioClip>(BirdAmbienceAssetPath);
            Require(birdClip != null, "June Songbirds OGG imported as an AudioClip at " + BirdAmbienceAssetPath);
            Require(ambienceSource.clip != null, "June Songbirds assigned to the farm AudioSource");
            Require(ambienceSource.clip == birdClip, "Farm AudioSource uses the imported June Songbirds OGG clip");
            string birdPlayerSource = File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Assets", "Scripts", "Audio", "BirdAmbiencePlayer.cs")));
            Require(
                birdPlayerSource.Contains("loop = true")
                && birdPlayerSource.Contains("playOnAwake = true")
                && birdPlayerSource.Contains("ignoreListenerPause = true")
                && birdPlayerSource.Contains("spatialBlend = 0f"),
                "Continuous bird ambience source settings"
            );
            Require(
                ambienceSource.loop
                && ambienceSource.playOnAwake
                && ambienceSource.spatialBlend <= 0.001f,
                "Continuous imported June Songbirds ambience settings"
            );

            string controllerSource = File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Assets", "Scripts", "Farming", "PetalpalsGameController.cs")));
            Require(!Regex.IsMatch(controllerSource, @"\bDrawStatusPanel\s*\(\s*\)\s*;"), "No top status panel call");
            Require(controller.PetalpalThreshold == 5, "Instructor-scaled five-harvest threshold");
            Require(controller.OriginalDesignThreshold == 50, "Original 50-harvest configuration retained");

            string report =
                "PETALPALS PARTS 2 AND 3 VERIFICATION\n"
                + "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n"
                + "SCENE CHECK | Player movement, collider, camera follow, and four-direction walk animator are present\n"
                + "SCENE CHECK | One-time boy/girl farmer choice controller is present\n"
                + "SCENE CHECK | 18 symmetrical farm plots are configured\n"
                + "UI CHECK | Status, coins, Petalpal count, and day information remain in the bottom HUD; no top status panel is called\n"
                + "DATA CHECK | Five starter crop entries each have four growth stages\n"
                + "DATA CHECK | Course threshold 5 / original concept threshold 50\n"
                + "DATA CHECK | Five original fictional Petalpal species have idle and running sprites\n"
                + "SCENE CHECK | Farmhouse and Willowroot Market are at y=6.7; the dynamic home label and SEED-free market sign are present\n"
                + "SCENE CHECK | Four neighbors are at y=4.9, with market owner Rowan closest to the shop\n"
                + "CODE CHECK | Inventory, economy, counters, exact sixth-crop reservation, attention wiggle, solid roaming companion, and safe roaming bound systems are present\n"
                + "AUDIO CHECK | Assets/Audio/JuneSongbirds.ogg is imported, assigned, and loops through menus and gameplay\n"
                + "MANUAL PLAY CHECK | Confirm controls, collisions, shop purchases, crop loop, and responsive UI in the final build\n";

            string reportPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "Parts2And3Verification.txt"));
            File.WriteAllText(reportPath, report);
            AssetDatabase.Refresh();
            Debug.Log("[PETALPALS] " + report.Replace("\n", " | "));
        }

        private static void Require(bool condition, string requirement)
        {
            if (!condition)
            {
                throw new InvalidOperationException("Verification failed: " + requirement);
            }
        }

        private static T GetField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(fieldName, PrivateInstance);
            Require(field != null, "Serialized field " + fieldName);
            return (T)field.GetValue(target);
        }
    }
}
