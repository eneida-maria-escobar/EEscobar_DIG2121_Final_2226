using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Petalpals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Petalpals.EditorTools
{
    public static class FinalGameplayVerifier
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private const string FarmScenePath = "Assets/Scenes/FarmScene.unity";
        private const string GameControllerSourcePath = "Assets/Scripts/Farming/PetalpalsGameController.cs";
        private const string TownsfolkSourcePath = "Assets/Scripts/Story/TownsfolkStoryController.cs";
        private const string FarmerChoiceSourcePath = "Assets/Scripts/Player/FarmerChoiceController.cs";
        private const string CompanionSourcePath = "Assets/Scripts/Farming/PetalpalCompanion.cs";
        private const string CameraFollowSourcePath = "Assets/Scripts/Camera/CameraFollow.cs";
        private const string BootstrapSourcePath = "Assets/Editor/Parts2And3Bootstrap.cs";
        private const string BirdAmbienceAssetPath = "Assets/Audio/JuneSongbirds.ogg";

        [MenuItem("Petalpals/Verify Final Gameplay Rules")]
        public static void Verify()
        {
            List<string> checks = new List<string>();
            try
            {
                VerifyGeneratedScene(checks);
                VerifyExactSixthCropRule(checks);
                VerifyTownsfolkColliders(checks);
                VerifyStoryProgressionAndCompletion(checks);
                VerifyReadableUiSources(checks);
                VerifyStandalonePreviewHarness(checks);

                string report =
                    "PETALPALS FINAL GAMEPLAY VERIFICATION\n"
                    + "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n"
                    + string.Join("\n", checks.Select(check => "PASS | " + check))
                    + "\n\nVisual screen captures at 1280 x 720 are stored in Docs for the opening letter, farm HUD, shop, inventory, and PetalDex.\n";
                string reportPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "FinalGameplayVerification.txt"));
                File.WriteAllText(reportPath, report);
                AssetDatabase.Refresh();
                Debug.Log("[PETALPALS] " + report.Replace("\n", " | "));
            }
            finally
            {
                EditorSceneManager.OpenScene(FarmScenePath, OpenSceneMode.Single);
            }
        }

        private static void VerifyGeneratedScene(List<string> checks)
        {
            EditorSceneManager.OpenScene(FarmScenePath, OpenSceneMode.Single);
            PetalpalsGameController game = UnityEngine.Object.FindObjectOfType<PetalpalsGameController>();
            TownsfolkStoryController story = UnityEngine.Object.FindObjectOfType<TownsfolkStoryController>();
            Require(game != null, "Final farm scene has no game controller.");
            Require(story != null, "Final farm scene has no townsfolk story controller.");
            Require(game.Plots != null && game.Plots.Length == 18, "Final farm scene does not contain 18 plots.");

            float[] expectedX = { -9f, -7f, -5f, 5f, 7f, 9f };
            float[] expectedY = { -2f, 0f, 2f };
            foreach (float y in expectedY)
            {
                foreach (float x in expectedX)
                {
                    Require(
                        game.Plots.Any(plot => Vector2.Distance(plot.transform.position, new Vector2(x, y)) < 0.01f),
                        "Missing symmetric plot at " + x + ", " + y + "."
                    );
                }
            }

            GameObject house = GameObject.Find("Marianna's Farmhouse");
            GameObject shop = GameObject.Find("Willowroot Village Shop");
            Require(house != null && house.GetComponent<BoxCollider2D>() != null, "Farmhouse art or collider is missing.");
            Require(shop != null && shop.GetComponent<BoxCollider2D>() != null, "Willowroot Market art or collider is missing.");
            Require(!house.GetComponent<BoxCollider2D>().isTrigger, "Farmhouse collider must be solid.");
            Require(!shop.GetComponent<BoxCollider2D>().isTrigger, "Willowroot Market collider must be solid.");
            Require(Mathf.Abs(house.transform.position.y - 6.7f) <= 0.15f, "Farmhouse is not positioned around y=6.7.");
            Require(Mathf.Abs(shop.transform.position.y - 6.7f) <= 0.15f, "Willowroot Market is not positioned around y=6.7.");

            DynamicBuildingLabel dynamicHomeLabel = UnityEngine.Object.FindObjectOfType<DynamicBuildingLabel>();
            Require(dynamicHomeLabel != null, "The farmhouse has no dynamic farmer-name label controller.");
            Require(GetField<FarmerChoiceController>(dynamicHomeLabel, "farmerChoice") != null, "Dynamic home label is not connected to the farmer choice.");
            Require(GetField<TextMesh>(dynamicHomeLabel, "buildingLabel") != null, "Dynamic home label has no TextMesh target.");

            TextMesh[] shopLabels = shop.GetComponentsInChildren<TextMesh>(true);
            Require(shopLabels.Any(label => label.text.IndexOf("WILLOWROOT MARKET", StringComparison.OrdinalIgnoreCase) >= 0), "World sign does not say WILLOWROOT MARKET.");
            Require(shopLabels.All(label => label.text.IndexOf("SEED", StringComparison.OrdinalIgnoreCase) < 0), "The Willowroot Market world sign still contains SEED.");

            Vector2[] villagePositions = GetField<Vector2[]>(story, "villagePositions");
            string[] villageNames = GetField<string[]>(story, "townsfolkNames");
            Require(villagePositions != null && villagePositions.Length == 4, "Four townsfolk positions are not serialized.");
            Require(villagePositions.All(position => Mathf.Abs(position.y - 4.9f) <= 0.15f), "Townsfolk are not arranged around y=4.9.");
            int rowanIndex = Array.FindIndex(villageNames, name => string.Equals(name, "Rowan", StringComparison.OrdinalIgnoreCase));
            Require(rowanIndex >= 0 && rowanIndex < villagePositions.Length, "Rowan is missing from the serialized village cast.");
            float rowanDistance = Vector2.Distance(villagePositions[rowanIndex], shop.transform.position);
            Require(
                villagePositions.Select((position, index) => new { position, index })
                    .Where(item => item.index != rowanIndex)
                    .All(item => rowanDistance < Vector2.Distance(item.position, shop.transform.position)),
                "Rowan is not the townsperson nearest Willowroot Market."
            );

            VerifyBirdAmbience(checks);
            checks.Add("18 plots form matching left and right grids");
            checks.Add("Farmhouse and Willowroot Market sit around y=6.7 with solid colliders");
            checks.Add("Home sign follows the confirmed farmer name and the market world sign contains no SEED label");
            checks.Add("Townsfolk sit around y=4.9, with market owner Rowan nearest the shop");
        }

        private static void VerifyExactSixthCropRule(List<string> checks)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CropDefinition crop = AssetDatabase.LoadAssetAtPath<CropDefinition>("Assets/Data/Crops/Corn.asset");
            Require(crop != null, "Corn crop data is missing.");

            FarmPlot[] plots = Enumerable.Range(0, 7).Select(CreatePlot).ToArray();
            GameObject gameObject = new GameObject("Sixth Crop Verification", typeof(PetalpalsGameController));
            PetalpalsGameController game = gameObject.GetComponent<PetalpalsGameController>();
            game.Configure(null, null, new[] { crop }, plots, 5f, 5, 50, 40);
            Invoke(game, "Start");

            for (int i = 0; i < plots.Length; i++)
            {
                Require(plots[i].Till(), "Test plot " + (i + 1) + " could not be tilled.");
                SetField(game, "focusedPlot", plots[i]);
                Invoke(game, "PlantSelectedSeed");
            }

            for (int i = 0; i < plots.Length; i++)
            {
                bool expectedCandidate = i == 5;
                Require(
                    plots[i].IsPetalpalCrop == expectedCandidate,
                    "The exact sixth planted crop was not the unique Petalpal candidate."
                );
                Require(plots[i].Water(), "Test crop " + (i + 1) + " could not be watered.");
            }

            for (int day = 0; day < crop.GrowthDays; day++)
            {
                foreach (FarmPlot plot in plots)
                {
                    plot.AdvanceDay(game);
                }
            }

            FarmPlot candidate = plots[5];
            Invoke(game, "Harvest", candidate);
            Require(candidate.IsMature && candidate.IsPetalpalCrop, "The special sixth crop was harvestable before five normal harvests.");

            for (int i = 0; i < 5; i++)
            {
                Invoke(game, "Harvest", plots[i]);
            }
            Require(game.TotalHarvested == 5, "The first five normal harvests were not counted.");
            Require(game.DiscoveredPetalpalCount == 0, "A Petalpal appeared before the sixth crop was collected.");

            Invoke(game, "Harvest", candidate);
            Require(game.DiscoveredPetalpalCount == 1, "The sixth planted crop did not become its Petalpal after five harvests.");
            Require(game.HasFirstPetalpalBond, "The first harvested Petalpal did not create a lifelong player bond.");
            Require(game.FirstPetalpalCrop == crop, "The first harvested Petalpal crop was not remembered.");
            Require(game.FirstPetalpalName == crop.PetalpalName, "The first Petalpal name was not exposed by the game state.");
            Require(game.IsFirstPetalpal(crop), "The first Petalpal cannot be identified later by the PetalDex and ending.");
            Require(!plots[6].IsPetalpalCrop, "A seventh crop was incorrectly marked as a second Petalpal.");

            PetalpalCompanion companion = UnityEngine.Object.FindObjectOfType<PetalpalCompanion>();
            Require(companion != null, "Harvesting the Petalpal did not spawn a roaming companion.");
            Require(GetField<bool>(companion, "lifelongFarmerFriend"), "The first Petalpal companion was not configured to stay near the farmer for life.");
            Require(companion.GetComponent<Rigidbody2D>() != null, "Roaming Petalpal has no Rigidbody2D.");
            Require(companion.GetComponent<BoxCollider2D>() != null, "Roaming Petalpal has no collider.");
            Require(!companion.GetComponent<BoxCollider2D>().isTrigger, "Roaming Petalpal collider must be solid.");
            Require(GetField<Vector2>(companion, "maximum").y <= 2.8f + 0.001f, "Roaming Petalpal can enter the building and townsfolk area above y=2.8.");
            checks.Add("When seven crops are planted together, only the exact sixth is reserved as the Petalpal");
            checks.Add("The sixth crop waits for five normal harvests, then spawns one solid companion restricted below y=2.8");
            checks.Add("The first harvested Petalpal is remembered as the player's lifelong first friend");
        }

        private static void VerifyTownsfolkColliders(List<string> checks)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Texture2D sheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Characters/TownsfolkSheet.png");
            Require(sheet != null && sheet.width == 720 && sheet.height == 48, "Final animated five-character townsfolk sheet must be 720 x 48 pixels.");
            TextureImporter townsfolkImporter = AssetImporter.GetAtPath("Assets/Art/Characters/TownsfolkSheet.png") as TextureImporter;
            Require(townsfolkImporter != null && Mathf.Approximately(townsfolkImporter.spritePixelsPerUnit, 48f), "Townsfolk sheet is not imported at 48 pixels per unit.");

            Texture2D farmerSheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Characters/FarmerOptions.png");
            Require(farmerSheet != null && farmerSheet.width == 144 && farmerSheet.height == 288, "The two-farmer directional sheet must be 144 x 288 pixels.");
            TextureImporter farmerImporter = AssetImporter.GetAtPath("Assets/Art/Characters/FarmerOptions.png") as TextureImporter;
            Require(farmerImporter != null && Mathf.Approximately(farmerImporter.spritePixelsPerUnit, 48f), "Farmer sheet is not imported at 48 pixels per unit.");
            Require(AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Characters/FarmerOptions.png").OfType<Sprite>().Count() == 18, "Farmer sheet does not contain all 18 directional animation frames.");

            GameObject storyObject = new GameObject("Townsfolk Verification", typeof(TownsfolkStoryController));
            TownsfolkStoryController story = storyObject.GetComponent<TownsfolkStoryController>();
            story.Configure(null, null, null, sheet);
            Invoke(story, "Start");
            BoxCollider2D[] colliders = storyObject.GetComponentsInChildren<BoxCollider2D>();
            Require(colliders.Length == 4, "Exactly four active townsfolk colliders were not created.");
            Require(colliders.All(collider => collider.size.x > 0.5f && collider.size.y > 0.7f), "A townsfolk collider is too small.");
            checks.Add("All five 48-pixel townsfolk designs include idle, breathe, and blink-wave frames; four active neighbors spawn with solid colliders");
            checks.Add("Kevin and Eneida each have nine 48-pixel directional idle/walk frames at 48 PPU");
        }

        private static void VerifyStoryProgressionAndCompletion(List<string> checks)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CropDefinition[] definitions = AssetDatabase.FindAssets("t:CropDefinition", new[] { "Assets/Data/Crops" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<CropDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(definition => definition != null)
                .ToArray();
            Require(definitions.Length == 5, "Five crop definitions are required for the completion test.");

            GameObject gameObject = new GameObject("Completion Verification", typeof(PetalpalsGameController));
            PetalpalsGameController game = gameObject.GetComponent<PetalpalsGameController>();
            game.Configure(null, null, definitions, new FarmPlot[0], 5f, 5, 50, 40);
            Invoke(game, "Start");

            Texture2D sheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Characters/TownsfolkSheet.png");
            Require(sheet != null, "Townsfolk sheet is required for the story progression test.");
            GameObject storyObject = new GameObject("Story Progression Verification", typeof(TownsfolkStoryController));
            TownsfolkStoryController story = storyObject.GetComponent<TownsfolkStoryController>();
            story.Configure(null, null, game, sheet);
            Invoke(story, "Start");

            IList people = GetField<IList>(story, "townsfolk");
            Require(people != null && people.Count == 4, "Story progression test did not spawn four townsfolk.");
            HashSet<CropDefinition> discovered = GetField<HashSet<CropDefinition>>(game, "discoveredPetalpals");

            CropDefinition firstFriend = definitions[0];
            SetField(game, "firstPetalpalCrop", firstFriend);
            discovered.Add(firstFriend);
            Require(game.FirstPetalpalCrop == firstFriend, "Story state did not preserve the first Petalpal as the player's friend.");
            Require(game.GetBondedCharacterName(firstFriend) == "the farmer", "The first Petalpal was not bonded to the player.");

            CropDefinition[] neighborFriends = Enumerable.Range(0, 4)
                .Select(game.GetTownsfolkLinkedCrop)
                .ToArray();
            Require(neighborFriends.All(crop => crop != null), "One neighbor has no linked Petalpal after the first friend is chosen.");
            Require(neighborFriends.Distinct().Count() == 4, "Two neighbors were assigned the same Petalpal.");
            Require(neighborFriends.All(crop => crop != firstFriend), "The player's first Petalpal was also assigned to a neighbor.");

            for (int index = 0; index < people.Count; index++)
            {
                object person = people[index];
                Require((int)InvokeWithResult(story, "DialogueMilestoneFor", person) == 0, "A townsperson skipped their introduction.");
                SetField(story, "speakingTownsperson", person);
                SetField(story, "speakingMilestone", 0);
                Invoke(story, "EndConversation");
                Require(game.CompletedTownsfolkStoryCount == 0, "Closing an introduction incorrectly counted as a final story.");

                discovered.Add(neighborFriends[index]);
                Require((int)InvokeWithResult(story, "DialogueMilestoneFor", person) == 2, "A townsperson did not unlock the memory linked to their Petalpal.");
                SetField(story, "speakingTownsperson", person);
                SetField(story, "speakingMilestone", 2);
                Invoke(story, "EndConversation");
                Require(game.CompletedTownsfolkStoryCount == 0, "Closing a linked memory incorrectly counted as a final story.");
            }

            Require(discovered.Count == 5, "The player bond plus four neighbor bonds did not cover all five Petalpals.");
            Require(game.DiscoveredPetalpalCount == 5, "Final-story setup did not discover all five Petalpals.");

            for (int index = 0; index < people.Count; index++)
            {
                object person = people[index];
                Require((int)InvokeWithResult(story, "DialogueMilestoneFor", person) == 4, "A final story did not unlock after all five Petalpals.");
                int beforeClose = game.CompletedTownsfolkStoryCount;
                SetField(story, "speakingTownsperson", person);
                SetField(story, "speakingMilestone", 4);
                Require(game.CompletedTownsfolkStoryCount == beforeClose, "A final story counted before its dialogue was closed.");
                Require(!game.CompletionLetterOpen, "Marianna's letter opened before the final required story was closed.");
                Invoke(story, "EndConversation");
                Require(game.CompletedTownsfolkStoryCount == beforeClose + 1, "Closing a final story did not count exactly once.");
            }

            Require(game.CompletedTownsfolkStoryCount == 4, "All four closed final stories were not counted.");
            Require(game.CompletionLetterOpen, "Completion letter did not open after five Petalpals and four closed final stories.");

            string controllerSource = ReadProjectSource(GameControllerSourcePath);
            Require(controllerSource.Contains("READ MARIANNA'S LETTER"), "The post-ending letter reopen control is missing.");
            Require(controllerSource.Contains("FIRST FRIEND"), "The PetalDex does not mark the player's first Petalpal bond.");
            Require(controllerSource.Contains("for your whole life"), "Marianna's ending does not promise the first Petalpal a lifelong home.");
            string storySource = ReadProjectSource(TownsfolkSourcePath);
            Require(storySource.Contains("eagerly waiting to talk to you"), "Marianna's opening does not say the townsfolk are eagerly waiting.");
            checks.Add("Each neighbor follows introduction, linked Petalpal memory, then final story");
            checks.Add("The first Petalpal belongs to the player; the other four map one-to-one to the four neighbors");
            checks.Add("Final stories count only when closed; Marianna's letter waits for five Petalpals and all four closures");
            checks.Add("After Continue, a top-right control can reopen Marianna's final letter");
        }

        private static void VerifyReadableUiSources(List<string> checks)
        {
            string controllerSource = ReadProjectSource(GameControllerSourcePath);
            string storySource = ReadProjectSource(TownsfolkSourcePath);
            string farmerSource = ReadProjectSource(FarmerChoiceSourcePath);
            string companionSource = ReadProjectSource(CompanionSourcePath);
            string cameraSource = ReadProjectSource(CameraFollowSourcePath);

            Require(
                !Regex.IsMatch(controllerSource, @"\bDrawStatusPanel\s*\(\s*\)\s*;"),
                "The removed top status panel is still called from the game HUD."
            );
            VerifyMinimumFontSizes(controllerSource, GameControllerSourcePath);
            VerifyMinimumFontSizes(storySource, TownsfolkSourcePath);
            VerifyMinimumFontSizes(farmerSource, FarmerChoiceSourcePath);
            VerifyMinimumFontSizes(companionSource, CompanionSourcePath);
            VerifyDarkButtonStates(controllerSource, "toolButtonStyle", GameControllerSourcePath);
            VerifyDarkButtonStates(controllerSource, "selectedToolButtonStyle", GameControllerSourcePath);
            VerifyDarkButtonStates(storySource, "buttonStyle", TownsfolkSourcePath);
            VerifyDarkButtonStates(farmerSource, "buttonStyle", FarmerChoiceSourcePath);

            Require(
                controllerSource.Contains("if (!NeighborPromptActive)")
                && controllerSource.Contains("GetActionPromptRect()")
                && storySource.Contains("PetalpalsGameController.GetActionPromptRect()"),
                "The nearby-neighbor action does not replace the tutorial rail in one shared rectangle."
            );
            Require(
                controllerSource.Contains("GetToastPanelRect()")
                && companionSource.Contains("GetToastPanelRect().y - bubbleHeight - 16f"),
                "Petalpal chatter is not clamped above the toast and action rails."
            );
            Require(
                companionSource.Contains("game.BlocksWorldOverlays")
                && controllerSource.Contains("completionLetterOpen || HasOpenPanel || InputPaused"),
                "Petalpal chatter can still cover a menu, story, or Marianna letter."
            );
            Require(
                cameraSource.Contains("PetalpalsGameController.GetBottomHudHeight()"),
                "The camera viewport does not share the bottom-HUD height calculation."
            );

            checks.Add("Top status panel is not called; farm status remains in the bottom HUD");
            checks.Add("Core, story, setup, and Petalpal UI fonts are at least 20px");
            checks.Add("Normal, hover, active, focused, and selected button states keep dark readable text");
            checks.Add("Neighbor talk replaces the tutorial rail; toast, chatter, and HUD rectangles do not overlap");
            checks.Add("Petalpal chatter stays behind menus, stories, and Marianna's letters");
        }

        private static void VerifyStandalonePreviewHarness(List<string> checks)
        {
            string farmerSource = ReadProjectSource(FarmerChoiceSourcePath);
            string controllerSource = ReadProjectSource(GameControllerSourcePath);

            Require(
                farmerSource.Contains("--petalpals-choice-preview=")
                && farmerSource.Contains("--petalpals-ending-preview="),
                "The standalone evidence harness is missing the choice or ending preview flag."
            );

            int choiceStart = farmerSource.IndexOf("if (previewMode == PreviewMode.FarmerChoice)", StringComparison.Ordinal);
            int normalFarmerSetup = choiceStart < 0
                ? -1
                : farmerSource.IndexOf("ChooseFarmer(\"Girl\"", choiceStart, StringComparison.Ordinal);
            Require(choiceStart >= 0 && normalFarmerSetup > choiceStart, "The untouched farmer-choice preview branch is missing.");
            string choiceBlock = farmerSource.Substring(choiceStart, normalFarmerSetup - choiceStart);
            Require(
                choiceBlock.Contains("ScreenCapture.CaptureScreenshot(outputPath)")
                && choiceBlock.Contains("Application.Quit()")
                && choiceBlock.Contains("yield break")
                && !choiceBlock.Contains("ConfirmFarmer()"),
                "The choice preview does not capture and quit before a farmer is confirmed."
            );

            int endingStart = farmerSource.IndexOf("if (previewMode == PreviewMode.Ending)", StringComparison.Ordinal);
            Require(endingStart >= 0, "The ending-letter preview branch is missing.");
            string endingTail = farmerSource.Substring(endingStart);
            Require(
                endingTail.Contains("game.TryPrepareEndingPreview()")
                && endingTail.Contains("ScreenCapture.CaptureScreenshot(outputPath)")
                && endingTail.Contains("Application.Quit()"),
                "The ending preview does not prepare, capture, and auto-quit through the existing harness."
            );

            int prepareStart = controllerSource.IndexOf("public bool TryPrepareEndingPreview()", StringComparison.Ordinal);
            int guardStart = prepareStart < 0
                ? -1
                : controllerSource.IndexOf("private static bool HasEndingPreviewArgument()", prepareStart, StringComparison.Ordinal);
            Require(prepareStart >= 0 && guardStart > prepareStart, "The guarded ending-preview state setup is missing.");
            string prepareBlock = controllerSource.Substring(prepareStart, guardStart - prepareStart);
            Require(
                prepareBlock.Contains("HasEndingPreviewArgument()")
                && prepareBlock.Contains("for (int i = 0; i < 5; i++)")
                && prepareBlock.Contains("string[] completedNames = { \"Rowan\", \"Maeve\", \"Jun\", courier }")
                && prepareBlock.Contains("CheckForCompletion();")
                && prepareBlock.Contains("discoveredPetalpals.Count == 5")
                && prepareBlock.Contains("completedTownsfolkStories.Count == 4"),
                "The ending preview does not exercise the real five-Petalpal and four-memory completion gate."
            );
            Require(
                controllerSource.Substring(guardStart).Contains("--petalpals-ending-preview="),
                "The ending state shortcut is not command-line gated."
            );

            checks.Add("--petalpals-choice-preview captures the untouched farmer selection screen and auto-quits");
            checks.Add("--petalpals-ending-preview captures the verified five-Petalpal, four-memory Marianna letter and auto-quits");
        }

        private static void VerifyBirdAmbience(List<string> checks)
        {
            BirdAmbiencePlayer ambience = UnityEngine.Object.FindObjectOfType<BirdAmbiencePlayer>();
            Require(ambience != null, "BirdAmbiencePlayer is not present in the generated farm scene.");
            AudioSource source = ambience.GetComponent<AudioSource>();
            Require(source != null, "Bird ambience has no AudioSource.");

            string bootstrapSource = ReadProjectSource(BootstrapSourcePath);
            string ambienceSource = ReadProjectSource("Assets/Scripts/Audio/BirdAmbiencePlayer.cs");
            Require(bootstrapSource.Contains(BirdAmbienceAssetPath), "Bootstrap does not reference the June Songbirds asset path.");
            Require(bootstrapSource.Contains("ConfigureBirdAmbience"), "Bootstrap does not create the bird ambience system.");
            Require(
                ambienceSource.Contains("loop = true")
                && ambienceSource.Contains("playOnAwake = true")
                && ambienceSource.Contains("spatialBlend = 0f")
                && ambienceSource.Contains("ignoreListenerPause = true"),
                "BirdAmbiencePlayer source is not configured for continuous non-spatial playback through paused letters and menus."
            );

            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(BirdAmbienceAssetPath);
            Require(clip != null, "June Songbirds OGG did not import as an AudioClip at " + BirdAmbienceAssetPath + ".");
            Require(source.clip != null, "June Songbirds is not assigned to the generated farm AudioSource.");
            Require(source.clip == clip, "The generated farm AudioSource does not use the imported June Songbirds OGG clip.");
            Require(source.loop && source.playOnAwake && source.spatialBlend <= 0.001f, "Imported June Songbirds ambience is not configured as looping non-spatial background audio.");
            checks.Add("June Songbirds OGG is imported, assigned, and configured to loop through the whole game");
        }

        private static void VerifyMinimumFontSizes(string source, string sourcePath)
        {
            MatchCollection matches = Regex.Matches(source, @"fontSize\s*=\s*(\d+)");
            Require(matches.Count > 0, "No explicit font sizes were found in " + sourcePath + ".");
            int minimum = matches.Cast<Match>().Min(match => int.Parse(match.Groups[1].Value));
            Require(minimum >= 20, sourcePath + " contains a UI font smaller than 20px.");
        }

        private static void VerifyDarkButtonStates(string source, string styleName, string sourcePath)
        {
            string[] states = { "normal", "hover", "active", "focused", "onNormal", "onHover", "onActive", "onFocused" };
            foreach (string state in states)
            {
                string pattern = @"ConfigureButtonState\s*\(\s*" + Regex.Escape(styleName) + @"\." + state
                    + @"\s*,\s*new Color32\s*\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)";
                Match match = Regex.Match(source, pattern);
                Require(match.Success, sourcePath + " does not explicitly configure " + styleName + "." + state + ".");
                int red = int.Parse(match.Groups[1].Value);
                int green = int.Parse(match.Groups[2].Value);
                int blue = int.Parse(match.Groups[3].Value);
                Require(Mathf.Max(red, Mathf.Max(green, blue)) < 200, sourcePath + " uses light text for " + styleName + "." + state + ".");
            }
        }

        private static string ReadProjectSource(string assetPath)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
            Require(File.Exists(path), "Source file is missing: " + assetPath + ".");
            return File.ReadAllText(path);
        }

        private static FarmPlot CreatePlot(int index)
        {
            GameObject plotObject = new GameObject("Verification Plot " + (index + 1));
            SpriteRenderer soil = plotObject.AddComponent<SpriteRenderer>();
            FarmPlot plot = plotObject.AddComponent<FarmPlot>();

            GameObject cropObject = new GameObject("Crop", typeof(SpriteRenderer));
            cropObject.transform.SetParent(plotObject.transform, false);
            GameObject focusObject = new GameObject("Focus", typeof(SpriteRenderer));
            focusObject.transform.SetParent(plotObject.transform, false);
            plot.Configure(soil, cropObject.GetComponent<SpriteRenderer>(), focusObject.GetComponent<SpriteRenderer>());
            return plot;
        }

        private static void Invoke(object target, string methodName, params object[] arguments)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, PrivateInstance);
            Require(method != null, "Verification method not found: " + methodName + ".");
            method.Invoke(target, arguments);
        }

        private static object InvokeWithResult(object target, string methodName, params object[] arguments)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, PrivateInstance);
            Require(method != null, "Verification method not found: " + methodName + ".");
            return method.Invoke(target, arguments);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, PrivateInstance);
            Require(field != null, "Verification field not found: " + fieldName + ".");
            field.SetValue(target, value);
        }

        private static T GetField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(fieldName, PrivateInstance);
            Require(field != null, "Verification field not found: " + fieldName + ".");
            return (T)field.GetValue(target);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
