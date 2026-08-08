using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Petalpals
{
    public sealed class PetalpalsGameController : MonoBehaviour
    {
        private enum FarmTool
        {
            Hoe,
            Seeds,
            WateringCan
        }

        private enum OpenPanel
        {
            None,
            Shop,
            Inventory,
            Collection
        }

        [Header("Scene")]
        [SerializeField] private PlayerMovement player;
        [SerializeField] private FarmerChoiceController farmerChoice;
        [SerializeField] private CropDefinition[] cropDefinitions;
        [SerializeField] private FarmPlot[] plots;

        [Header("Course Demo Tuning")]
        [SerializeField, Min(2f)] private float secondsPerDay = 5f;
        [SerializeField, Min(1)] private int petalpalThreshold = 5;
        [SerializeField, Min(1)] private int originalDesignThreshold = 50;
        [SerializeField] private int startingCoins = 40;

        private readonly Dictionary<CropDefinition, int> seedInventory = new Dictionary<CropDefinition, int>();
        private readonly Dictionary<CropDefinition, int> cropInventory = new Dictionary<CropDefinition, int>();
        private readonly Dictionary<CropDefinition, int> harvestCounts = new Dictionary<CropDefinition, int>();
        private readonly Dictionary<CropDefinition, int> plantCounts = new Dictionary<CropDefinition, int>();
        private readonly HashSet<CropDefinition> discoveredPetalpals = new HashSet<CropDefinition>();
        private readonly HashSet<CropDefinition> reservedPetalpals = new HashSet<CropDefinition>();
        private readonly List<PetalpalCompanion> roamingPetalpals = new List<PetalpalCompanion>();
        private readonly HashSet<string> metTownsfolk = new HashSet<string>();
        private readonly HashSet<string> completedTownsfolkStories = new HashSet<string>();
        private CropDefinition firstPetalpalCrop;

        private FarmTool selectedTool = FarmTool.Hoe;
        private OpenPanel openPanel;
        private FarmPlot focusedPlot;
        private int selectedCropIndex;
        private int shopCropIndex;
        private int coins;
        private int totalCropsSold;
        private int currentDay = 1;
        private float dayTimer;
        private string message = "Till a plot, plant a seed, water it, and let three quick days pass.";
        private float messageTimer = 8f;
        private bool completionLetterOpen;
        private bool completionLetterSeen;
        private bool webEndScreenOpen;
        private int collectionPage;
        private bool stylesUseLargeLayout;
        private bool stylesBuilt;

        private GUIStyle titleStyle;
        private GUIStyle headingStyle;
        private GUIStyle bodyStyle;
        private GUIStyle smallStyle;
        private GUIStyle centeredStyle;
        private GUIStyle cardStyle;
        private GUIStyle toolButtonStyle;
        private GUIStyle selectedToolButtonStyle;
        private GUIStyle darkTextStyle;
        private GUIStyle darkSmallStyle;
        private GUIStyle darkHeadingStyle;
        private GUIStyle badgeStyle;
        private GUIStyle panelButtonStyle;
        private GUIStyle toastStyle;

        public CropDefinition[] CropDefinitions => cropDefinitions;
        public FarmPlot[] Plots => plots;
        public int PetalpalThreshold => petalpalThreshold;
        public int OriginalDesignThreshold => originalDesignThreshold;
        public int CurrentDay => currentDay;
        public int TotalCropsSold => totalCropsSold;
        public int DiscoveredPetalpalCount => discoveredPetalpals.Count;
        public int MetTownsfolkCount => metTownsfolk.Count;
        public int CompletedTownsfolkStoryCount => completedTownsfolkStories.Count;
        public bool CompletionLetterOpen => completionLetterOpen;
        public bool HasOpenPanel => openPanel != OpenPanel.None;
        public bool IsToastVisible => messageTimer > 0f;
        public bool NeighborPromptActive { get; set; }
        public bool BlocksWorldOverlays => completionLetterOpen || HasOpenPanel || InputPaused;
        public bool InputPaused { get; set; }
        public CropDefinition FirstPetalpalCrop => firstPetalpalCrop;
        public string FirstPetalpalName => firstPetalpalCrop == null ? string.Empty : firstPetalpalCrop.PetalpalName;
        public bool HasFirstPetalpalBond => firstPetalpalCrop != null;

        public bool HasDiscoveredPetalpalAt(int cropIndex)
        {
            return cropDefinitions != null
                && cropIndex >= 0
                && cropIndex < cropDefinitions.Length
                && discoveredPetalpals.Contains(cropDefinitions[cropIndex]);
        }

        public bool IsFirstPetalpal(CropDefinition crop)
        {
            return crop != null && crop == firstPetalpalCrop;
        }

        public CropDefinition GetTownsfolkLinkedCrop(int townspersonIndex)
        {
            if (cropDefinitions == null || firstPetalpalCrop == null || townspersonIndex < 0)
            {
                return null;
            }

            int remainingIndex = 0;
            foreach (CropDefinition crop in cropDefinitions)
            {
                if (crop == null || crop == firstPetalpalCrop)
                {
                    continue;
                }

                if (remainingIndex == townspersonIndex)
                {
                    return crop;
                }
                remainingIndex++;
            }

            return null;
        }

        public bool HasDiscoveredTownsfolkLinkedPetalpal(int townspersonIndex)
        {
            CropDefinition linkedCrop = GetTownsfolkLinkedCrop(townspersonIndex);
            return linkedCrop != null && discoveredPetalpals.Contains(linkedCrop);
        }

        public string GetTownsfolkLinkedPetalpalName(int townspersonIndex)
        {
            CropDefinition linkedCrop = GetTownsfolkLinkedCrop(townspersonIndex);
            return linkedCrop == null ? "a Petalpal" : linkedCrop.PetalpalName;
        }

        public string GetTownsfolkLinkedCropName(int townspersonIndex)
        {
            CropDefinition linkedCrop = GetTownsfolkLinkedCrop(townspersonIndex);
            return linkedCrop == null ? "crop" : linkedCrop.DisplayName;
        }

        public string GetBondedCharacterName(CropDefinition crop)
        {
            if (crop == null)
            {
                return string.Empty;
            }
            if (crop == firstPetalpalCrop)
            {
                return FarmerDisplayName;
            }

            string[] neighbors =
            {
                "Rowan",
                "Maeve",
                "Jun",
                farmerChoice != null && farmerChoice.SelectedFarmer == "Girl" ? "Theo" : "Nora"
            };
            for (int i = 0; i < neighbors.Length; i++)
            {
                if (GetTownsfolkLinkedCrop(i) == crop)
                {
                    return neighbors[i];
                }
            }
            return "Willowroot";
        }

        private string FarmerDisplayName
        {
            get
            {
                return farmerChoice != null && !string.IsNullOrWhiteSpace(farmerChoice.PlayerName)
                    ? farmerChoice.PlayerName
                    : "the farmer";
            }
        }

        public int TotalHarvested
        {
            get
            {
                int total = 0;
                foreach (int count in harvestCounts.Values)
                {
                    total += count;
                }
                return total;
            }
        }

        public void Configure(
            PlayerMovement movement,
            FarmerChoiceController choiceController,
            CropDefinition[] definitions,
            FarmPlot[] farmPlots,
            float dayLengthSeconds,
            int courseThreshold,
            int fullDesignThreshold,
            int initialCoins
        )
        {
            player = movement;
            farmerChoice = choiceController;
            cropDefinitions = definitions;
            plots = farmPlots;
            secondsPerDay = Mathf.Max(2f, dayLengthSeconds);
            petalpalThreshold = Mathf.Max(1, courseThreshold);
            originalDesignThreshold = Mathf.Max(petalpalThreshold, fullDesignThreshold);
            startingCoins = Mathf.Max(0, initialCoins);
        }

        public bool TryPrepareEndingPreview()
        {
            // This state shortcut is available only to the standalone evidence
            // harness. Normal play must still earn five Petalpals and close all
            // four final memories through CheckForCompletion().
            if (!HasEndingPreviewArgument() || cropDefinitions == null || cropDefinitions.Length < 5)
            {
                return false;
            }

            for (int i = 0; i < 5; i++)
            {
                if (cropDefinitions[i] == null)
                {
                    return false;
                }
            }

            discoveredPetalpals.Clear();
            metTownsfolk.Clear();
            completedTownsfolkStories.Clear();
            reservedPetalpals.Clear();
            firstPetalpalCrop = cropDefinitions[0];
            for (int i = 0; i < 5; i++)
            {
                discoveredPetalpals.Add(cropDefinitions[i]);
            }

            string courier = farmerChoice != null && farmerChoice.SelectedFarmer == "Girl" ? "Theo" : "Nora";
            string[] completedNames = { "Rowan", "Maeve", "Jun", courier };
            foreach (string personName in completedNames)
            {
                metTownsfolk.Add(personName);
                completedTownsfolkStories.Add(personName);
            }

            completionLetterSeen = false;
            completionLetterOpen = false;
            openPanel = OpenPanel.None;
            NeighborPromptActive = false;
            CheckForCompletion();
            return completionLetterOpen
                && discoveredPetalpals.Count == 5
                && completedTownsfolkStories.Count == 4;
        }

        private static bool HasEndingPreviewArgument()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return false;
#else
            foreach (string argument in System.Environment.GetCommandLineArgs())
            {
                if (argument.StartsWith("--petalpals-ending-preview=", System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
#endif
        }

        private void Start()
        {
            coins = startingCoins;

            foreach (CropDefinition crop in cropDefinitions)
            {
                seedInventory[crop] = 0;
                cropInventory[crop] = 0;
                harvestCounts[crop] = 0;
                plantCounts[crop] = 0;
            }

            if (cropDefinitions.Length > 0)
            {
                seedInventory[cropDefinitions[0]] = 8;
            }

            ApplyPreviewPanelArgument();
        }

        private void ApplyPreviewPanelArgument()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            foreach (string argument in System.Environment.GetCommandLineArgs())
            {
                if (argument.StartsWith("--petalpals-shop-preview=", System.StringComparison.OrdinalIgnoreCase))
                {
                    openPanel = OpenPanel.Shop;
                }
                else if (argument.StartsWith("--petalpals-inventory-preview=", System.StringComparison.OrdinalIgnoreCase))
                {
                    openPanel = OpenPanel.Inventory;
                }
                else if (argument.StartsWith("--petalpals-petaldex-preview=", System.StringComparison.OrdinalIgnoreCase))
                {
                    openPanel = OpenPanel.Collection;
                }
            }
#endif
        }

        private void Update()
        {
            if (farmerChoice != null && !farmerChoice.HasChosenFarmer)
            {
                dayTimer = 0f;
                return;
            }

            if (InputPaused)
            {
                dayTimer = 0f;
                return;
            }

            UpdateDayCycle();
            UpdateFocus();
            UpdatePanelInput();

            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
            }

            if (openPanel != OpenPanel.None)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                selectedTool = FarmTool.Hoe;
                ShowMessage("Hoe selected. Press E beside an untilled plot.");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                selectedTool = FarmTool.Seeds;
                ShowMessage("Seed bag selected: " + SelectedCrop.DisplayName + ".");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                selectedTool = FarmTool.WateringCan;
                ShowMessage("Watering can selected. Press E beside a planted plot.");
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                CycleSeed(-1);
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                CycleSeed(1);
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                UseCurrentTool();
            }
        }

        private CropDefinition SelectedCrop => cropDefinitions[Mathf.Clamp(selectedCropIndex, 0, cropDefinitions.Length - 1)];

        private void UpdateDayCycle()
        {
            dayTimer += Time.deltaTime;
            if (dayTimer < secondsPerDay)
            {
                return;
            }

            dayTimer -= secondsPerDay;
            currentDay++;
            foreach (FarmPlot plot in plots)
            {
                plot.AdvanceDay(this);
            }

            ShowMessage("Day " + currentDay + " begins. Watered crops advanced one growth stage.");
        }

        private void UpdateFocus()
        {
            FarmPlot nextFocus = null;
            float closestDistance = 1.65f;

            if (player != null)
            {
                foreach (FarmPlot plot in plots)
                {
                    float distance = Vector2.Distance(player.transform.position, plot.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        nextFocus = plot;
                    }
                }
            }

            if (focusedPlot == nextFocus)
            {
                return;
            }

            if (focusedPlot != null)
            {
                focusedPlot.SetFocused(false);
            }

            focusedPlot = nextFocus;
            if (focusedPlot != null)
            {
                focusedPlot.SetFocused(true);
            }
        }

        private void UpdatePanelInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                openPanel = OpenPanel.None;
                if (player != null)
                {
                    player.InputEnabled = true;
                }
            }

            if (Input.GetKeyDown(KeyCode.B))
            {
                TogglePanel(OpenPanel.Shop);
            }
            else if (Input.GetKeyDown(KeyCode.I))
            {
                TogglePanel(OpenPanel.Inventory);
            }
            else if (Input.GetKeyDown(KeyCode.Tab))
            {
                TogglePanel(OpenPanel.Collection);
            }

            if (openPanel == OpenPanel.Collection)
            {
                int columns = Screen.width >= 1180f ? 3 : (Screen.width >= 760f ? 2 : 1);
                int pageCount = Mathf.Max(1, Mathf.CeilToInt(cropDefinitions.Length / (float)(columns * 2)));
                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Q))
                {
                    collectionPage = (collectionPage - 1 + pageCount) % pageCount;
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.R))
                {
                    collectionPage = (collectionPage + 1) % pageCount;
                }
                return;
            }

            if (openPanel != OpenPanel.Shop)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                shopCropIndex = (shopCropIndex - 1 + cropDefinitions.Length) % cropDefinitions.Length;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                shopCropIndex = (shopCropIndex + 1) % cropDefinitions.Length;
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                BuySeed(cropDefinitions[shopCropIndex]);
            }
            else if (Input.GetKeyDown(KeyCode.X))
            {
                SellCrop(cropDefinitions[shopCropIndex]);
            }
        }

        private void TogglePanel(OpenPanel panel)
        {
            openPanel = openPanel == panel ? OpenPanel.None : panel;
            if (player != null)
            {
                player.InputEnabled = openPanel == OpenPanel.None;
            }
        }

        private void CycleSeed(int direction)
        {
            selectedCropIndex = (selectedCropIndex + direction + cropDefinitions.Length) % cropDefinitions.Length;
            selectedTool = FarmTool.Seeds;
            ShowMessage(
                SelectedCrop.DisplayName + " selected - " + GetValue(seedInventory, SelectedCrop) + " seed(s)"
                + (IsUnlocked(SelectedCrop) ? string.Empty : " - locked in shop")
            );
        }

        private void UseCurrentTool()
        {
            if (focusedPlot == null)
            {
                ShowMessage("Move closer to one of the highlighted soil squares.");
                return;
            }

            if (focusedPlot.IsMature)
            {
                Harvest(focusedPlot);
                return;
            }

            switch (selectedTool)
            {
                case FarmTool.Hoe:
                    ShowMessage(focusedPlot.Till() ? "The soil is tilled and ready for seeds." : "That plot cannot be tilled right now.");
                    break;

                case FarmTool.Seeds:
                    PlantSelectedSeed();
                    break;

                case FarmTool.WateringCan:
                    ShowMessage(focusedPlot.Water() ? "The crop is watered and will grow each quick day." : "Plant a seed here before watering.");
                    break;
            }
        }

        private void PlantSelectedSeed()
        {
            CropDefinition crop = SelectedCrop;
            if (!IsUnlocked(crop))
            {
                ShowMessage(crop.DisplayName + " seeds unlock after " + crop.UnlockSalesRequired + " total crop sale(s).");
                return;
            }

            if (GetValue(seedInventory, crop) <= 0)
            {
                ShowMessage("No " + crop.DisplayName + " seeds. Press B to visit the village shop.");
                return;
            }

            bool petalpalCandidate = TryReservePetalpal(crop);
            if (!focusedPlot.Plant(crop, petalpalCandidate))
            {
                if (petalpalCandidate)
                {
                    reservedPetalpals.Remove(crop);
                }
                ShowMessage("Till an empty plot before planting.");
                return;
            }

            seedInventory[crop]--;
            plantCounts[crop] = GetValue(plantCounts, crop) + 1;
            ShowMessage(
                petalpalCandidate
                    ? "The sixth " + crop.DisplayName + " seed feels magical. Water it after harvesting the first five."
                    : crop.DisplayName + " planted. Select the watering can with 3."
            );
        }

        private void Harvest(FarmPlot plot)
        {
            if (plot != null
                && plot.IsPetalpalCrop
                && GetValue(harvestCounts, plot.PlantedCrop) < petalpalThreshold)
            {
                int stillNeeded = petalpalThreshold - GetValue(harvestCounts, plot.PlantedCrop);
                ShowMessage("This special crop is waiting. Harvest " + stillNeeded + " more normal " + plot.PlantedCrop.DisplayName + " crop(s) first.");
                return;
            }

            bool isPetalpal;
            CropDefinition crop = plot.Harvest(out isPetalpal);
            if (crop == null)
            {
                return;
            }

            reservedPetalpals.Remove(crop);
            if (isPetalpal)
            {
                bool becameFirstFriend = firstPetalpalCrop == null;
                if (becameFirstFriend)
                {
                    firstPetalpalCrop = crop;
                }
                discoveredPetalpals.Add(crop);
                SpawnPetalpalCompanion(crop, plot.transform.position);
                if (discoveredPetalpals.Count >= 5)
                {
                    ShowMessage(
                        "All five little friends are home! Hear Rowan, Maeve, Jun, and "
                        + (farmerChoice != null && farmerChoice.SelectedFarmer == "Girl" ? "Theo" : "Nora")
                        + " share their closing memories."
                    );
                }
                else if (becameFirstFriend)
                {
                    ShowMessage(
                        crop.PetalpalName + " chose " + FarmerDisplayName
                        + " as its lifelong friend. This little pal makes the farm feel like home."
                    );
                }
                else
                {
                    ShowMessage(crop.PetalpalName + " joined your farm! It now runs around outside and has a page in the PetalDex.");
                }
                CheckForCompletion();
                return;
            }

            cropInventory[crop] = GetValue(cropInventory, crop) + 1;
            harvestCounts[crop] = GetValue(harvestCounts, crop) + 1;
            int remaining = Mathf.Max(0, petalpalThreshold - harvestCounts[crop]);
            ShowMessage(
                remaining == 0
                    ? "Five collected! The sixth " + crop.DisplayName + " you planted will become " + crop.PetalpalName + "."
                    : crop.DisplayName + " harvested. " + remaining + " more until its Petalpal can appear."
            );
        }

        private void SpawnPetalpalCompanion(CropDefinition crop, Vector3 plotPosition)
        {
            GameObject companionObject = new GameObject(
                crop.PetalpalName + " Farm Friend",
                typeof(SpriteRenderer),
                typeof(Rigidbody2D),
                typeof(BoxCollider2D),
                typeof(PetalpalCompanion)
            );
            SpriteRenderer renderer = companionObject.GetComponent<SpriteRenderer>();
            renderer.sprite = crop.PetalpalSprite;
            renderer.sortingOrder = 18;

            Rigidbody2D companionBody = companionObject.GetComponent<Rigidbody2D>();
            companionBody.bodyType = RigidbodyType2D.Kinematic;
            companionBody.gravityScale = 0f;
            companionBody.freezeRotation = true;
            companionBody.interpolation = RigidbodyInterpolation2D.Interpolate;

            BoxCollider2D companionCollider = companionObject.GetComponent<BoxCollider2D>();
            companionCollider.size = new Vector2(0.66f, 0.72f);
            companionCollider.offset = new Vector2(0f, -0.08f);

            PetalpalCompanion companion = companionObject.GetComponent<PetalpalCompanion>();
            Vector2 spawn = (Vector2)plotPosition + Random.insideUnitCircle * 0.35f;
            companion.Configure(
                crop.PetalpalSprite,
                crop.PetalpalRunSprite,
                spawn,
                player == null ? null : player.transform,
                crop.PetalpalName,
                PetalpalChatter(crop),
                IsFirstPetalpal(crop),
                this
            );
            roamingPetalpals.Add(companion);
        }

        private static string PetalpalChatter(CropDefinition crop)
        {
            string name = crop == null ? string.Empty : crop.PetalpalName;
            switch (name)
            {
                case "Cornocopia": return "Koru-kip!";
                case "Berrybell": return "Berri-bell!";
                case "Carrohare": return "Roo-rii!";
                case "Pumpkit": return "Pum-pum!";
                case "Turnipuff": return "Tuu-puff!";
                default: return "Pip-pip!";
            }
        }

        public bool TryReservePetalpal(CropDefinition crop)
        {
            if (crop == null
                || discoveredPetalpals.Contains(crop)
                || reservedPetalpals.Contains(crop)
                || GetValue(plantCounts, crop) + 1 != petalpalThreshold + 1)
            {
                return false;
            }

            reservedPetalpals.Add(crop);
            return true;
        }

        private bool IsUnlocked(CropDefinition crop)
        {
            return crop != null && totalCropsSold >= crop.UnlockSalesRequired;
        }

        private void BuySeed(CropDefinition crop)
        {
            if (!IsUnlocked(crop))
            {
                ShowMessage("Locked: sell " + crop.UnlockSalesRequired + " total crop(s) to unlock " + crop.DisplayName + ".");
                return;
            }

            if (coins < crop.SeedPrice)
            {
                ShowMessage("Not enough coins for that seed.");
                return;
            }

            coins -= crop.SeedPrice;
            seedInventory[crop] = GetValue(seedInventory, crop) + 1;
            ShowMessage("Bought one " + crop.DisplayName + " seed.");
        }

        private void SellCrop(CropDefinition crop)
        {
            if (GetValue(cropInventory, crop) <= 0)
            {
                ShowMessage("No harvested " + crop.DisplayName + " to sell.");
                return;
            }

            cropInventory[crop]--;
            coins += crop.SellPrice;
            totalCropsSold++;
            ShowMessage(
                "Sold " + crop.DisplayName + " for " + crop.SellPrice + " coins. "
                + totalCropsSold + " total crop(s) sold."
            );
        }

        private static int GetValue(Dictionary<CropDefinition, int> values, CropDefinition crop)
        {
            int result;
            return crop != null && values.TryGetValue(crop, out result) ? result : 0;
        }

        private void ShowMessage(string value)
        {
            message = value;
            messageTimer = 5f;
        }

        public void NotifyTownspersonConversation(string townspersonName)
        {
            NotifyTownspersonConversation(townspersonName, discoveredPetalpals.Count >= 5);
        }

        public void NotifyTownspersonConversation(string townspersonName, bool completedEndingStory)
        {
            if (!string.IsNullOrWhiteSpace(townspersonName))
            {
                metTownsfolk.Add(townspersonName);
                if (completedEndingStory)
                {
                    completedTownsfolkStories.Add(townspersonName);
                }
            }
            CheckForCompletion();
        }

        private void CheckForCompletion()
        {
            if (completionLetterSeen
                || completionLetterOpen
                || discoveredPetalpals.Count < 5
                || completedTownsfolkStories.Count < 4)
            {
                return;
            }

            completionLetterOpen = true;
            openPanel = OpenPanel.None;
            InputPaused = true;
            if (player != null)
            {
                player.InputEnabled = false;
            }
        }

        private void DrawCompletionLetter()
        {
            GUI.color = new Color32(190, 166, 132, 255);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            bool largeLayout = Screen.height >= 900f;
            float width = Mathf.Min(largeLayout ? 1160f : 1100f, Screen.width - 24f);
            float height = Mathf.Min(largeLayout ? 780f : 700f, Screen.height - 16f);
            Rect letter = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawColorPanel(letter, new Color32(90, 65, 54, 255), new Color32(242, 232, 210, 255), 8f);

            Rect ribbon = new Rect(letter.x + 30f, letter.y + 22f, letter.width - 60f, largeLayout ? 62f : 58f);
            DrawColorPanel(ribbon, new Color32(63, 85, 69, 255), new Color32(137, 151, 123, 255), 4f);
            GUI.Label(ribbon, "ONE LAST LETTER FROM GRANDMOTHER MARIANNA", badgeStyle);

            string letterText = BuildFinalLetterText();
            float buttonHeight = largeLayout ? 58f : 54f;
            float buttonY = letter.yMax - buttonHeight - 24f;
            Rect bodyRect = new Rect(
                letter.x + 52f,
                ribbon.yMax + 20f,
                letter.width - 104f,
                buttonY - ribbon.yMax - 38f
            );
            GUI.Label(bodyRect, letterText, darkTextStyle);

            float buttonWidth = (letter.width - 132f) / 3f;
            if (GUI.Button(new Rect(letter.x + 36f, buttonY, buttonWidth, buttonHeight), "CONTINUE FARMING", panelButtonStyle))
            {
                completionLetterOpen = false;
                completionLetterSeen = true;
                InputPaused = false;
                if (player != null)
                {
                    player.InputEnabled = true;
                }
                ShowMessage("Marianna's final letter is safe in your memories. The farm is still yours to enjoy.");
            }

            if (GUI.Button(new Rect(letter.x + 48f + buttonWidth, buttonY, buttonWidth, buttonHeight), "END GAME", panelButtonStyle))
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                OpenWebEndScreen();
#elif UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }

            if (GUI.Button(new Rect(letter.x + 60f + buttonWidth * 2f, buttonY, buttonWidth, buttonHeight), "RESTART STORY", panelButtonStyle))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void OpenWebEndScreen()
        {
            completionLetterOpen = false;
            webEndScreenOpen = true;
            openPanel = OpenPanel.None;
            NeighborPromptActive = false;
            InputPaused = true;
            if (player != null)
            {
                player.InputEnabled = false;
            }
        }

        private void DrawWebEndScreen()
        {
            GUI.color = new Color32(190, 166, 132, 255);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            float width = Mathf.Min(780f, Screen.width - 24f);
            float height = Mathf.Min(470f, Screen.height - 16f);
            Rect card = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawColorPanel(card, new Color32(90, 65, 54, 255), new Color32(242, 232, 210, 255), 8f);

            Rect ribbon = new Rect(card.x + 28f, card.y + 24f, card.width - 56f, 64f);
            DrawColorPanel(ribbon, new Color32(63, 85, 69, 255), new Color32(137, 151, 123, 255), 4f);
            GUI.Label(ribbon, "THANK YOU FOR PLAYING PETALPALS!", badgeStyle);

            GUI.Label(
                new Rect(card.x + 52f, ribbon.yMax + 24f, card.width - 104f, 150f),
                "You helped Willowroot Farm bloom. Every Petalpal is safe, and every neighbor has a new memory to treasure.\n\n"
                + "Grandmother Marianna would be very proud of you.",
                darkTextStyle
            );

            float buttonWidth = Mathf.Min(360f, card.width - 104f);
            float buttonX = card.x + (card.width - buttonWidth) * 0.5f;
            if (GUI.Button(new Rect(buttonX, card.yMax - 140f, buttonWidth, 58f), "PLAY AGAIN FROM THE START", panelButtonStyle))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            if (GUI.Button(new Rect(buttonX, card.yMax - 72f, buttonWidth, 50f), "READ MARIANNA'S LETTER AGAIN", panelButtonStyle))
            {
                webEndScreenOpen = false;
                completionLetterOpen = true;
            }
        }

        private string BuildFinalLetterText()
        {
            string firstFriend = string.IsNullOrWhiteSpace(FirstPetalpalName) ? "your first Petalpal" : FirstPetalpalName;
            string courier = farmerChoice != null && farmerChoice.SelectedFarmer == "Girl" ? "Theo" : "Nora";
            return
                "Dear " + FarmerDisplayName + ",\n\n"
                + "You brought every Petalpal home. You also listened to every friend who was waiting for you.\n\n"
                + firstFriend + " chose you first. This little friend made the farm feel like home. You will love and care for "
                + firstFriend + " for your whole life, just like a family's oldest and dearest pet.\n\n"
                + GetTownsfolkLinkedPetalpalName(0) + " helped Rowan remember that old love can become a kind friendship. "
                + GetTownsfolkLinkedPetalpalName(1) + " kept Maeve's happy childhood memories close. "
                + GetTownsfolkLinkedPetalpalName(2) + " helped Jun follow a dream of farming. "
                + GetTownsfolkLinkedPetalpalName(3) + " helped " + courier + " find the courage to begin a new friendship with you.\n\n"
                + "You filled this home with family, friendship, love, and work you care about. I am very proud of you.\n\n"
                + "Love always,\nGrandmother Marianna";
        }

        private void OnGUI()
        {
            if (farmerChoice != null && !farmerChoice.HasChosenFarmer)
            {
                return;
            }

            BuildStyles();
            if (webEndScreenOpen)
            {
                DrawWebEndScreen();
                return;
            }
            if (completionLetterOpen)
            {
                DrawCompletionLetter();
                return;
            }

            if (InputPaused)
            {
                return;
            }

            DrawToolPanel();
            if (!NeighborPromptActive)
            {
                DrawContextPrompt();
            }

            if (completionLetterSeen)
            {
                Rect letterButton = new Rect(Screen.width - 316f, 16f, 300f, 64f);
                if (GUI.Button(letterButton, "READ MARIANNA'S LETTER", panelButtonStyle))
                {
                    completionLetterOpen = true;
                    openPanel = OpenPanel.None;
                    InputPaused = true;
                    if (player != null)
                    {
                        player.InputEnabled = false;
                    }
                    return;
                }
            }

            if (messageTimer > 0f)
            {
                Rect messagePanel = GetToastPanelRect();
                DrawColorPanel(messagePanel, new Color32(97, 64, 55, 255), new Color32(255, 246, 211, 245), 3f);
                GUI.Label(new Rect(messagePanel.x + 14f, messagePanel.y + 5f, messagePanel.width - 28f, messagePanel.height - 10f), message, toastStyle);
            }

            switch (openPanel)
            {
                case OpenPanel.Shop:
                    DrawShop();
                    break;
                case OpenPanel.Inventory:
                    DrawInventory();
                    break;
                case OpenPanel.Collection:
                    DrawCollection();
                    break;
            }
        }

        private void BuildStyles()
        {
            bool useLargeLayout = Screen.height >= 900f;
            if (stylesBuilt
                && stylesUseLargeLayout == useLargeLayout
                && titleStyle != null
                && panelButtonStyle != null
                && toastStyle != null)
            {
                return;
            }

            stylesBuilt = true;
            stylesUseLargeLayout = useLargeLayout;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 32,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color32(255, 244, 196, 255) }
            };
            headingStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 21,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                wordWrap = true,
                normal = { textColor = new Color32(231, 236, 218, 255) }
            };
            centeredStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            cardStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.UpperLeft,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            darkTextStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 21,
                wordWrap = true,
                normal = { textColor = new Color32(63, 49, 55, 255) }
            };
            darkHeadingStyle = new GUIStyle(darkTextStyle)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
            darkSmallStyle = new GUIStyle(darkTextStyle)
            {
                fontSize = 20
            };
            badgeStyle = new GUIStyle(darkTextStyle)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            toolButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                padding = new RectOffset(8, 8, 8, 8),
                normal =
                {
                    textColor = new Color32(72, 52, 48, 255),
                    background = MakeTexture(new Color32(215, 201, 165, 255))
                },
                hover =
                {
                    textColor = new Color32(72, 52, 48, 255),
                    background = MakeTexture(new Color32(238, 233, 218, 255))
                }
            };
            selectedToolButtonStyle = new GUIStyle(toolButtonStyle)
            {
                normal =
                {
                    textColor = new Color32(61, 40, 42, 255),
                    background = MakeTexture(new Color32(137, 151, 123, 255))
                },
                hover =
                {
                    textColor = new Color32(61, 40, 42, 255),
                    background = MakeTexture(new Color32(154, 160, 155, 255))
                }
            };

            ConfigureButtonState(toolButtonStyle.normal, new Color32(72, 52, 48, 255), new Color32(215, 201, 165, 255));
            ConfigureButtonState(toolButtonStyle.hover, new Color32(72, 52, 48, 255), new Color32(238, 233, 218, 255));
            ConfigureButtonState(toolButtonStyle.active, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(toolButtonStyle.focused, new Color32(72, 52, 48, 255), new Color32(215, 201, 165, 255));
            ConfigureButtonState(toolButtonStyle.onNormal, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(toolButtonStyle.onHover, new Color32(72, 52, 48, 255), new Color32(207, 216, 217, 255));
            ConfigureButtonState(toolButtonStyle.onActive, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(toolButtonStyle.onFocused, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));

            ConfigureButtonState(selectedToolButtonStyle.normal, new Color32(61, 40, 42, 255), new Color32(137, 151, 123, 255));
            ConfigureButtonState(selectedToolButtonStyle.hover, new Color32(61, 40, 42, 255), new Color32(154, 160, 155, 255));
            ConfigureButtonState(selectedToolButtonStyle.active, new Color32(61, 40, 42, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(selectedToolButtonStyle.focused, new Color32(61, 40, 42, 255), new Color32(137, 151, 123, 255));
            ConfigureButtonState(selectedToolButtonStyle.onNormal, new Color32(61, 40, 42, 255), new Color32(137, 151, 123, 255));
            ConfigureButtonState(selectedToolButtonStyle.onHover, new Color32(61, 40, 42, 255), new Color32(154, 160, 155, 255));
            ConfigureButtonState(selectedToolButtonStyle.onActive, new Color32(61, 40, 42, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(selectedToolButtonStyle.onFocused, new Color32(61, 40, 42, 255), new Color32(137, 151, 123, 255));

            panelButtonStyle = new GUIStyle(toolButtonStyle)
            {
                fontSize = 21,
                padding = new RectOffset(8, 8, 5, 5)
            };

            toastStyle = new GUIStyle(centeredStyle);
            Color32 toastInk = new Color32(45, 41, 37, 255);
            toastStyle.normal.textColor = toastInk;
            toastStyle.hover.textColor = toastInk;
            toastStyle.active.textColor = toastInk;
            toastStyle.focused.textColor = toastInk;
            toastStyle.onNormal.textColor = toastInk;
            toastStyle.onHover.textColor = toastInk;
            toastStyle.onActive.textColor = toastInk;
            toastStyle.onFocused.textColor = toastInk;

            Color32 darkInk = new Color32(63, 49, 55, 255);
            ConfigureTextStateColors(darkTextStyle, darkInk);
            ConfigureTextStateColors(darkSmallStyle, darkInk);
            ConfigureTextStateColors(darkHeadingStyle, darkInk);
            ConfigureTextStateColors(badgeStyle, darkInk);

            ConfigureTextStateColors(titleStyle, new Color32(255, 244, 196, 255));
            ConfigureTextStateColors(headingStyle, new Color32(255, 255, 255, 255));
            ConfigureTextStateColors(bodyStyle, new Color32(255, 255, 255, 255));
            ConfigureTextStateColors(smallStyle, new Color32(231, 236, 218, 255));
            ConfigureTextStateColors(centeredStyle, new Color32(255, 255, 255, 255));
            ConfigureTextStateColors(cardStyle, new Color32(255, 255, 255, 255));

            if (useLargeLayout)
            {
                titleStyle.fontSize = 36;
                headingStyle.fontSize = 27;
                bodyStyle.fontSize = 23;
                smallStyle.fontSize = 22;
                centeredStyle.fontSize = 22;
                cardStyle.fontSize = 22;
                darkTextStyle.fontSize = 23;
                darkHeadingStyle.fontSize = 27;
                darkSmallStyle.fontSize = 22;
                badgeStyle.fontSize = 22;
                toolButtonStyle.fontSize = 22;
                selectedToolButtonStyle.fontSize = 22;
                panelButtonStyle.fontSize = 22;
                toastStyle.fontSize = 22;
            }
        }

        private static void ConfigureTextStateColors(GUIStyle style, Color32 text)
        {
            style.normal.textColor = text;
            style.hover.textColor = text;
            style.active.textColor = text;
            style.focused.textColor = text;
            style.onNormal.textColor = text;
            style.onHover.textColor = text;
            style.onActive.textColor = text;
            style.onFocused.textColor = text;
        }

        private static void ConfigureButtonState(GUIStyleState state, Color32 text, Color32 background)
        {
            state.textColor = text;
            state.background = MakeTexture(background);
        }

        private static Texture2D MakeTexture(Color32 color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private static void DrawColorPanel(Rect rect, Color32 border, Color32 fill, float borderSize = 4f)
        {
            Color previous = GUI.color;
            GUI.color = border;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = fill;
            GUI.DrawTexture(
                new Rect(rect.x + borderSize, rect.y + borderSize, rect.width - borderSize * 2f, rect.height - borderSize * 2f),
                Texture2D.whiteTexture
            );
            GUI.color = previous;
        }

        private void DrawStatusPanel()
        {
            Rect status = new Rect(Screen.width - 292f, 14f, 276f, 138f);
            DrawColorPanel(status, new Color32(63, 85, 69, 255), new Color32(224, 226, 211, 248), 5f);

            Rect titleRibbon = new Rect(status.x + 13f, status.y + 12f, status.width - 26f, 30f);
            DrawColorPanel(titleRibbon, new Color32(90, 65, 54, 255), new Color32(138, 95, 71, 255), 3f);
            GUI.Label(titleRibbon, "PETALDEX FIELD GUIDE", badgeStyle);

            int discovered = discoveredPetalpals.Count;
            GUI.Label(new Rect(status.x + 16f, status.y + 50f, 150f, 26f), "Farm Day " + currentDay, darkHeadingStyle);
            GUI.Label(
                new Rect(status.x + 16f, status.y + 78f, 154f, 48f),
                "Sunset in " + Mathf.CeilToInt(secondsPerDay - dayTimer) + " sec\n"
                + "Pals found: " + discovered + "/5",
                darkTextStyle
            );

            Rect coinBadge = new Rect(status.xMax - 94f, status.y + 52f, 76f, 31f);
            DrawColorPanel(coinBadge, new Color32(90, 65, 54, 255), new Color32(215, 201, 165, 255), 3f);
            GUI.Label(coinBadge, coins + " COINS", badgeStyle);

            Rect soldBadge = new Rect(status.xMax - 94f, status.y + 90f, 76f, 31f);
            DrawColorPanel(soldBadge, new Color32(82, 106, 120, 255), new Color32(154, 160, 155, 255), 3f);
            GUI.Label(soldBadge, totalCropsSold + " SOLD", badgeStyle);
        }

        private void DrawToolPanel()
        {
            Rect bar = GetBottomBarRect();
            DrawColorPanel(bar, new Color32(45, 41, 37, 255), new Color32(215, 201, 165, 250), 6f);

            CropDefinition crop = SelectedCrop;
            int progress = Mathf.Min(GetValue(harvestCounts, crop), petalpalThreshold);
            float sectionGap = 12f;
            float trackerWidth = Mathf.Clamp(bar.width * 0.23f, 280f, 340f);
            float infoWidth = Mathf.Clamp(bar.width * 0.27f, 330f, 390f);
            Rect tracker = new Rect(bar.x + 13f, bar.y + 13f, trackerWidth, bar.height - 26f);
            DrawColorPanel(tracker, new Color32(63, 85, 69, 255), new Color32(196, 205, 185, 255), 4f);
            GUI.Label(new Rect(tracker.x + 12f, tracker.y + 8f, tracker.width - 24f, 38f), "PETALDEX TRACKER", darkHeadingStyle);
            if (discoveredPetalpals.Contains(crop))
            {
                DrawSprite(new Rect(tracker.xMax - 88f, tracker.y + 48f, 74f, 74f), crop.PetalpalSprite);
            }
            else
            {
                Rect silhouette = new Rect(tracker.xMax - 80f, tracker.y + 56f, 58f, 58f);
                DrawColorPanel(silhouette, new Color32(63, 85, 69, 255), new Color32(137, 151, 123, 255), 3f);
                GUI.Label(silhouette, "?", centeredStyle);
            }

            GUI.Label(
                new Rect(tracker.x + 12f, tracker.y + 50f, tracker.width - 112f, 72f),
                crop.PetalpalName + "\n" + crop.PetalpalSpecies,
                darkTextStyle
            );
            GUI.Label(
                new Rect(tracker.x + 12f, tracker.y + 132f, tracker.width - 24f, tracker.height - 142f),
                discoveredPetalpals.Contains(crop)
                    ? "FRIEND FOUND! Look for it running around the farm."
                    : "Harvest progress: " + progress + " of " + petalpalThreshold
                        + "\n" + Mathf.Max(0, petalpalThreshold - progress) + " harvest(s) until the sixth seed awakens.",
                darkTextStyle
            );

            float hotbarX = tracker.xMax + sectionGap;
            float hotbarWidth = Mathf.Max(390f, bar.xMax - 13f - infoWidth - sectionGap - hotbarX);
            float slotGap = 8f;
            float slotWidth = (hotbarWidth - slotGap * 2f) / 3f;
            GUI.Label(new Rect(hotbarX, bar.y + 10f, hotbarWidth, 38f), "MY FARM TOOL BELT", darkHeadingStyle);
            float slotY = bar.y + 52f;
            float slotHeight = bar.height - 116f;
            DrawHotbarSlot(new Rect(hotbarX, slotY, slotWidth, slotHeight), FarmTool.Hoe, "1", "HOE", "Make soft soil\nThen press E");
            DrawHotbarSlot(
                new Rect(hotbarX + slotWidth + slotGap, slotY, slotWidth, slotHeight),
                FarmTool.Seeds,
                "2",
                "SEED BAG",
                crop.DisplayName + " x" + GetValue(seedInventory, crop) + "\nThen press E"
            );
            DrawHotbarSlot(
                new Rect(hotbarX + (slotWidth + slotGap) * 2f, slotY, slotWidth, slotHeight),
                FarmTool.WateringCan,
                "3",
                "WATER CAN",
                "Help crops grow\nThen press E"
            );

            float cropControlsY = bar.yMax - 54f;
            float seedX = hotbarX + slotWidth + slotGap;
            if (GUI.Button(new Rect(seedX, cropControlsY, slotWidth * 0.48f, 44f), "<  Q", panelButtonStyle))
            {
                CycleSeed(-1);
            }
            if (GUI.Button(new Rect(seedX + slotWidth * 0.52f, cropControlsY, slotWidth * 0.48f, 44f), "R  >", panelButtonStyle))
            {
                CycleSeed(1);
            }

            float menuX = bar.xMax - 13f - infoWidth;
            Rect guide = new Rect(menuX, bar.y + 13f, infoWidth, bar.height - 26f);
            DrawColorPanel(guide, new Color32(82, 106, 120, 255), new Color32(207, 216, 217, 255), 4f);
            GUI.Label(new Rect(guide.x + 12f, guide.y + 7f, guide.width - 24f, 38f), "FARM STATUS", darkHeadingStyle);
            GUI.Label(
                new Rect(guide.x + 12f, guide.y + 46f, guide.width - 24f, 96f),
                "DAY " + currentDay + "   •   " + Mathf.CeilToInt(secondsPerDay - dayTimer) + "s TO SUNSET\n"
                + coins + " COINS   •   " + totalCropsSold + " CROPS SOLD\n"
                + (discoveredPetalpals.Count >= 5
                    ? "FINAL MEMORIES " + completedTownsfolkStories.Count + "/4"
                    : discoveredPetalpalCountLabel() + "   •   " + metTownsfolk.Count + "/4 NEIGHBORS"),
                darkSmallStyle
            );
            GUI.Label(new Rect(guide.x + 12f, guide.y + 146f, guide.width - 24f, 38f), "BACKPACK SHORTCUTS", darkHeadingStyle);
            GUI.Label(
                new Rect(guide.x + 12f, guide.y + 188f, guide.width - 24f, guide.height - 196f),
                "B  Shop     I  Inventory\n"
                + "TAB  PetalDex     F  Talk\n"
                + "E  Use / pick up     WASD  Walk",
                darkSmallStyle
            );
        }

        private string discoveredPetalpalCountLabel()
        {
            return discoveredPetalpals.Count + "/5 PALS";
        }

        private static Rect GetBottomBarRect()
        {
            float height = GetBottomHudHeight();
            return new Rect(10f, Screen.height - height - 10f, Screen.width - 20f, height);
        }

        public static float GetBottomHudHeight()
        {
            return Mathf.Clamp(Screen.height * 0.42f, 320f, 380f);
        }

        public static float GetBottomHudTop()
        {
            return Screen.height - GetBottomHudHeight() - 10f;
        }

        public static Rect GetActionPromptRect()
        {
            float promptWidth = Mathf.Min(1060f, Screen.width - 36f);
            return new Rect((Screen.width - promptWidth) * 0.5f, GetBottomHudTop() - 66f, promptWidth, 58f);
        }

        public static Rect GetToastPanelRect()
        {
            float messageWidth = Mathf.Min(1040f, Screen.width - 36f);
            return new Rect((Screen.width - messageWidth) * 0.5f, GetBottomHudTop() - 144f, messageWidth, 70f);
        }

        private void DrawHotbarSlot(Rect slot, FarmTool tool, string key, string label, string hint)
        {
            GUIStyle buttonStyle = selectedTool == tool ? selectedToolButtonStyle : toolButtonStyle;
            if (GUI.Button(slot, key + "   " + label + "\n\n" + hint, buttonStyle))
            {
                selectedTool = tool;
                if (tool == FarmTool.Seeds)
                {
                    ShowMessage("Seeds selected: " + SelectedCrop.DisplayName + ". Stand beside tilled dirt and press E.");
                }
                else if (tool == FarmTool.Hoe)
                {
                    ShowMessage("Hoe selected. Stand beside an empty soil square and press E.");
                }
                else
                {
                    ShowMessage("Water selected. Stand beside a planted crop and press E.");
                }
            }
        }

        private void DrawContextPrompt()
        {
            Rect prompt = GetActionPromptRect();
            DrawColorPanel(prompt, new Color32(78, 82, 97, 255), new Color32(88, 103, 113, 245), 3f);
            GUI.Label(new Rect(prompt.x + 12f, prompt.y + 4f, prompt.width - 24f, prompt.height - 8f), NextStepInstruction(), centeredStyle);
        }

        private string NextStepInstruction()
        {
            if (focusedPlot == null)
            {
                return "NEXT: Walk beside a dark soil square. It will glow yellow when you are close enough.";
            }

            if (!focusedPlot.IsTilled)
            {
                return "STEP 1: Press 1 for the HOE, then press E to till this soil.";
            }

            if (!focusedPlot.IsPlanted)
            {
                return "STEP 2: Press 2 for SEEDS, then press E to plant " + SelectedCrop.DisplayName + ".";
            }

            if (focusedPlot.IsMature)
            {
                return "READY TO PICK! Press E to harvest " + focusedPlot.PlantedCrop.DisplayName + ".";
            }

            if (!focusedPlot.IsWatered)
            {
                return "STEP 3: Press 3 for WATER, then press E. Water makes the crop grow.";
            }

            return "GROWING: " + focusedPlot.Status + ". Wait for the quick day timer.";
        }

        private void DrawShop()
        {
            float width = Mathf.Min(Screen.height >= 900f ? 1520f : 1240f, Screen.width - 30f);
            float height = Mathf.Min(760f, Screen.height - 20f);
            Rect window = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawColorPanel(window, new Color32(90, 65, 54, 255), new Color32(238, 233, 218, 252), 7f);
            Rect header = new Rect(window.x + 20f, window.y + 16f, window.width - 40f, 58f);
            DrawColorPanel(header, new Color32(63, 85, 69, 255), new Color32(137, 151, 123, 255), 4f);
            GUI.Label(new Rect(header.x + 15f, header.y + 8f, header.width - 154f, 42f), "WILLOWROOT VILLAGE MARKET", darkHeadingStyle);
            GUI.Label(
                new Rect(window.x + 28f, window.y + 82f, window.width - 56f, 48f),
                "Buy seeds with coins and sell harvested produce. Every row shows exactly how close that crop is to its Petalpal.",
                darkTextStyle
            );

            float y = window.y + 132f;
            for (int i = 0; i < cropDefinitions.Length; i++)
            {
                CropDefinition crop = cropDefinitions[i];
                bool unlocked = IsUnlocked(crop);
                bool found = discoveredPetalpals.Contains(crop);
                int remaining = Mathf.Max(0, petalpalThreshold - GetValue(harvestCounts, crop));
                string petalpalProgress;
                if (found)
                {
                    petalpalProgress = "Petalpal: " + crop.PetalpalName + " found!";
                }
                else if (remaining > 0)
                {
                    petalpalProgress = "Petalpal: " + remaining + " harvest(s) left; the sixth planted crop wakes.";
                }
                else if (reservedPetalpals.Contains(crop))
                {
                    petalpalProgress = "Petalpal: sixth crop planted; water it until it wakes.";
                }
                else
                {
                    petalpalProgress = "Petalpal: goal met; plant the sixth seed.";
                }
                Rect row = new Rect(window.x + 24f, y, window.width - 48f, 90f);
                DrawColorPanel(
                    row,
                    i == shopCropIndex ? new Color32(63, 85, 69, 255) : new Color32(110, 91, 76, 255),
                    i == shopCropIndex ? new Color32(196, 205, 185, 255) : new Color32(224, 218, 201, 255),
                    4f
                );
                DrawSprite(new Rect(row.x + 12f, row.y + 12f, 66f, 66f), crop.GrowthSprites[crop.GrowthSprites.Length - 1]);
                GUI.Label(
                    new Rect(row.x + 90f, row.y + 7f, row.width - 374f, 78f),
                    crop.DisplayName + " Seed   •   Buy " + crop.SeedPrice + " coins   •   Sell " + crop.SellPrice
                    + " coins   •   Own " + GetValue(cropInventory, crop) + "   •   Seeds " + GetValue(seedInventory, crop)
                    + "\n" + (unlocked ? "Ready to buy." : "LOCKED: Sell " + crop.UnlockSalesRequired + " total crops.")
                    + "\n" + petalpalProgress,
                    darkTextStyle
                );

                GUI.enabled = unlocked && coins >= crop.SeedPrice;
                if (GUI.Button(new Rect(row.xMax - 258f, row.y + 19f, 120f, 52f), "BUY SEED", panelButtonStyle))
                {
                    BuySeed(crop);
                }

                GUI.enabled = GetValue(cropInventory, crop) > 0;
                if (GUI.Button(new Rect(row.xMax - 128f, row.y + 19f, 120f, 52f), "SELL CROP", panelButtonStyle))
                {
                    SellCrop(crop);
                }
                GUI.enabled = true;
                y += 98f;
            }

            if (GUI.Button(new Rect(header.xMax - 132f, header.y + 8f, 118f, 42f), "CLOSE  B", panelButtonStyle))
            {
                TogglePanel(OpenPanel.Shop);
            }
        }

        private void DrawInventory()
        {
            float width = Mathf.Min(960f, Screen.width - 30f);
            float height = Mathf.Min(720f, Screen.height - 20f);
            Rect window = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawColorPanel(window, new Color32(90, 65, 54, 255), new Color32(238, 233, 218, 252), 7f);
            GUI.Label(new Rect(window.x + 28f, window.y + 18f, 520f, 40f), "FARM INVENTORY", darkHeadingStyle);
            GUI.Label(new Rect(window.x + 28f, window.y + 60f, window.width - 56f, 34f), "Coins: " + coins + "   •   Total crops sold: " + totalCropsSold, darkTextStyle);

            float y = window.y + 106f;
            foreach (CropDefinition crop in cropDefinitions)
            {
                Rect row = new Rect(window.x + 24f, y, window.width - 48f, 88f);
                DrawColorPanel(row, new Color32(110, 91, 76, 255), new Color32(224, 218, 201, 255), 3f);
                DrawSprite(new Rect(row.x + 12f, row.y + 11f, 66f, 66f), crop.GrowthSprites[crop.GrowthSprites.Length - 1]);
                GUI.Label(
                    new Rect(row.x + 92f, row.y + 7f, row.width - 106f, 76f),
                    crop.DisplayName
                    + "\nSeeds: " + GetValue(seedInventory, crop) + "   •   Harvested produce: " + GetValue(cropInventory, crop)
                    + "\nLifetime harvest count: " + GetValue(harvestCounts, crop) + "/" + petalpalThreshold,
                    darkTextStyle
                );
                y += 96f;
            }

            if (GUI.Button(new Rect(window.xMax - 146f, window.y + 16f, 122f, 44f), "CLOSE  I", panelButtonStyle))
            {
                TogglePanel(OpenPanel.Inventory);
            }
        }

        private void DrawCollection()
        {
            float width = Mathf.Min(1240f, Screen.width - 30f);
            float height = Mathf.Min(Screen.height >= 900f ? 820f : 700f, Screen.height - 20f);
            Rect window = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawColorPanel(window, new Color32(63, 85, 69, 255), new Color32(238, 233, 218, 252), 7f);

            Rect header = new Rect(window.x + 20f, window.y + 16f, window.width - 40f, 58f);
            DrawColorPanel(header, new Color32(90, 65, 54, 255), new Color32(138, 95, 71, 255), 4f);
            GUI.Label(
                new Rect(header.x + 16f, header.y + 7f, header.width - 320f, 44f),
                window.width >= 900f ? "PETALDEX: LITTLE FRIENDS OF THE FARM" : "PETALDEX: FARM FRIENDS",
                darkHeadingStyle
            );
            GUI.Label(
                new Rect(header.xMax - 276f, header.y + 8f, 258f, 42f),
                discoveredPetalpals.Count + " OF 5 FRIENDS FOUND",
                badgeStyle
            );
            GUI.Label(
                new Rect(window.x + 28f, window.y + 82f, window.width - 56f, 62f),
                "Petalpals are original magical species found only in Willowroot Valley. Harvest the first "
                + petalpalThreshold + " crops, then the sixth planted crop awakens into its own Petalpal.",
                darkTextStyle
            );

            Color32[] borders =
            {
                new Color32(99, 112, 74, 255),
                new Color32(138, 95, 71, 255),
                new Color32(154, 106, 82, 255),
                new Color32(90, 65, 54, 255),
                new Color32(82, 106, 120, 255)
            };
            Color32[] fills =
            {
                new Color32(215, 201, 165, 255),
                new Color32(196, 205, 185, 255),
                new Color32(201, 155, 117, 255),
                new Color32(190, 169, 151, 255),
                new Color32(207, 216, 217, 255)
            };

            int columns = window.width >= 1180f ? 3 : (window.width >= 760f ? 2 : 1);
            int rows = 2;
            int cardsPerPage = columns * rows;
            int pageCount = Mathf.Max(1, Mathf.CeilToInt(cropDefinitions.Length / (float)cardsPerPage));
            collectionPage = Mathf.Clamp(collectionPage, 0, pageCount - 1);

            float cardGap = 16f;
            float rowGap = 14f;
            float startX = window.x + 28f;
            float startY = window.y + 154f;
            float footerY = window.yMax - 58f;
            float cardWidth = (window.width - 56f - cardGap * (columns - 1)) / columns;
            float cardHeight = (footerY - startY - rowGap) / rows;
            int firstIndex = collectionPage * cardsPerPage;
            int lastIndex = Mathf.Min(cropDefinitions.Length, firstIndex + cardsPerPage);
            for (int i = firstIndex; i < lastIndex; i++)
            {
                CropDefinition crop = cropDefinitions[i];
                bool discovered = discoveredPetalpals.Contains(crop);
                int pageIndex = i - firstIndex;
                int column = pageIndex % columns;
                int row = pageIndex / columns;
                Rect card = new Rect(startX + column * (cardWidth + cardGap), startY + row * (cardHeight + rowGap), cardWidth, cardHeight);
                DrawColorPanel(card, borders[i % borders.Length], discovered ? fills[i % fills.Length] : new Color32(220, 216, 204, 255), 5f);

                if (discovered)
                {
                    DrawSprite(new Rect(card.x + 16f, card.y + 54f, 88f, 88f), crop.PetalpalSprite);
                }
                else
                {
                    Rect mystery = new Rect(card.x + 20f, card.y + 58f, 80f, 80f);
                    DrawColorPanel(mystery, new Color32(102, 105, 105, 255), new Color32(148, 150, 145, 255), 4f);
                    GUI.Label(mystery, "?", centeredStyle);
                }

                GUI.Label(
                    new Rect(card.x + 116f, card.y + 12f, card.width - 132f, 38f),
                    discovered ? crop.PetalpalName : "Mystery Friend",
                    darkHeadingStyle
                );

                bool firstFriend = discovered && IsFirstPetalpal(crop);
                if (firstFriend)
                {
                    Rect firstFriendBadge = new Rect(card.x + 116f, card.y + 51f, card.width - 132f, 32f);
                    DrawColorPanel(firstFriendBadge, new Color32(90, 65, 54, 255), new Color32(255, 246, 211, 255), 3f);
                    GUI.Label(firstFriendBadge, "FIRST FRIEND", badgeStyle);
                }

                if (discovered)
                {
                    float infoY = firstFriend ? card.y + 90f : card.y + 56f;
                    GUI.Label(
                        new Rect(card.x + 116f, infoY, card.width - 132f, 58f),
                        "Favorite: " + crop.DisplayName + "  •  " + crop.PetalpalSpecies
                        + "\nFriend: " + GetBondedCharacterName(crop),
                        darkTextStyle
                    );
                    GUI.Label(
                        new Rect(card.x + 14f, card.y + 150f, card.width - 28f, card.height - 162f),
                        crop.PetalpalDescription,
                        darkTextStyle
                    );
                }
                else
                {
                    GUI.Label(
                        new Rect(card.x + 116f, card.y + 56f, card.width - 132f, card.height - 68f),
                        "Favorite: " + crop.DisplayName
                        + "\nHarvest progress: "
                        + Mathf.Min(GetValue(harvestCounts, crop), petalpalThreshold)
                        + " of " + petalpalThreshold
                        + "\nKeep farming to reveal this page.",
                        darkTextStyle
                    );
                }
            }

            if (pageCount > 1)
            {
                if (GUI.Button(new Rect(window.x + 28f, window.yMax - 52f, 154f, 44f), "Q  PREV PAGE", panelButtonStyle))
                {
                    collectionPage = (collectionPage - 1 + pageCount) % pageCount;
                }
                if (GUI.Button(new Rect(window.x + 194f, window.yMax - 52f, 154f, 44f), "NEXT PAGE  R", panelButtonStyle))
                {
                    collectionPage = (collectionPage + 1) % pageCount;
                }
                GUI.Label(
                    new Rect(window.x + 366f, window.yMax - 52f, 180f, 44f),
                    "PAGE " + (collectionPage + 1) + " OF " + pageCount,
                    badgeStyle
                );
            }

            if (GUI.Button(new Rect(window.xMax - 206f, window.yMax - 52f, 178f, 44f), "CLOSE  TAB", panelButtonStyle))
            {
                TogglePanel(OpenPanel.Collection);
            }
        }

        private static void DrawSprite(Rect destination, Sprite sprite)
        {
            if (sprite == null || sprite.texture == null)
            {
                return;
            }

            Rect textureRect = sprite.textureRect;
            Rect uv = new Rect(
                textureRect.x / sprite.texture.width,
                textureRect.y / sprite.texture.height,
                textureRect.width / sprite.texture.width,
                textureRect.height / sprite.texture.height
            );
            GUI.DrawTextureWithTexCoords(destination, sprite.texture, uv, true);
        }
    }
}
