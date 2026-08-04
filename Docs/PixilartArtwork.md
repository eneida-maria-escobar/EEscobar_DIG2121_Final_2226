# Pixilart Artwork Record

All original character and collectible sprite work for this milestone was drawn in the signed-in Pixilart workspace for `EneidaMariaEsc` and exported as PNG pixel sheets before being imported into Unity.

## Farmer options

`Assets/Art/Characters/FarmerOptions.png` is a 48 x 48 pixel sheet. Its first row contains the boy farmer's idle and two walk poses. Its second row contains the girl farmer's idle and two walk poses. Both choices use large two-pixel eyes with highlights, cheek color, individual hair silhouettes, expressive clothing, and offset arm/leg poses. Unity slices the sheet into:

- `Boy_Idle`, `Boy_WalkA`, `Boy_WalkB`
- `Girl_Idle`, `Girl_WalkA`, `Girl_WalkB`

## Petalpals

`Assets/Art/Characters/PetalpalsAnimalSheet.png` is an 80 x 32 pixel sheet drawn in Pixilart. The upper row contains five idle poses and the lower row contains five running poses:

- Cornocopia, a golden squirrel with a corn-cob tail and green leaf details.
- Berrybell, a pink meadow bunny with berry spots and long strawberry-like ears.
- Carrohare, an orange garden hare with upright carrot-leaf ears.
- Pumpkit, a pumpkin-patch fox with rosy cheeks, a leafy cap, and a cream tail tip.
- Turnipuff, a lavender lamb with turnip-soft wool, side ears, and a leafy tuft.

Petalpals wiggle when they are ready to harvest. After collection, Unity alternates their two Pixilart poses while they run, pause, bob, turn, and wander around the farm.

## Crop growth

`Assets/Art/Crops/PetalpalsStarterCrops.png` is an 80 x 64 pixel sheet containing four 16 x 16 growth stages for corn, strawberry, carrot, pumpkin, and turnip. Unity slices these twenty sprites and assigns them to five reusable `CropDefinition` data assets.

Nearest-neighbor filtering, 16 pixels per unit, no compression, and no mipmaps preserve the crisp Pixilart appearance in Unity.

## Townsfolk

`Assets/Art/Characters/TownsfolkSheet.png` is a 64 x 16 pixel sheet containing four original village neighbors drawn and exported in Pixilart. Maeve has auburn hair and coral work clothes, Jun has a green cap and teal apron, Lila has a pink cap and lavender field clothes, and Bram has a cream cap, beard, and gold apron. Unity slices the sheet into four 16 x 16 characters at runtime. Each neighbor gently bobs beside the village shop and has a name label, role, greeting, and progress-based dialogue.
