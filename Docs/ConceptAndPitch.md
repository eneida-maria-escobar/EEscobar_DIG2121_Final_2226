# Petalpals - Finalized Concept and Pitch

## One-sentence pitch

Restore Grandmother Marianna's homestead in a cozy 2D farming adventure where tending five ordinary harvests prepares the sixth planted crop to awaken as a collectible Petalpal.

## Short pitch

Petalpals combines the calm, repeatable satisfaction of a farming simulator with the excitement of discovering original magical species. The player plants, waters, harvests, and sells crops to restore an inherited family farm. Each of the five course-version crops has one hidden companion. After five ordinary harvests of a crop, the sixth plant of that crop—reserved when its seed is planted—can be collected as its Petalpal. Accelerated growth keeps the complete farming-to-Petalpal loop demonstrable in about ten minutes.

## Player fantasy

The player should feel like a capable new farmer bringing a quiet family place back to life through small, understandable actions. Progress is visible in the farm, crop inventory, PetalDex, roaming companions, and relationships with the village.

## Core loop

1. Prepare one of 18 soil plots and plant a seed.
2. Water and tend crops over several accelerated in-game days.
3. Harvest produce and sell it for coins.
4. Buy seeds and unlock the other crop types.
5. Harvest five ordinary plants of one crop and discover the sixth planted one as its Petalpal.
6. Let the first discovered Petalpal choose the player as its lifelong first friend, then connect each of the four remaining Petalpals to one active neighbor.
7. Fill the PetalDex and follow each neighbor from an introduction to a Petalpal-linked memory and then a final story.
8. After five Petalpals and four closed final stories, read Marianna's legacy letter and choose whether to continue, end, or restart.

## Audience and presentation

- Audience: casual and cozy-game players, with core instructions and story sentences written clearly enough for a seven-year-old to follow.
- First platform: Windows PC.
- Camera: top-down 2D.
- Controls: keyboard movement, three numbered tools, one context action, visible seed controls, and clearly labeled menus.
- Session style: a complete, satisfying course demonstration in approximately 10 minutes.
- Visual direction: earth-tone storybook colors and cute 48 x 48 chibi farmers and townsfolk. Softly tapered faces use small dark 2 x 2 or 2 x 3 eyes with tiny highlights instead of large white rectangles, plus brows, blush, tiny smiles, short limbs, and three- or four-shade hair. Kevin and Eneida share an eighteen-frame directional sheet; the five neighbors each have idle, breathe, and blink/wave frames.
- Interface direction: tools, tracked crop, `Q`/`R` seed controls, shortcuts, time, money, sales, final memories, and Petalpal progress share one readable bottom information area. Recurring gameplay text starts at 20 px at 720p, story body text starts at 24 px, and 1080p increases both. Petalpal chatter appears on a cream bubble with a dark border and dark text.
- Genre inspiration: readable top-down farming, daily crop care, a bottom tool bar, village commerce, character stories, and collection-book discovery, while retaining original Petalpals characters, names, fictional species, artwork, and sixth-plant mechanic.

## Art workflow

The final farmer, Petalpal, townsfolk, building, and environment sheets are produced inside Unity by `Assets/Editor/FinalArtGenerator.cs`. The PNG files use the Willowroot Earth palette and point-filtered pixel dimensions. On the signed-in **EneidaMariaEsc** Pixilart account, six Unity-created uploads—**Petalpals**, **StarterCrops**, **FarmTiles**, **Farmhouse**, **FarmMarket**, and **Farmers48**—are saved/queued pending public approval. The complete archive and individual art sheets are also present as the named editor autosaves listed in `Docs/PixilartArtwork.md`; those autosaves are not additional gallery uploads or public approvals. This record does not describe the Unity-produced PNGs as originally drawn or exported from Pixilart. **June Songbirds** from the Google Actions Sound Library is credited under CC BY 4.0 in `Docs/AudioCredits.md`. After Unity 2022 rejected the official Ogg Opus stream, an externally backed-up source was converted to high-quality Ogg Vorbis at the same `Assets/Audio/JuneSongbirds.ogg` path; Unity import, scene assignment, continuous looping, volume, and Windows runtime behavior are verified.

## Part 1 foundation

Part 1 established a working Unity 2D project, organized source folders, Visual Studio Code integration, Git version control, starter crop art direction, and one playable farm scene built with Tilemaps. Later parts build on that same scene rather than creating a second game.

## Instructor-directed scope revision

Following feedback from Professor Darius Brown, the course project was restructured from an open-ended 100-plus-crop plan into five crops and five Petalpals. The demo goal is five ordinary harvests, and crop growth takes seconds rather than long in-game days. This preserves the core design while making the complete loop achievable for one developer and fully playable during a 10- to 15-minute grading session.
