# Pixilart Artwork Record

All original character and collectible sprite work for this milestone was developed as small pixel sheets for the signed-in Pixilart workspace for `EneidaMariaEsc`, then exported as PNG assets for Unity. The redesign uses the original **Willowroot Earth** palette: deep bark, walnut, clay, moss, pine, muted denim, slate, stone grey, oat, and warm white.

## Farmer options

`Assets/Art/Characters/FarmerOptions.png` is a 72 x 72 pixel sheet. Its first row contains Kevin's idle and two walk poses. Its second row contains Eneida's idle and two walk poses. Each farmer now uses a detailed 24 x 24 frame with shaped brows, two-tone eyes, nose and cheek pixels, a small smile, hair highlights, jacket lapels, buttons, belt hardware, visible hands, trouser cuffs, and shaded boots. Kevin has a porcelain-pale complexion and clearly visible dirty-blonde hair; Eneida has a fair complexion and long walnut-brown hair. Kevin wears muted denim, moss, walnut, and bark. Eneida wears sage, cream, denim, walnut, and clay. Unity slices the sheet into:

- `Boy_Idle`, `Boy_WalkA`, `Boy_WalkB`
- `Girl_Idle`, `Girl_WalkA`, `Girl_WalkB`

## Petalpals

`Assets/Art/Characters/PetalpalsAnimalSheet.png` is an 80 x 32 pixel sheet drawn in Pixilart. The upper row contains five idle poses and the lower row contains five running poses:

- Cornocopia, an oat-and-walnut squirrel with a curled tail and moss leaf details.
- Berrybell, a clay meadow bunny with cream ears and a sage berry collar.
- Carrohare, a rust-and-oat garden hare with pine leaf details.
- Pumpkit, a clay-and-walnut pumpkin-patch fox with a pine sprout.
- Turnipuff, a warm-white lamb with a slate face and sage turnip tuft.

Petalpals wiggle when they are ready to harvest. After collection, Unity alternates their two Pixilart poses while they run, pause, bob, turn, and wander around the farm.

## Crop growth

`Assets/Art/Crops/PetalpalsStarterCrops.png` is an 80 x 64 pixel sheet containing four 16 x 16 growth stages for corn, strawberry, carrot, pumpkin, and turnip. Unity slices these twenty sprites and assigns them to five reusable `CropDefinition` data assets.

Nearest-neighbor filtering, 16 pixels per unit, no compression, and no mipmaps preserve the crisp Pixilart appearance in Unity.

## Townsfolk

`Assets/Art/Characters/TownsfolkSheet.png` is a 96 x 24 pixel sheet containing four original village neighbors. Every neighbor now has a 24 x 24 silhouette with facial shading, expressive eyes, individual hair details, layered clothing, hands, belts, and a role-specific prop. Maeve wears clay work clothes and a carpenter's tool, Jun wears a pine cap, glasses, and a moss apron, Lila wears a muted denim field coat with a satchel and braid, and Bram wears an oat baker's cap, beard, and apron. Unity slices the sheet into four 24 x 24 characters at runtime. Each neighbor gently bobs beside the village shop and has a name label, role, greeting, and progress-based dialogue.
