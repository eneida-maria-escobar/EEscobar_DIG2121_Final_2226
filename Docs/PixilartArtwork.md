# Pixilart Artwork Record

All original character and collectible sprite work for this milestone was drawn in the signed-in Pixilart workspace for `EneidaMariaEsc` and exported as PNG pixel sheets before being imported into Unity.

## Farmer options

`Assets/Art/Characters/FarmerOptions.png` is a 48 x 48 pixel sheet. Its first row contains the boy farmer's idle and two walk poses. Its second row contains the girl farmer's idle and two walk poses. Both choices use large two-pixel eyes with highlights, cheek color, individual hair silhouettes, expressive clothing, and offset arm/leg poses. Unity slices the sheet into:

- `Boy_Idle`, `Boy_WalkA`, `Boy_WalkB`
- `Girl_Idle`, `Girl_WalkA`, `Girl_WalkB`

## Petalpals

`Assets/Art/Characters/PetalpalsCharacterSheet.png` contains:

- Cornocopia, a yellow corn companion with green leaf details.
- Berrybell, a red strawberry companion with a leafy crown.
- Carrohare, an orange carrot companion with upright green leaves.
- Pumpkit, a round orange pumpkin companion with a green top.
- Turnipuff, a purple turnip companion with green leaves.

## Crop growth

`Assets/Art/Crops/PetalpalsStarterCrops.png` is an 80 x 64 pixel sheet containing four 16 x 16 growth stages for corn, strawberry, carrot, pumpkin, and turnip. Unity slices these twenty sprites and assigns them to five reusable `CropDefinition` data assets.

Nearest-neighbor filtering, 16 pixels per unit, no compression, and no mipmaps preserve the crisp Pixilart appearance in Unity.
