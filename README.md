# Petalpals

Petalpals is a cozy 2D pixel-art farming and creature-collecting game created by Eneida Escobar for DIG2121. The current Unity project completes the setup, core farming, economy, Petalpal collection, story, townsfolk, and testing milestones for Parts 1 through 4.

Following Professor Darius Brown's feedback, the course build is intentionally scoped to five crops and five Petalpals. Crops grow across three quick five-second in-game days, and a Petalpal appears after five normal harvests so the full loop can be demonstrated in about ten minutes. The original fifty-harvest value is preserved as a configurable full-design setting.

Public repository: `https://github.com/eneida-maria-escobar/EEscobar_DIG2121_Final_2226`

## Cozy farming presentation

The game uses the approachable structure associated with cozy farming games: a top-down pixel farm, a repeating day-and-crop loop, numbered tools in a bottom tool belt, a village shop, an inventory, progressive seed unlocks, and a collection goal. Its creature discovery is organized in an original PetalDex field guide. Petalpals remains an original student project with its own farmer sprites, crop artwork, animal-like creature designs, names, interface, and five-harvest transformation mechanic.

## Start the game in Unity

1. Open Unity Hub.
2. Choose **Add project from disk** and select `C:\Users\eneid\Desktop\DIG2121 PROJECT`.
3. Open it with Unity `2022.3.62f3`.
4. Open `Assets/Scenes/FarmScene.unity`.
5. Press the Play button.
6. Choose Kevin or Eneida, keep the default name or type a custom name, confirm it permanently, read Grandmother Marianna's four-page letter, then click inside the Game view before using the keyboard.

Visual Studio Code is configured as the external script editor at `C:\Microsoft VS Code\Code.exe`.

## Controls

- The illustrated bottom tool belt always shows the three farm tools, the tracked Petalpal goal, progress pips, and plain-language menu shortcuts.
- The top-right PetalDex panel shows the current day, sunset timer, coins, crops sold, and friends found.
- A large **NEXT** message tells the player exactly what to do with the closest plot.
- Choose farmer: `B` or `1` for Kevin; `G` or `2` for Eneida. Type a custom name if wanted, then press `Enter` to confirm it for the rest of the game.
- Move: `WASD` or arrow keys.
- Select hoe: `1`.
- Select seed bag: `2`.
- Select watering can: `3`.
- Use the selected tool or harvest a mature crop: `E`.
- Change the selected seed: `Q` / `R`.
- Village shop: `B`.
- Inventory: `I`.
- PetalDex field guide: `Tab`.
- Talk to a nearby neighbor: `F`.
- Close a panel: its shortcut again or `Escape`.
- In the shop: arrow keys choose a crop, `Enter` buys a seed, and `X` sells a crop.

## Complete gameplay loop

1. Choose a farmer and read the inheritance letter.
2. Meet Maeve, Jun, Lila, and Bram beside the village shop with `F`.
3. Walk beside one of the 15 soil squares.
4. Select the hoe with `1` and press `E`.
5. Select seeds with `2` and press `E`.
6. Select the watering can with `3` and press `E`.
7. Wait three quick in-game days, then press `E` to harvest.
8. Open the village shop with `B`, sell produce, and unlock the other seed types.
9. After five normal harvests of one crop, the next one of that crop to mature becomes its Petalpal.
10. Pick up the wiggling Petalpal. It is recorded in the PetalDex and begins running around the farm.
11. Revisit the neighbors after harvest and Petalpal milestones to hear new memories about Marianna.

## Five crops and Petalpals

| Crop | Petalpal | Seed unlock |
|---|---|---:|
| Corn | Cornocopia | Available immediately |
| Strawberry | Berrybell | 1 crop sold |
| Carrot | Carrohare | 2 crops sold |
| Pumpkin | Pumpkit | 3 crops sold |
| Turnip | Turnipuff | 4 crops sold |

## Verification

In Unity, choose **Petalpals > Verify Part 1 Milestone**, **Petalpals > Verify Parts 2 and 3**, and **Petalpals > Verify Part 4 Story and Testing**. The generated reports are saved in `Docs`.

To regenerate the complete scene, choose **Petalpals > Build Parts 2 and 3 Complete Loop**. To create a playable Windows build, choose **Petalpals > Build Windows Playable**.

## Key deliverables

- Playable Unity scene: `Assets/Scenes/FarmScene.unity`
- Crop data entries: `Assets/Data/Crops`
- Farming/economy controller: `Assets/Scripts/Farming/PetalpalsGameController.cs`
- Tillable plots: `Assets/Scripts/Farming/FarmPlot.cs`
- Roaming Petalpal companions: `Assets/Scripts/Farming/PetalpalCompanion.cs`
- Boy/girl choice: `Assets/Scripts/Player/FarmerChoiceController.cs`
- Movement and walk animation: `Assets/Scripts/Player`
- Inheritance story and four responsive neighbors: `Assets/Scripts/Story/TownsfolkStoryController.cs`
- Pixilart player/Petalpal sheets: `Assets/Art/Characters`
- Willowroot Earth palette and character direction: `Docs/WillowrootEarthPalette.md`
- Four-stage crop sheet: `Assets/Art/Crops/PetalpalsStarterCrops.png`
- Part 1 checklist: `CHECKLIST.md`
- Parts 2 and 3 checklist: `PART2_PART3_CHECKLIST.md`
- Part 4 checklist: `PART4_CHECKLIST.md`
- Testing and balance record: `Docs/TestingAndBalance.md`
- Future crop data template: `Docs/FutureCropDataTemplate.csv`
- Written component: `Docs/WrittenComponent.md`
- Redesigned interface preview: `Docs/StardewStyleBottomUI.png`
- Ready-to-submit updated-design PDF: `output/pdf/EEscobar_DIG2121_Final_03.pdf`
