# Petalpals

Petalpals is a cozy 2D pixel-art farming and creature-collecting game created by Eneida Escobar for DIG2121. The current Unity project covers Parts 1 through 4: project setup, the complete farming loop, economy and seed unlocks, Petalpal collection, story, townsfolk, testing, and a short-session ending.

## Final course scope

Professor Darius Brown recommended reducing the original long-form concept so its complete loop could be demonstrated during grading. The course build therefore contains five crops, five Petalpals, five-second in-game days, and a five-harvest goal. It retains the larger concept's data-driven structure without requiring one hundred crops or fifty harvests during the graded session.

## Play Petalpals

- **Play in a browser:** [Launch Petalpals](https://eneida-maria-escobar.github.io/EEscobar_DIG2121_Final_2226/). Nothing needs to be downloaded or installed.
- **Play on Windows:** [Download Petalpals Final Playable](https://github.com/eneida-maria-escobar/EEscobar_DIG2121_Final_2226/releases/tag/v1.0.0-final), extract `Petalpals-Windows.zip`, and double-click `Petalpals.exe`.

The browser page opens directly to the farmer chooser. Click inside the game once, then use the controls listed below. The professor can play from the browser link without opening the Unity source files.

## Start the game in Unity

1. Open Unity Hub.
2. Choose **Add project from disk** and select `C:\Users\eneid\Desktop\DIG2121 PROJECT`.
3. Open it with Unity `2022.3.62f3`.
4. Open `Assets/Scenes/FarmScene.unity`.
5. Press the Play button.
6. Choose Kevin or Eneida, keep the default name or enter one custom name, confirm it permanently, and read Grandmother Marianna's complete one-page inheritance letter. The letter says that Rowan, Maeve, Jun, and the garden courier are eagerly waiting to talk.
7. Select **Begin the farm**, click inside the Game view, and use the controls shown in the bottom information bar.

Visual Studio Code is configured as the external script editor at `C:\Microsoft VS Code\Code.exe`.

## Controls and interface

All recurring information is grouped along the bottom of the Game view. The bottom bar contains the numbered tools, selected seed, visible `Q`/`R` seed controls, tracked Petalpal progress, day, sunset timer, coins, crops sold, final memories completed, Petalpals found, and menu shortcuts. A nearby context prompt explains the next available action. At 1280 x 720, recurring gameplay text is at least 20 px and story body text is 24 px; responsive code increases those sizes in a 1080p layout. Letters, dialogue, menus, and the farmer chooser resize with the Game view, while every normal, hover, active, focused, and selected state keeps dark text for contrast. World-space character and building labels hide while a full panel is open, and the PetalDex close control is widened so **CLOSE TAB** stays on one line.

- Choose farmer: `B` or `1` for Kevin; `G` or `2` for Eneida.
- Move: `WASD` or arrow keys.
- Select hoe: `1`.
- Select seed bag: `2`.
- Select watering can: `3`.
- Use the selected tool or harvest: `E`.
- Change selected or tracked crop: `Q` / `R`.
- Willowroot Market: `B`.
- Inventory: `I`.
- PetalDex: `Tab`.
- Talk to a nearby neighbor: `F`.
- Close a panel: its shortcut again or `Escape`.

Willowroot Market presents each crop on one readable row with buy price, sell price, owned amounts, and harvests remaining before its Petalpal. It does not require hidden arrow-key instructions. The world sign identifies the building as **Willowroot Market** and does not use a `SEED` label.

## Complete gameplay loop

1. Choose a farmer, confirm the permanent name, and accept Marianna's farm in the one-page letter.
2. Meet Rowan, Maeve, Jun, and the gender-responsive neighbor Theo or Nora by walking close and pressing `F`. Each neighbor first introduces their role and connection to Marianna.
3. Walk beside one of the 18 symmetrical soil plots.
4. Select the hoe with `1` and press `E`.
5. Select seeds with `2`, choose a crop with `Q` or `R`, and press `E`.
6. Select the watering can with `3` and press `E`.
7. Wait through three quick in-game days, then press `E` to harvest.
8. Open Willowroot Market with `B`, sell produce, buy seeds, and unlock the remaining seed types.
9. For each crop, harvest five ordinary plants. The sixth plant of that crop is reserved as its Petalpal when planted, so planting order—not maturity timing—determines the transformation.
10. Harvest the gently wiggling Petalpal. The first Petalpal discovered permanently chooses the player as its lifelong first friend, makes the inherited farm feel like home, and receives a **FIRST FRIEND** badge in the PetalDex. It becomes a solid roaming companion that the farmer cannot walk through.
11. The four remaining Petalpals form one-to-one bonds with Rowan, Maeve, Jun, and Theo or Nora. Nearby companions occasionally share a short name-and-sound message inside a high-contrast cream speech bubble, then wait through a cooldown before speaking again.
12. Revisit each neighbor for a simple, warm Marianna memory. After all five Petalpals are found, close every neighbor's final story about family, friendship, love, or finding work that matters.
13. Only after five Petalpals and all four closed final stories does Marianna's final letter offer **Continue**, **End Game**, and **Restart**. The letter names the first friend and promises it a loved home for life. Choosing **Continue** adds a top-right **Read Marianna's Letter** button so the same choices remain available during free play.

## Five crops and fictional Petalpal species

Petalpals are original magical species, not versions of real-world animals.

| Crop | Petalpal | Species | Seed unlock |
|---|---|---|---:|
| Corn | Cornocopia | Cobkin | Available immediately |
| Strawberry | Berrybell | Berribloom | 1 crop sold |
| Carrot | Carrohare | Rootrunner | 2 crops sold |
| Pumpkin | Pumpkit | Gourdling | 3 crops sold |
| Turnip | Turnipuff | Cloudroot | 4 crops sold |

## Story cast and Petalpal bonds

- **The player:** whichever Petalpal is harvested first becomes Kevin's, Eneida's, or the custom-named farmer's permanent lifelong first friend.
- **Rowan, Willowroot Market owner and retired orchardist:** Marianna's former sweetheart, now nearest the market he runs; the first available Petalpal after the player's friend helps him remember that young love can become lifelong kindness.
- **Maeve, village carpenter:** Marianna's lifelong childhood friend; her unique Petalpal carries their promise to keep making a home for others.
- **Jun, apprentice farmer:** Marianna's former student; his unique Petalpal recalls patience, second chances, and finding the work he loves.
- **Theo or Nora, garden courier:** a warm, lightly flirty neighbor selected in response to the player's farmer choice; the final unique Petalpal opens a hopeful path toward friendship and new affection.

The mapping is dynamic: the first discovered Petalpal always stays with the player, and the four remaining species are assigned once each to the four active neighbors in crop-list order. No Petalpal is left without one bonded character.

## Pixel-art workflow and evidence

The final earth-tone farmer, Petalpal, townsfolk, farm-tile, farmhouse, and market PNGs are created inside Unity by `Assets/Editor/FinalArtGenerator.cs` using crisp pixel placement. The 144 x 288 `FarmerOptions.png` contains eighteen 48 x 48 frames: nine for Kevin and nine for Eneida, with idle, Walk A, and Walk B poses facing down, up, and sideways. The 720 x 48 `TownsfolkSheet.png` contains fifteen 48 x 48 frames: idle, breathe, and blink/wave animation for Rowan, Maeve, Jun, Theo, and Nora. Softly tapered faces, tiny dark eyes with pinpoint highlights, brows, blush, tiny smiles, layered hair, moving limbs, and role props replace the earlier square-eyed look. In Unity, choose **Petalpals > Generate Final Pixel Art** to reproduce the package. `Assets/Art/Concept/FinalPixilartImportArchive.png` collects the final sheets in one 1600 x 920 local proof board.

The signed-in Pixilart account is **EneidaMariaEsc**. The following named editor autosaves were each independently visible in that signed-in editor on August 7, 2026:

- **PetalpalsAllFinalSprites** (1024 x 589 after Pixilart resized the 1600 x 920 complete archive), **PetalpalsAnimalSprites** (120 x 48), and **Townsfolk48** (240 x 144).
- **WillowrootFarmTiles** (64 x 16), **WillowrootGrassTile** (16 x 16), **WillowrootSoilTile** (16 x 16), **WillowrootPathTile** (16 x 16), and **WillowrootFenceTile** (16 x 16).
- **WillowrootFarmhouse** (64 x 64), **WillowrootMarket** (64 x 64), and **WillowrootFarmers48** (144 x 288).
- **WillowrootStarterCrops** (80 x 64), **WillowrootCorn** (16 x 16), **WillowrootStrawberry** (16 x 16), **WillowrootCarrot** (16 x 16), **WillowrootPumpkin** (16 x 16), **WillowrootTurnip** (16 x 16), and **WillowrootCropConceptBoard**.

Separately, six Unity-created gallery uploads are saved/queued pending Pixilart's public approval: **Petalpals**, **StarterCrops**, **FarmTiles**, **Farmhouse**, **FarmMarket**, and **Farmers48**. The gallery still authoritatively reports `You have (6) uploaded art pending approval`. Editor autosaves are not counted as additional gallery uploads, public submissions, approved works, or cloud files; they are **not saved online** as gallery posts or membership cloud files. The documentation records a Unity-to-Pixilart import workflow and does not claim that these Unity-created pixels were originally created in Pixilart.

## Verification

In Unity, choose **Petalpals > Verify Part 1 Milestone**, **Petalpals > Verify Parts 2 and 3**, and **Petalpals > Verify Part 4 Story and Testing**. The current text reports are saved in `Docs`.

To regenerate the complete scene, choose **Petalpals > Build Parts 2 and 3 Complete Loop**. To create a playable Windows build, choose **Petalpals > Build Windows Playable**. To regenerate the browser build, choose **Petalpals > Build WebGL for GitHub Pages**.

The official **June Songbirds** file from the Google Actions Sound Library is credited under CC BY 4.0 in `Docs/AudioCredits.md`. Its original Ogg Opus download was preserved outside the project, then converted to high-quality Ogg Vorbis at `Assets/Audio/JuneSongbirds.ogg` because Unity 2022 rejected the Opus stream. Unity generated its metadata, the farm scene assigns it, and both gameplay verifiers confirm continuous looping through menus and gameplay. The final Windows keyboard smoke and screenshot session produced zero runtime log issues.

## Key deliverables

- Playable Unity scene: `Assets/Scenes/FarmScene.unity`
- Direct browser playable: `https://eneida-maria-escobar.github.io/EEscobar_DIG2121_Final_2226/`
- Final Unity pixel-art generator: `Assets/Editor/FinalArtGenerator.cs`
- Pixilart import archive: `Assets/Art/Concept/FinalPixilartImportArchive.png` (1600 x 920 local source) plus named editor autosave **PetalpalsAllFinalSprites** (1024 x 589 after Pixilart's maximum-canvas resize); not an additional gallery submission or public approval
- Farmhouse and Willowroot Market: `Assets/Art/Buildings`
- Farmer, Petalpal, and townsfolk sheets: `Assets/Art/Characters`
- Townsfolk Pixilart evidence: `Assets/Art/Characters/TownsfolkPixilartBoard.png` (240 x 144 local PNG) plus named editor autosave **Townsfolk48**; not accepted as a gallery upload or cloud file
- Farm environment sheet: `Assets/Art/Environment/WillowrootFarmTileset.png`
- Crop data entries: `Assets/Data/Crops`
- Farming, economy, interface, and ending controller: `Assets/Scripts/Farming/PetalpalsGameController.cs`
- Tillable plots: `Assets/Scripts/Farming/FarmPlot.cs`
- Roaming Petalpal companions: `Assets/Scripts/Farming/PetalpalCompanion.cs`
- Farmer choice and permanent name: `Assets/Scripts/Player/FarmerChoiceController.cs`
- Movement and directional walk animation: `Assets/Scripts/Player`
- Marianna story and responsive neighbors: `Assets/Scripts/Story/TownsfolkStoryController.cs`
- Testing and balance record: `Docs/TestingAndBalance.md`
- Final gameplay verification: `Docs/FinalGameplayVerification.txt`
- Report-source 1280 x 720 standalone captures: `Docs/Part4OpeningStory.png`, `Docs/Part4VillageTownsfolk.png`, `Docs/FinalShopPreview.png`, `Docs/FinalInventoryPreview.png`, and `Docs/FinalPetalDexPreview.png`. These captures show the uncropped opening, separated labels, readable panels, and one-line **CLOSE TAB** control.
- Latest standalone gameplay evidence: `Screenshots/Gameplay` contains ten final PNGs—seven at 1280 x 720 and three at 1920 x 1080—covering farmer choice, opening letter, farm and townsfolk, market, inventory, PetalDex, and ending letter. The accompanying keyboard smoke completed with zero runtime log issues; the three 1080p captures do not imply a separate full 1080p playthrough.
- Latest signed-in Pixilart evidence: `Screenshots/Pixilart` contains ten 1574 x 824 PNGs showing the editor autosave list and the final farmers, market, farmhouse, farm tiles, starter crops, Petalpals, and townsfolk artwork.
- Current six-page visual report: `output/pdf/EEscobar_DIG2121_Final_04.pdf`. It was regenerated with the verified audio wording and current Pixilart status, and all six rendered pages passed visual inspection.
- The three targeted 1920 x 1080 captures document the opening, farm, and ending layouts; the evidence does not claim a separate full 1080p manual playthrough. Responsive source rules and automated verifier facts provide the additional higher-resolution checks.
- Verified ambience source, format conversion, attribution, and runtime status: `Docs/AudioCredits.md`
- Written component: `Docs/WrittenComponent.md`
- Legacy visual evidence notice: `Docs/LegacyEvidenceNotice.md`
