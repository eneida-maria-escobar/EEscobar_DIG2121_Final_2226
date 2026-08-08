# Willowroot Earth Visual Guide

Willowroot Homestead uses a quiet woodland palette so the farm, people, interface, buildings, and Petalpals feel like one original world. Keep edges crisp, avoid gradients, and use nearest-neighbor scaling in Unity and when the PNG sheets are opened in Pixilart.

| Color | Hex | Main use |
|---|---|---|
| Deep Bark | `#2D2925` | Outlines, boots, eyes, text, darkest shadows |
| Walnut | `#5A4136` | Hair, timber, backpacks, creature markings |
| Clay | `#8A5F47` | Jackets, warm panels, soil and body accents |
| Rust | `#9A6A52` | Cheeks, warm highlights, produce details |
| Moss | `#63704A` | Scarves, plants, seed details |
| Pine | `#3F5545` | Dark leaves, borders, roofs, village accents |
| Muted Denim | `#526A78` | Kevin's field colors, coats, guide panels |
| Slate | `#6E7B80` | Cool shadows and Cloudroot markings |
| Stone | `#9AA09B` | Neutral panels, masonry, quiet highlights |
| Sage | `#89977B` | Eneida's accents, soft leaves, clothing |
| Oat | `#D7C9A5` | Bottom bar, parchment, light creature details |
| Warm White | `#EEE9DA` | Shirts, eye highlights, story letters |

## Character direction

- Kevin and Eneida use 48 x 48 chibi proportions across eighteen combined frames: nine per farmer, with down, up, and side rows and idle, Walk A, and Walk B poses. Kevin has very pale skin and a fluffy, layered dirty-blonde fringe. Eneida has pale skin, long soft walnut-brown hair, a side part, braid, ribbon, and a feminine silhouette. Both use softly tapered faces, small 2 x 2 or 2 x 3 dark eyes with tiny highlights, brows, blush, tiny smiles and noses, short limbs, and alternating arms and legs during movement.
- Rowan, Maeve, Jun, Theo, and Nora use three 48 x 48 frames each: idle, breathe, and blink/wave. Three- or four-shade hair, recognizable fringes, curls, or braids, small highlighted eyes, brows, blush, tiny smiles, short limbs, and role-specific props keep every person distinct and expressive.
- Petalpals read first as original fantasy crop spirits. Each species has a distinct crest, mantle, mask, shell, antenna, tail, or antler shape without being labeled as a real-world animal.
- Pink, neon purple, and high-saturation gold are not part of the Willowroot Earth palette.

## Environment direction

The top-left farmhouse uses warm plaster, timber, slate, moss, and flower accents. The top-right Willowroot Market uses cream walls, a pine roof, a market-emblem sign without `SEED` text, a display window, sacks, and produce crates. Both buildings sit around `y = 6.7`; townsfolk sit around `y = 4.9`, and roaming Petalpals remain at or below `y = 2.8`. Grass, soil, path, and fence tiles reuse the same restrained colors so characters remain easy to read.

## Interface direction

Warm oat and cream panels belong to farming actions, Marianna's letters, and Petalpal speech bubbles. Pine and moss signal growth and selection. Muted denim and slate belong to the PetalDex and information areas. Clay marks important headings and story moments. Deep Bark is the shared outline and text color in normal, hover, active, focused, and selected states. At 720p, recurring gameplay text is at least 20 px and story body text is 24 px; 1080p uses larger variants. All recurring farm status information belongs in the bottom bar; the only post-ending top-right control is **Read Marianna's Letter** after the player chooses Continue.
