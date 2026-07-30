# Petalpals

Petalpals is a cozy 2D pixel-art farming and creature-collecting game created by Eneida Escobar for DIG2121. The current Unity project completes the setup, core farming, economy, and Petalpal collection milestones for Parts 1 through 3.

Following Professor Darius Brown's feedback, the course build is intentionally scoped to five crops and five Petalpals. Crops grow across three quick five-second in-game days, and a Petalpal appears after five normal harvests so the full loop can be demonstrated in about ten minutes. The original fifty-harvest value is preserved as a configurable full-design setting.

Public repository: `https://github.com/eneida-maria-escobar/EEscobar_DIG2121_Final_2226`

## Cozy farming presentation

The game uses the approachable structure associated with *Stardew Valley*: a top-down pixel farm, a repeating day-and-crop loop, numbered tools in a bottom hotbar, a village shop, an inventory, progressive seed unlocks, and a collection goal. Petalpals remains an original student project with its own farmer sprites, crop artwork, creature designs, names, and five-harvest transformation mechanic.

## Start the game in Unity

1. Open Unity Hub.
2. Choose **Add project from disk** and select `C:\Users\eneid\Desktop\DIG2121 PROJECT`.
3. Open it with Unity `2022.3.62f3`.
4. Open `Assets/Scenes/FarmScene.unity`.
5. Press the Play button.
6. Choose the boy or girl farmer, then click inside the Game view before using the keyboard.

Visual Studio Code is configured as the external script editor at `C:\Microsoft VS Code\Code.exe`.

## Controls

- The bottom hotbar always shows the three farm tools, the Petalpal goal, and the menu shortcuts.
- A large **NEXT** message tells the player exactly what to do with the closest plot.
- Choose farmer: `B` or `1` for boy; `G` or `2` for girl.
- Move: `WASD` or arrow keys.
- Select hoe: `1`.
- Select seed bag: `2`.
- Select watering can: `3`.
- Use the selected tool or harvest a mature crop: `E`.
- Change the selected seed: `Q` / `R`.
- Village shop: `B`.
- Inventory: `I`.
- Petalpal collection book: `Tab`.
- Close a panel: its shortcut again or `Escape`.
- In the shop: arrow keys choose a crop, `Enter` buys a seed, and `X` sells a crop.

## Complete gameplay loop

1. Choose a farmer.
2. Walk beside one of the 15 soil squares.
3. Select the hoe with `1` and press `E`.
4. Select seeds with `2` and press `E`.
5. Select the watering can with `3` and press `E`.
6. Wait three quick in-game days, then press `E` to harvest.
7. Open the village shop with `B`, sell produce, and unlock the other seed types.
8. After five normal harvests of one crop, the next one of that crop to mature becomes its Petalpal.
9. Harvest the Petalpal and open the collection book with `Tab`.

## Five crops and Petalpals

| Crop | Petalpal | Seed unlock |
|---|---|---:|
| Corn | Cornocopia | Available immediately |
| Strawberry | Berrybell | 1 crop sold |
| Carrot | Carrohare | 2 crops sold |
| Pumpkin | Pumpkit | 3 crops sold |
| Turnip | Turnipuff | 4 crops sold |

## Verification

In Unity, choose **Petalpals > Verify Part 1 Milestone** and **Petalpals > Verify Parts 2 and 3**. The generated reports are saved at `Docs/Part1Verification.txt` and `Docs/Parts2And3Verification.txt`.

To regenerate the complete scene, choose **Petalpals > Build Parts 2 and 3 Complete Loop**. To create a playable Windows build, choose **Petalpals > Build Windows Playable**.

## Key deliverables

- Playable Unity scene: `Assets/Scenes/FarmScene.unity`
- Crop data entries: `Assets/Data/Crops`
- Farming/economy controller: `Assets/Scripts/Farming/PetalpalsGameController.cs`
- Tillable plots: `Assets/Scripts/Farming/FarmPlot.cs`
- Boy/girl choice: `Assets/Scripts/Player/FarmerChoiceController.cs`
- Movement and walk animation: `Assets/Scripts/Player`
- Pixilart player/Petalpal sheets: `Assets/Art/Characters`
- Four-stage crop sheet: `Assets/Art/Crops/PetalpalsStarterCrops.png`
- Part 1 checklist: `CHECKLIST.md`
- Parts 2 and 3 checklist: `PART2_PART3_CHECKLIST.md`
- Written component: `Docs/WrittenComponent.md`
- Redesigned interface preview: `Docs/StardewStyleBottomUI.png`
- Ready-to-submit updated-design PDF: `output/pdf/EEscobar_DIG2121_Final_03.pdf`
