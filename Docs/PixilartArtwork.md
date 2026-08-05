# Pixilart Artwork Record

All original character and collectible sprite work for this milestone was developed as small pixel sheets for the signed-in Pixilart workspace for `EneidaMariaEsc`, then exported as PNG assets for Unity. The redesign uses the original **Willowroot Earth** palette: deep bark, walnut, clay, moss, pine, muted denim, slate, stone grey, oat, and warm white.

## Farmer options

`Assets/Art/Characters/FarmerOptions.png` is a 72 x 144 pixel sheet. Kevin and Eneida each have separate down, up, and side-facing rows, and every row contains an idle pose plus two alternating walk poses. Unity mirrors the side row for left movement. Arms, hands, legs, and boots visibly swing in opposite directions while the correct directional idle pose remains after the player stops. Each farmer uses a detailed 24 x 24 frame with expressive eyes, face shading, hair highlights, hands, and shaded boots. Kevin has a porcelain-pale complexion and dirty-blonde hair. Eneida has a softer feminine silhouette, fair complexion, long waved walnut-brown hair, side-swept fringe, small cream bow, cream blouse, sage pinafore, walnut belt, and blue-grey satchel. Unity slices the sheet into:

- nine directional sprites for Kevin: down, up, and side idle/WalkA/WalkB poses
- nine directional sprites for Eneida: down, up, and side idle/WalkA/WalkB poses

## Petalpals

`Assets/Art/Characters/PetalpalsAnimalSheet.png` is a 120 x 48 pixel sheet drawn in Pixilart. The upper row contains five detailed 24 x 24 idle poses and the lower row contains five running poses with a bounce and wider stride. The original creature-collector redesign gives each companion a stronger animal silhouette, expressive eyes, crop-linked markings, and a recognizable tail, ears, crest, or fleece:

- Cornocopia, a golden squirrel-drake with kernel armor, husk fins, and a spiral cob tail.
- Berrybell, a strawberry fawn-cat with a leafy crown, berry mantle, and bell chest marking.
- Carrohare, a swift root hare with towering leaf ears, an angular mask, and spring feet.
- Pumpkit, a pumpkin fox-cat with carved mask markings, leaf crest, and curling vine tail.
- Turnipuff, a cloud-lamb guardian with sprout antlers and a slate face mask.

Petalpals wiggle when they are ready to harvest. After collection, Unity alternates their two Pixilart poses while they run, pause, bob, turn, and wander around the farm.

## Crop growth

`Assets/Art/Crops/PetalpalsStarterCrops.png` is an 80 x 64 pixel sheet containing four 16 x 16 growth stages for corn, strawberry, carrot, pumpkin, and turnip. Unity slices these twenty sprites and assigns them to five reusable `CropDefinition` data assets.

Nearest-neighbor filtering, 16 pixels per unit for crops, 24 pixels per unit for the redesigned characters, no compression, and no mipmaps preserve the crisp Pixilart appearance in Unity.

## Townsfolk

`Assets/Art/Characters/TownsfolkSheet.png` is a 96 x 24 pixel sheet containing four original village neighbors. Every neighbor now has a 24 x 24 silhouette with facial shading, expressive eyes, individual hair details, layered clothing, hands, belts, and a role-specific prop. Maeve wears clay work clothes and a carpenter's tool, Jun wears a pine cap, glasses, and a moss apron, Lila wears a muted denim field coat with a satchel and braid, and Bram wears an oat baker's cap, beard, and apron. Unity slices the sheet into four 24 x 24 characters at runtime. Each neighbor gently bobs beside the village shop and has a name label, role, greeting, and progress-based dialogue.
