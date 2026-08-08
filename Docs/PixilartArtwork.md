# Pixel Artwork and Pixilart Evidence Record

## Verified production workflow

The final Willowroot visual package is generated inside Unity by `Assets/Editor/FinalArtGenerator.cs`, using direct pixel placement and the shared Willowroot Earth palette. In Unity, **Petalpals > Generate Final Pixel Art** reproduces the farmer, Petalpal, townsfolk, farmhouse, shop, and environment PNGs. The output files use nearest-neighbor-friendly dimensions, transparent backgrounds where needed, and crisp color blocks.

The signed-in Pixilart account is **EneidaMariaEsc**. Six Unity-created uploads were submitted with Public visibility and are saved/queued in Pixilart's pending-approval system. They are not described as approved or publicly viewable until Pixilart finishes that review.

| Pixilart title | Local Unity-created source | Current account status |
|---|---|---|
| Petalpals | `Assets/Art/Characters/PetalpalsAnimalSheet.png` | Saved/queued; pending public approval |
| StarterCrops | `Assets/Art/Crops/PetalpalsStarterCrops.png` | Saved/queued; pending public approval |
| FarmTiles | `Assets/Art/Environment/WillowrootFarmTileset.png` | Saved/queued; pending public approval |
| Farmhouse | `Assets/Art/Buildings/farmer_house.png` | Saved/queued; pending public approval |
| FarmMarket | `Assets/Art/Buildings/village_shop.png` | Saved/queued; pending public approval |
| Farmers48 | `Assets/Art/Characters/FarmerOptions.png` | Saved/queued; pending public approval |

`Assets/Art/Concept/FinalPixilartImportArchive.png` is a 1600 x 920 local contact sheet containing every main design category and enlarged animation frames. Pixilart applied its maximum-canvas resize to the editor copy, so the complete **PetalpalsAllFinalSprites** autosave is 1024 x 589 while the local Unity-created PNG remains 1600 x 920.

## Verified signed-in editor autosaves

Every entry below was independently visible in the signed-in **EneidaMariaEsc** Pixilart editor on August 7, 2026. The dimensions are the visible editor canvas sizes; the concept-board dimension is intentionally omitted because it was not independently recorded.

| Named Pixilart editor autosave | Editor size | Local Unity-created source |
|---|---:|---|
| PetalpalsAllFinalSprites | 1024 x 589 | `Assets/Art/Concept/FinalPixilartImportArchive.png` (1600 x 920 local source) |
| PetalpalsAnimalSprites | 120 x 48 | `Assets/Art/Characters/PetalpalsAnimalSheet.png` |
| Townsfolk48 | 240 x 144 | `Assets/Art/Characters/TownsfolkPixilartBoard.png` |
| WillowrootFarmTiles | 64 x 16 | `Assets/Art/Environment/WillowrootFarmTileset.png` |
| WillowrootGrassTile | 16 x 16 | `Assets/Art/Environment/grass_tile.png` |
| WillowrootSoilTile | 16 x 16 | `Assets/Art/Environment/soil_tile.png` |
| WillowrootPathTile | 16 x 16 | `Assets/Art/Environment/path_tile.png` |
| WillowrootFenceTile | 16 x 16 | `Assets/Art/Environment/fence_tile.png` |
| WillowrootFarmhouse | 64 x 64 | `Assets/Art/Buildings/farmer_house.png` |
| WillowrootMarket | 64 x 64 | `Assets/Art/Buildings/village_shop.png` |
| WillowrootFarmers48 | 144 x 288 | `Assets/Art/Characters/FarmerOptions.png` |
| WillowrootStarterCrops | 80 x 64 | `Assets/Art/Crops/PetalpalsStarterCrops.png` |
| WillowrootCorn | 16 x 16 | `Assets/Art/Crops/corn.png` |
| WillowrootStrawberry | 16 x 16 | `Assets/Art/Crops/strawberry.png` |
| WillowrootCarrot | 16 x 16 | `Assets/Art/Crops/carrot.png` |
| WillowrootPumpkin | 16 x 16 | `Assets/Art/Crops/pumpkin.png` |
| WillowrootTurnip | 16 x 16 | `Assets/Art/Crops/turnip.png` |
| WillowrootCropConceptBoard | Dimension not independently recorded | `Assets/Art/Concept/StarterCropConceptBoard.png` |

The editor autosaves are evidence that the Unity-created images are accessible inside Pixilart; they are not additional gallery uploads, public submissions, approvals, or membership cloud files and are **not saved online** as gallery posts. Separately, the gallery still says exactly `You have (6) uploaded art pending approval`. This is a truthful Unity-to-Pixilart import workflow, not a claim that the pixels were originally created, drawn, or exported from Pixilart.

