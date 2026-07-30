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

        public CropDefinition[] CropDefinitions => cropDefinitions;
        public FarmPlot[] Plots => plots;
        public int PetalpalThreshold => petalpalThreshold;
        public int OriginalDesignThreshold => originalDesignThreshold;
        public int CurrentDay => currentDay;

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
                ShowMessage(crop.PetalpalName + " joined the collection book! Press Tab to see all Petalpals.");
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

            BuildStyles();
            DrawStatusPanel();
            DrawToolPanel();
            DrawContextPrompt();

            if (messageTimer > 0f)
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 360f, Screen.height - 192f, 720f, 42f), message, centeredStyle);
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
        }

        private void DrawStatusPanel()
        {
            Rect status = new Rect(Screen.width - 244f, 12f, 232f, 104f);
            GUI.Box(status, string.Empty);
            GUI.Label(new Rect(status.x + 14f, status.y + 9f, 200f, 25f), "FARM DAY " + currentDay, headingStyle);
            GUI.Label(
                new Rect(status.x + 14f, status.y + 38f, 205f, 58f),
                "Next day in " + Mathf.CeilToInt(secondsPerDay - dayTimer) + " seconds\n"
                + "Coins: " + coins + "     Crops sold: " + totalCropsSold,
                bodyStyle
            );
        }

        private void DrawToolPanel()
        {
            Rect bar = new Rect(8f, Screen.height - 142f, Screen.width - 16f, 134f);
            GUI.Box(bar, string.Empty);

            CropDefinition crop = SelectedCrop;
            int progress = Mathf.Min(GetValue(harvestCounts, crop), petalpalThreshold);
            GUI.Label(new Rect(bar.x + 14f, bar.y + 10f, 220f, 24f), "PETALPAL GOAL", headingStyle);
            GUI.Label(
                new Rect(bar.x + 14f, bar.y + 38f, 220f, 84f),
                crop.DisplayName + " → " + crop.PetalpalName + "\n"
                + (discoveredPetalpals.Contains(crop) ? "COLLECTED!" : progress + " of " + petalpalThreshold + " harvested")
                + "\nQ / R changes crop",
                smallStyle
            );

            float hotbarWidth = Mathf.Clamp(Screen.width - 490f, 330f, 500f);
            float hotbarX = (Screen.width - hotbarWidth) * 0.5f;
            float slotGap = 8f;
            float slotWidth = (hotbarWidth - slotGap * 2f) / 3f;
            GUI.Label(new Rect(hotbarX, bar.y + 6f, hotbarWidth, 22f), "CHOOSE A FARM TOOL", centeredStyle);
            DrawHotbarSlot(new Rect(hotbarX, bar.y + 34f, slotWidth, 88f), FarmTool.Hoe, "1", "HOE", "Till empty dirt");
            DrawHotbarSlot(
                new Rect(hotbarX + slotWidth + slotGap, bar.y + 34f, slotWidth, 88f),
                FarmTool.Seeds,
                "2",
                "SEEDS",
                crop.DisplayName + " x" + GetValue(seedInventory, crop)
            );
            DrawHotbarSlot(
                new Rect(hotbarX + (slotWidth + slotGap) * 2f, bar.y + 34f, slotWidth, 88f),
                FarmTool.WateringCan,
                "3",
                "WATER",
                "Help crops grow"
            );

            float menuX = bar.xMax - 222f;
            GUI.Label(new Rect(menuX, bar.y + 10f, 205f, 22f), "OPEN A MENU", headingStyle);
            GUI.Label(
                new Rect(menuX, bar.y + 38f, 205f, 82f),
                "B  SHOP - buy and sell\n"
                + "I   BAG - see your items\n"
                + "TAB  PALS - collection\n"
                + "E  USE the chosen tool",
                smallStyle
            );
        }

        private void DrawHotbarSlot(Rect slot, FarmTool tool, string key, string label, string hint)
        {
            Color oldBackground = GUI.backgroundColor;
            GUI.backgroundColor = selectedTool == tool
                ? new Color32(255, 207, 79, 255)
                : new Color32(112, 92, 69, 255);

            if (GUI.Button(slot, key + "  " + label + "\n" + hint))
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

            GUI.backgroundColor = oldBackground;
        }

        private void DrawContextPrompt()
        {
            GUI.Box(
                new Rect(Screen.width * 0.5f - 360f, Screen.height - 240f, 720f, 40f),
                NextStepInstruction(),
                centeredStyle
            );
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
            Rect window = new Rect(Screen.width * 0.5f - 420f, Screen.height * 0.5f - 230f, 840f, 460f);
            GUI.Box(window, string.Empty);
            GUI.Label(new Rect(window.x + 24f, window.y + 18f, 520f, 34f), "PETALPAL COLLECTION BOOK", titleStyle);
            GUI.Label(
                new Rect(window.x + 24f, window.y + 54f, 760f, 44f),
                "Harvest " + petalpalThreshold + " of a crop; the next one to finish growing becomes its hidden Petalpal.",
                bodyStyle
            );

            float cardWidth = 148f;
            float startX = window.x + 31f;
            for (int i = 0; i < cropDefinitions.Length; i++)
            {
                CropDefinition crop = cropDefinitions[i];
                bool discovered = discoveredPetalpals.Contains(crop);
                Rect card = new Rect(startX + i * (cardWidth + 12f), window.y + 112f, cardWidth, 280f);
                GUI.Box(card, string.Empty);
                if (discovered)
                {
                    DrawSprite(new Rect(card.x + 26f, card.y + 20f, 96f, 96f), crop.PetalpalSprite);
                }
                else
                {
                    GUI.Label(new Rect(card.x + 47f, card.y + 46f, 54f, 54f), "?", titleStyle);
                }

                GUI.Label(
                    new Rect(card.x + 10f, card.y + 130f, card.width - 20f, 128f),
                    (discovered ? crop.PetalpalName : "Undiscovered")
                    + "\n\nCrop: " + crop.DisplayName
                    + "\nProgress: " + Mathf.Min(GetValue(harvestCounts, crop), petalpalThreshold) + "/" + petalpalThreshold
                    + "\n" + (discovered ? "COLLECTED" : "Keep farming!"),
                    centeredStyle
                );
            }

            if (GUI.Button(new Rect(window.xMax - 112f, window.y + 18f, 88f, 30f), "Close Tab"))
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
