using System.Collections.Generic;
using UnityEngine;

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
        private readonly HashSet<CropDefinition> discoveredPetalpals = new HashSet<CropDefinition>();
        private readonly HashSet<CropDefinition> reservedPetalpals = new HashSet<CropDefinition>();
        private readonly List<PetalpalCompanion> roamingPetalpals = new List<PetalpalCompanion>();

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

        private GUIStyle titleStyle;
        private GUIStyle headingStyle;
        private GUIStyle bodyStyle;
        private GUIStyle smallStyle;
        private GUIStyle centeredStyle;
        private GUIStyle cardStyle;
        private GUIStyle toolButtonStyle;
        private GUIStyle selectedToolButtonStyle;
        private GUIStyle darkTextStyle;
        private GUIStyle darkHeadingStyle;
        private GUIStyle badgeStyle;

        public CropDefinition[] CropDefinitions => cropDefinitions;
        public FarmPlot[] Plots => plots;
        public int PetalpalThreshold => petalpalThreshold;
        public int OriginalDesignThreshold => originalDesignThreshold;
        public int CurrentDay => currentDay;
        public int TotalCropsSold => totalCropsSold;
        public int DiscoveredPetalpalCount => discoveredPetalpals.Count;
        public bool InputPaused { get; set; }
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

        private void Start()
        {
            coins = startingCoins;

            foreach (CropDefinition crop in cropDefinitions)
            {
                seedInventory[crop] = 0;
                cropInventory[crop] = 0;
                harvestCounts[crop] = 0;
            }

            if (cropDefinitions.Length > 0)
            {
                seedInventory[cropDefinitions[0]] = 8;
            }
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

            if (!focusedPlot.Plant(crop))
            {
                ShowMessage("Till an empty plot before planting.");
                return;
            }

            seedInventory[crop]--;
            ShowMessage(crop.DisplayName + " planted. Select the watering can with 3.");
        }

        private void Harvest(FarmPlot plot)
        {
            bool isPetalpal;
            CropDefinition crop = plot.Harvest(out isPetalpal);
            if (crop == null)
            {
                return;
            }

            reservedPetalpals.Remove(crop);
            if (isPetalpal)
            {
                discoveredPetalpals.Add(crop);
                SpawnPetalpalCompanion(crop, plot.transform.position);
                ShowMessage(crop.PetalpalName + " joined your farm! It now runs around outside and has a page in the PetalDex.");
                return;
            }

            cropInventory[crop] = GetValue(cropInventory, crop) + 1;
            harvestCounts[crop] = GetValue(harvestCounts, crop) + 1;
            int remaining = Mathf.Max(0, petalpalThreshold - harvestCounts[crop]);
            ShowMessage(
                remaining == 0
                    ? "Threshold reached! The next " + crop.DisplayName + " to finish growing becomes " + crop.PetalpalName + "."
                    : crop.DisplayName + " harvested. " + remaining + " more until its Petalpal can appear."
            );
        }

        private void SpawnPetalpalCompanion(CropDefinition crop, Vector3 plotPosition)
        {
            GameObject companionObject = new GameObject(crop.PetalpalName + " Farm Friend", typeof(SpriteRenderer), typeof(PetalpalCompanion));
            SpriteRenderer renderer = companionObject.GetComponent<SpriteRenderer>();
            renderer.sprite = crop.PetalpalSprite;
            renderer.sortingOrder = 18;

            PetalpalCompanion companion = companionObject.GetComponent<PetalpalCompanion>();
            Vector2 spawn = (Vector2)plotPosition + Random.insideUnitCircle * 0.35f;
            companion.Configure(crop.PetalpalSprite, crop.PetalpalRunSprite, spawn);
            roamingPetalpals.Add(companion);
        }

        public bool TryReservePetalpal(CropDefinition crop)
        {
            if (crop == null
                || discoveredPetalpals.Contains(crop)
                || reservedPetalpals.Contains(crop)
                || GetValue(harvestCounts, crop) < petalpalThreshold)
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

        private void OnGUI()
        {
            if (farmerChoice != null && !farmerChoice.HasChosenFarmer)
            {
                return;
            }

            if (InputPaused)
            {
                return;
            }

            BuildStyles();
            DrawStatusPanel();
            DrawToolPanel();
            DrawContextPrompt();

            if (messageTimer > 0f)
            {
                Rect messagePanel = new Rect(Screen.width * 0.5f - 360f, Screen.height - 232f, 720f, 42f);
                DrawColorPanel(messagePanel, new Color32(97, 64, 55, 255), new Color32(255, 246, 211, 245), 3f);
                GUI.Label(messagePanel, message, centeredStyle);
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
            if (titleStyle != null)
            {
                return;
            }

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color32(255, 244, 196, 255) }
            };
            headingStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = true,
                normal = { textColor = new Color32(231, 236, 218, 255) }
            };
            centeredStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            cardStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 13,
                alignment = TextAnchor.UpperLeft,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            darkTextStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
                normal = { textColor = new Color32(63, 49, 55, 255) }
            };
            darkHeadingStyle = new GUIStyle(darkTextStyle)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
            badgeStyle = new GUIStyle(darkTextStyle)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            toolButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                padding = new RectOffset(8, 8, 8, 8),
                normal =
                {
                    textColor = new Color32(72, 52, 48, 255),
                    background = MakeTexture(new Color32(255, 239, 198, 255))
                },
                hover =
                {
                    textColor = new Color32(72, 52, 48, 255),
                    background = MakeTexture(new Color32(255, 248, 220, 255))
                }
            };
            selectedToolButtonStyle = new GUIStyle(toolButtonStyle)
            {
                normal =
                {
                    textColor = new Color32(61, 40, 42, 255),
                    background = MakeTexture(new Color32(255, 203, 91, 255))
                },
                hover =
                {
                    textColor = new Color32(61, 40, 42, 255),
                    background = MakeTexture(new Color32(255, 218, 126, 255))
                }
            };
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
            DrawColorPanel(status, new Color32(76, 109, 84, 255), new Color32(225, 246, 208, 248), 5f);

            Rect titleRibbon = new Rect(status.x + 13f, status.y + 12f, status.width - 26f, 30f);
            DrawColorPanel(titleRibbon, new Color32(171, 89, 92, 255), new Color32(245, 160, 157, 255), 3f);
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
            DrawColorPanel(coinBadge, new Color32(157, 106, 43, 255), new Color32(255, 216, 105, 255), 3f);
            GUI.Label(coinBadge, coins + " COINS", badgeStyle);

            Rect soldBadge = new Rect(status.xMax - 94f, status.y + 90f, 76f, 31f);
            DrawColorPanel(soldBadge, new Color32(95, 93, 130, 255), new Color32(197, 191, 238, 255), 3f);
            GUI.Label(soldBadge, totalCropsSold + " SOLD", badgeStyle);
        }

        private void DrawToolPanel()
        {
            Rect bar = new Rect(10f, Screen.height - 184f, Screen.width - 20f, 174f);
            DrawColorPanel(bar, new Color32(92, 58, 50, 255), new Color32(247, 220, 174, 250), 6f);

            CropDefinition crop = SelectedCrop;
            int progress = Mathf.Min(GetValue(harvestCounts, crop), petalpalThreshold);
            Rect tracker = new Rect(bar.x + 13f, bar.y + 13f, 250f, bar.height - 26f);
            DrawColorPanel(tracker, new Color32(90, 122, 91, 255), new Color32(226, 244, 196, 255), 4f);
            GUI.Label(new Rect(tracker.x + 12f, tracker.y + 8f, 150f, 24f), "PETALDEX TRACKER", darkHeadingStyle);
            if (discoveredPetalpals.Contains(crop))
            {
                DrawSprite(new Rect(tracker.x + 168f, tracker.y + 9f, 66f, 66f), crop.PetalpalSprite);
            }
            else
            {
                Rect silhouette = new Rect(tracker.x + 176f, tracker.y + 18f, 48f, 48f);
                DrawColorPanel(silhouette, new Color32(87, 111, 83, 255), new Color32(139, 164, 125, 255), 3f);
                GUI.Label(silhouette, "?", centeredStyle);
            }

            GUI.Label(
                new Rect(tracker.x + 12f, tracker.y + 38f, 154f, 44f),
                crop.PetalpalName + "\n" + crop.PetalpalSpecies,
                darkTextStyle
            );
            GUI.Label(
                new Rect(tracker.x + 12f, tracker.y + 88f, tracker.width - 24f, 48f),
                discoveredPetalpals.Contains(crop)
                    ? "FRIEND FOUND! Look for it running around the farm."
                    : ProgressPips(progress, petalpalThreshold) + "  " + progress + "/" + petalpalThreshold + "\nQ / R changes the tracked crop",
                darkTextStyle
            );

            float hotbarWidth = Mathf.Clamp(Screen.width - 600f, 360f, 540f);
            float hotbarX = (Screen.width - hotbarWidth) * 0.5f;
            float slotGap = 8f;
            float slotWidth = (hotbarWidth - slotGap * 2f) / 3f;
            GUI.Label(new Rect(hotbarX, bar.y + 10f, hotbarWidth, 26f), "MY FARM TOOL BELT", darkHeadingStyle);
            DrawHotbarSlot(new Rect(hotbarX, bar.y + 42f, slotWidth, 112f), FarmTool.Hoe, "1", "HOE", "Make soft soil\nThen press E");
            DrawHotbarSlot(
                new Rect(hotbarX + slotWidth + slotGap, bar.y + 42f, slotWidth, 112f),
                FarmTool.Seeds,
                "2",
                "SEED BAG",
                crop.DisplayName + " x" + GetValue(seedInventory, crop) + "\nThen press E"
            );
            DrawHotbarSlot(
                new Rect(hotbarX + (slotWidth + slotGap) * 2f, bar.y + 42f, slotWidth, 112f),
                FarmTool.WateringCan,
                "3",
                "WATER CAN",
                "Help crops grow\nThen press E"
            );

            float menuX = bar.xMax - 270f;
            Rect guide = new Rect(menuX, bar.y + 13f, 257f, bar.height - 26f);
            DrawColorPanel(guide, new Color32(122, 90, 122, 255), new Color32(236, 211, 237, 255), 4f);
            GUI.Label(new Rect(guide.x + 12f, guide.y + 8f, 220f, 24f), "BACKPACK SHORTCUTS", darkHeadingStyle);
            GUI.Label(
                new Rect(guide.x + 12f, guide.y + 40f, guide.width - 24f, 98f),
                "B   Village shop\n"
                + "I    Seed & crop bag\n"
                + "TAB   Open the PetalDex\n"
                + "F   Talk to a neighbor\n"
                + "E   Use / pick up\n"
                + "WASD or arrows   Walk",
                darkTextStyle
            );
        }

        private static string ProgressPips(int progress, int target)
        {
            string result = string.Empty;
            for (int i = 0; i < target; i++)
            {
                result += i < progress ? "[O]" : "[ ]";
            }
            return result;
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
            Rect prompt = new Rect(Screen.width * 0.5f - 390f, Screen.height - 278f, 780f, 39f);
            DrawColorPanel(prompt, new Color32(78, 82, 97, 255), new Color32(88, 103, 113, 245), 3f);
            GUI.Label(prompt, NextStepInstruction(), centeredStyle);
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
            Rect window = new Rect(Screen.width * 0.5f - 390f, Screen.height * 0.5f - 250f, 780f, 500f);
            GUI.Box(window, string.Empty);
            GUI.Label(new Rect(window.x + 24f, window.y + 18f, 600f, 32f), "VILLAGE SEED & PRODUCE SHOP", titleStyle);
            GUI.Label(
                new Rect(window.x + 24f, window.y + 52f, 720f, 42f),
                "Buy seeds with coins. Sell harvested crops to unlock the full starter set. Click a button or use ↑/↓, Enter to buy, X to sell.",
                bodyStyle
            );

            float y = window.y + 108f;
            for (int i = 0; i < cropDefinitions.Length; i++)
            {
                CropDefinition crop = cropDefinitions[i];
                bool unlocked = IsUnlocked(crop);
                Rect row = new Rect(window.x + 24f, y, window.width - 48f, 62f);
                GUI.Box(row, string.Empty, i == shopCropIndex ? cardStyle : GUI.skin.box);
                DrawSprite(new Rect(row.x + 8f, row.y + 7f, 46f, 46f), crop.GrowthSprites[crop.GrowthSprites.Length - 1]);
                GUI.Label(
                    new Rect(row.x + 64f, row.y + 7f, 300f, 48f),
                    crop.DisplayName + (unlocked ? string.Empty : "  [LOCKED: " + crop.UnlockSalesRequired + " sold]")
                    + "\nSeed " + crop.SeedPrice + "c  |  Sell " + crop.SellPrice + "c  |  Own " + GetValue(cropInventory, crop),
                    bodyStyle
                );

                GUI.enabled = unlocked && coins >= crop.SeedPrice;
                if (GUI.Button(new Rect(row.xMax - 190f, row.y + 15f, 82f, 32f), "Buy seed"))
                {
                    BuySeed(crop);
                }

                GUI.enabled = GetValue(cropInventory, crop) > 0;
                if (GUI.Button(new Rect(row.xMax - 98f, row.y + 15f, 82f, 32f), "Sell crop"))
                {
                    SellCrop(crop);
                }
                GUI.enabled = true;
                y += 68f;
            }

            if (GUI.Button(new Rect(window.xMax - 100f, window.y + 18f, 76f, 30f), "Close B"))
            {
                TogglePanel(OpenPanel.Shop);
            }
        }

        private void DrawInventory()
        {
            Rect window = new Rect(Screen.width * 0.5f - 350f, Screen.height * 0.5f - 235f, 700f, 470f);
            GUI.Box(window, string.Empty);
            GUI.Label(new Rect(window.x + 24f, window.y + 18f, 400f, 34f), "FARM INVENTORY", titleStyle);
            GUI.Label(new Rect(window.x + 24f, window.y + 55f, 620f, 25f), "Coins: " + coins + "   |   Total crops sold: " + totalCropsSold, bodyStyle);

            float y = window.y + 92f;
            foreach (CropDefinition crop in cropDefinitions)
            {
                DrawSprite(new Rect(window.x + 28f, y, 48f, 48f), crop.GrowthSprites[crop.GrowthSprites.Length - 1]);
                GUI.Label(
                    new Rect(window.x + 88f, y, 560f, 54f),
                    crop.DisplayName + "\nSeeds: " + GetValue(seedInventory, crop)
                    + "   Harvested produce: " + GetValue(cropInventory, crop)
                    + "   Lifetime harvest count: " + GetValue(harvestCounts, crop) + "/" + petalpalThreshold,
                    bodyStyle
                );
                y += 66f;
            }

            if (GUI.Button(new Rect(window.xMax - 104f, window.y + 18f, 80f, 30f), "Close I"))
            {
                TogglePanel(OpenPanel.Inventory);
            }
        }

        private void DrawCollection()
        {
            Rect window = new Rect(Screen.width * 0.5f - 450f, Screen.height * 0.5f - 265f, 900f, 530f);
            DrawColorPanel(window, new Color32(73, 88, 82, 255), new Color32(255, 244, 208, 252), 7f);

            Rect header = new Rect(window.x + 20f, window.y + 16f, window.width - 40f, 47f);
            DrawColorPanel(header, new Color32(144, 68, 79, 255), new Color32(239, 137, 143, 255), 4f);
            GUI.Label(new Rect(header.x + 16f, header.y + 7f, 520f, 32f), "PETALDEX: LITTLE FRIENDS OF THE FARM", darkHeadingStyle);
            GUI.Label(
                new Rect(header.xMax - 210f, header.y + 7f, 190f, 32f),
                discoveredPetalpals.Count + " OF 5 FRIENDS FOUND",
                badgeStyle
            );
            GUI.Label(
                new Rect(window.x + 28f, window.y + 73f, window.width - 56f, 42f),
                "Each friendly creature is hiding inside a favorite crop. Harvest "
                + petalpalThreshold + ", grow one more, then pick up the wiggling surprise!",
                darkTextStyle
            );

            Color32[] borders =
            {
                new Color32(152, 111, 42, 255),
                new Color32(170, 74, 93, 255),
                new Color32(174, 93, 48, 255),
                new Color32(107, 75, 113, 255),
                new Color32(101, 91, 148, 255)
            };
            Color32[] fills =
            {
                new Color32(255, 226, 127, 255),
                new Color32(255, 203, 213, 255),
                new Color32(255, 211, 150, 255),
                new Color32(225, 196, 229, 255),
                new Color32(216, 212, 244, 255)
            };

            float cardWidth = 158f;
            float startX = window.x + 31f;
            for (int i = 0; i < cropDefinitions.Length; i++)
            {
                CropDefinition crop = cropDefinitions[i];
                bool discovered = discoveredPetalpals.Contains(crop);
                Rect card = new Rect(startX + i * (cardWidth + 14f), window.y + 124f, cardWidth, 342f);
                DrawColorPanel(card, borders[i], discovered ? fills[i] : new Color32(220, 216, 204, 255), 5f);

                if (discovered)
                {
                    DrawSprite(new Rect(card.x + 29f, card.y + 18f, 100f, 100f), crop.PetalpalSprite);
                }
                else
                {
                    Rect mystery = new Rect(card.x + 39f, card.y + 28f, 80f, 80f);
                    DrawColorPanel(mystery, new Color32(102, 105, 105, 255), new Color32(148, 150, 145, 255), 4f);
                    GUI.Label(mystery, "?", centeredStyle);
                }

                GUI.Label(
                    new Rect(card.x + 9f, card.y + 125f, card.width - 18f, 28f),
                    discovered ? crop.PetalpalName : "Mystery Friend",
                    badgeStyle
                );
                GUI.Label(
                    new Rect(card.x + 11f, card.y + 158f, card.width - 22f, 168f),
                    "Favorite crop: " + crop.DisplayName
                    + "\n\n" + (discovered ? crop.PetalpalSpecies + "\n\n" + crop.PetalpalDescription : "Clue: " + ProgressPips(
                        Mathf.Min(GetValue(harvestCounts, crop), petalpalThreshold),
                        petalpalThreshold
                    ) + "\n\nKeep farming to reveal this page."),
                    darkTextStyle
                );
            }

            GUI.Label(
                new Rect(window.x + 28f, window.yMax - 49f, 560f, 28f),
                "TIP: Friends you discover leave this guide and play around the farm.",
                darkTextStyle
            );
            if (GUI.Button(new Rect(window.xMax - 134f, window.yMax - 51f, 104f, 32f), "Close TAB", toolButtonStyle))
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