## Farmer options

`Assets/Art/Characters/FarmerOptions.png` is a 144 x 288 sheet containing eighteen 48 x 48 frames. Kevin and Eneida each receive nine frames: down, up, and side-facing rows with idle, Walk A, and Walk B poses. Unity mirrors the side row for left movement. Arms, hands, legs, and boots alternate while walking, and the correct directional idle pose remains after movement stops.

Unity imports and slices this sheet at 48 pixels per unit so every frame keeps its intended scale and point-filtered edges.

Kevin has very pale skin, a fluffy dirty-blonde fringe with several soft shades, small dark eyes with tiny highlights, brows, blush, a tiny smile and nose, short moving limbs, and earth-tone field colors. Eneida has pale skin, long soft walnut-brown hair with a side part, braid and ribbon, a feminine silhouette, the same small expressive facial scale, and sage, cream, and blue-grey details. The rounded faces taper gently toward the chin and avoid large white rectangular eyes or heavy black eye frames. The start screen identifies them only by name and does not narrate their clothing.

## Petalpals

`Assets/Art/Characters/PetalpalsAnimalSheet.png` is a 120 x 48 sheet. The upper row contains five 24 x 24 idle poses and the lower row contains five running poses. Each design combines crop shapes, expressive eyes, earth-tone markings, and a distinct fantasy silhouette.

| Petalpal | Fictional species | Visual identity |
|---|---|---|
| Cornocopia | Cobkin | Kernel shell, husk fins, and a spiral cob tail |
| Berrybell | Berribloom | Heart mantle, leafy crown, and bell-shaped chest light |
| Carrohare | Rootrunner | Tall leaf antennae and a bright root stripe |
| Pumpkit | Gourdling | Ribbed mask, leaf crest, and curling vine tail |
| Turnipuff | Cloudroot | Cloud-ring body, slate mask, and sprout antlers |

Mature Petalpals gently wiggle to attract attention. After collection, they alternate poses while running, pausing, bobbing, turning, and wandering. They remain at or below `y = 2.8`, safely below the townsfolk and buildings. When the farmer comes close, one companion at a time can show a brief name-and-sound message inside an opaque cream bubble with a dark border and dark text; an 8–14 second randomized cooldown prevents constant chatter. Rigidbody2D and BoxCollider2D components make the roaming companions solid so the farmer cannot pass through them.

## Townsfolk

`Assets/Art/Characters/TownsfolkSheet.png` is a 720 x 48 sheet containing fifteen 48 x 48 frames. Rowan, Maeve, Jun, Theo, and Nora each have an idle pose, a breathing pose, and a blink/wave pose. The game displays four neighbors at once; Theo or Nora fills the lightly flirty role in response to the selected farmer. Soft tapered faces, small dark highlighted eyes, brows, blush, tiny smiles, three- or four-shade hair, short limbs, and story-specific props keep each neighbor distinct, cute, and readable. Every active townsperson animates, has a collider, and cannot be walked through.

Runtime slicing also uses 48 pixels per unit and selects each person's three-frame block without mixing neighboring characters.

For account presentation, `TownsfolkPixilartBoard.png` rearranges those same fifteen frames into a five-column by three-row board without altering the character pixels. Its **Townsfolk48** editor autosave can be reopened in Pixilart, but a gallery submission must wait until the current six pending approvals clear.

## Buildings and farm environment

- `Assets/Art/Buildings/farmer_house.png`: a 64 x 64 warm plaster-and-timber farmhouse with slate roof, windows, door, chimney, and flower details. Its world label changes to the confirmed player name followed by **HOME**.
- `Assets/Art/Buildings/village_shop.png`: a 64 x 64 Willowroot Market with a pine roof, market-emblem sign, doorway, display window, sacks, and produce crates. The world sign does not contain `SEED`.
- `Assets/Art/Environment/WillowrootFarmTileset.png`: a 64 x 16 strip containing grass, soil, path, and fence tiles.
- `Assets/Art/Environment/grass_tile.png`, `soil_tile.png`, `path_tile.png`, and `fence_tile.png`: the individual Tilemap-ready versions.

## Crops and import settings

`Assets/Art/Crops/PetalpalsStarterCrops.png` is an 80 x 64 sheet containing four 16 x 16 stages for all five crops. Unity slices twenty sprites and assigns them to five reusable `CropDefinition` assets. Point filtering, no mipmaps, and no texture compression preserve the intended pixel edges throughout the final game.
