# Parts 2 and 3 Completion Checklist

## Part 2: Core Farming System

- [x] Player movement with WASD and arrow-key support.
- [x] Rigidbody2D movement, BoxCollider2D collision, and fenced farm boundaries.
- [x] Smooth camera follow.
- [x] Start-of-game choice between Kevin and Eneida with a one-time custom name.
- [x] One combined 144 x 288 farmer sheet contains eighteen 48 x 48 directional frames: nine each for Kevin and Eneida, with idle, Walk A, and Walk B poses for down, up, and side movement.
- [x] Both cute chibi farmers animate their arms, hands, legs, and boots while walking; side poses mirror for left movement.
- [x] Eighteen interactive plots in symmetrical left and right groups.
- [x] Hoe/till action.
- [x] Plant action with selectable seeds.
- [x] Water action and watered-soil visual state.
- [x] Three-day crop growth with five-second in-game days.
- [x] Four reusable growth sprites for every crop.
- [x] ScriptableObject crop data entries.
- [x] Corn, strawberry, carrot, pumpkin, and turnip.
- [x] Harvest action and lifetime per-crop harvest tracking.

Part 2 milestone: **complete**. The player can plant, grow, and harvest all five starter crops.

## Part 3: Economy, counters, and Petalpals

- [x] Seed and harvested-produce inventory.
- [x] Coin balance and crop sale values.
- [x] Pixel-art Willowroot Market on the top-right of the farm, with a market emblem and no `SEED` world-sign text.
- [x] Pixel-art farmhouse on the top-left of the farm.
- [x] Dynamic farmhouse sign changes to the confirmed player name followed by **HOME**.
- [x] Willowroot Market rows display crop name, buy price, sell price, owned seeds, owned produce, and remaining Petalpal progress together.
- [x] Progressive seed unlocking based on total crops sold.
- [x] Per-crop harvest and planting counters.
- [x] Instructor-scaled five-harvest goal for the course demo.
- [x] The sixth planted seed of each crop is reserved as its Petalpal, independent of maturity order.
- [x] Cornocopia, Berrybell, Carrohare, Pumpkit, and Turnipuff are original fictional species: Cobkin, Berribloom, Rootrunner, Gourdling, and Cloudroot.
- [x] Idle and running pixel-art poses for all five Petalpals.
- [x] Mature Petalpals bounce and sway to attract attention before harvest.
- [x] Harvested Petalpals run, pause, turn, bob, and wander around the farm, with roaming capped at `y = 2.8` so they stay below homes and townsfolk.
- [x] Nearby companions occasionally show a cute name-and-sound message inside an opaque cream bubble with a dark border and dark text, then wait through an 8–14 second cooldown.
- [x] Petalpal colliders prevent the farmer from walking through roaming companions.
- [x] The first Petalpal harvested is stored permanently as the player's lifelong first friend, is labeled in the PetalDex, and makes the inherited farm feel like home.
- [x] The four remaining Petalpals are assigned one-to-one to Rowan, Maeve, Jun, and Theo or Nora, so all five Petalpals have one bonded character.
- [x] PetalDex field guide uses compact, unclipped cards without blurred middle text or real-animal labels.
- [x] Bottom-only farm interface combines tools, `Q`/`R` seed controls, shortcuts, time, coins, sales, final-memory count, and Petalpal progress.
- [x] At 720p, recurring gameplay text is at least 20 px and story body text is 24 px; 1080p layouts increase type sizes, with prominent headings and dark readable text in every hover/active/focused/selected state.
- [x] Plain-language, step-by-step prompts support first-time and younger players.
- [x] Full farming-to-selling-to-unlocking-to-collecting loop.

Part 3 milestone: **complete**.

## Quality and submission

- [x] Unity verifiers cover Parts 2 and 3 requirements.
- [x] Final pixel art is reproducible inside Unity through **Petalpals > Generate Final Pixel Art**.
- [x] Six Unity-created art uploads are saved/queued on the signed-in **EneidaMariaEsc** Pixilart account pending public approval: **Petalpals**, **StarterCrops**, **FarmTiles**, **Farmhouse**, **FarmMarket**, and **Farmers48**.
- [x] Independently verified the signed-in editor autosaves **PetalpalsAllFinalSprites** (1024 x 589), **PetalpalsAnimalSprites** (120 x 48), **Townsfolk48** (240 x 144), **WillowrootFarmTiles** (64 x 16), **WillowrootGrassTile**, **WillowrootSoilTile**, **WillowrootPathTile**, and **WillowrootFenceTile** (each 16 x 16), **WillowrootFarmhouse** and **WillowrootMarket** (each 64 x 64), **WillowrootFarmers48** (144 x 288), **WillowrootStarterCrops** (80 x 64), **WillowrootCorn**, **WillowrootStrawberry**, **WillowrootCarrot**, **WillowrootPumpkin**, and **WillowrootTurnip** (each 16 x 16), plus **WillowrootCropConceptBoard**.
- [x] Those named editor autosaves are not saved online as additional gallery posts or cloud files. The gallery remains at exactly six queued uploads pending approval.
- [x] Visual Studio Code is configured for C# editing.
- [x] Documentation and controls match the final implementation; older screenshots and Final 03 remain historical, while the five current 1280 x 720 captures and regenerated Final 04 PDF are current evidence.
- [x] Public GitHub repository is under Eneida's account.

The Windows build and manual play checks must be rerun after any final code or scene regeneration; the latest text reports record the exact verification status.
