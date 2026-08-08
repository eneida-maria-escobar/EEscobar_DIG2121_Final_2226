# Testing and Balance Record

## Course-build target

Professor Darius Brown advised that one hundred crops and a fifty-harvest Petalpal threshold would require too many hours to develop and grade. The course target is therefore one complete loop with five crops, five Petalpals, five-second days, and five ordinary harvests before the sixth planted crop becomes the companion. A new player should be able to demonstrate farming, selling, unlocking, and a Petalpal discovery within ten minutes.

## Automated verification targets

- Part 1: 2D farm, Tilemaps, collision, player, camera, movement, project organization, and build settings.
- Parts 2 and 3: both farmer choices, eighteen 48 x 48 directional farmer frames, 18 symmetrical plots, five crop data assets, growth stages, inventory, economy, progressive unlocks, exact sixth-plant reservation, Petalpal wiggle, cream proximity chatter bubble and cooldown, roaming capped at `y = 2.8`, solid companion collision, persistent first-friend bond, readable Willowroot Market, PetalDex, dynamic home label, and building art.
- Part 4: complete one-page Marianna letter without cropped closing text, permanent name, eagerly-waiting-townsfolk line, Rowan/Maeve/Jun/Theo-or-Nora roles, fifteen 48 x 48 animated townsfolk frames, child-friendly introduction-linked-memory-final-story sequencing, one player bond plus four unique neighbor bonds, `F` interaction, completion only after four closed final stories, post-Continue letter reopen control, and the future crop template.
- Interface: at 720p, recurring gameplay text is at least 20 px and story body text is 24 px; at 1080p, larger variants are used. Letters, dialogue, prompts, HUD, market, inventory, and PetalDex keep dark text in normal, hover, active, focused, and selected states.
- Layout: the farmhouse and market are around `y = 6.7`, townsfolk are around `y = 4.9`, Rowan is nearest the market, and Petalpals remain below `y = 2.8`.
- Artwork: Unity-generated final PNGs exist at their documented paths and import with point filtering. Six titled gallery uploads are saved/queued under **EneidaMariaEsc** pending Pixilart approval. The complete archive, townsfolk board, character sheets, buildings, tiles, and crops are also independently visible as the named editor autosaves documented in `Docs/PixilartArtwork.md`; these are not additional gallery uploads or approvals.
- Audio: **June Songbirds** from the Google Actions Sound Library is credited under CC BY 4.0. Its externally backed-up Ogg Opus source was converted to high-quality Ogg Vorbis because Unity 2022 rejected Opus. `Assets/Audio/JuneSongbirds.ogg` now imports successfully, is assigned in the scene, and passes continuous loop, volume, and Windows runtime verification.

## Manual classroom test route

1. Choose Kevin or Eneida. Confirm that the background is opaque light brown, enter or keep a name, and verify the name cannot be changed afterward.
2. Read Marianna's complete single-page letter. Confirm the final signature is visible, the letter says the four neighbors are eagerly waiting, and no closing text is cropped before selecting **Begin the farm**.
3. Walk with WASD and confirm the camera follows; fences, townsfolk, buildings, and roaming Petalpals block passage correctly. Confirm companions never roam above `y = 2.8` into the village.
4. Approach Rowan, Maeve, Jun, and Theo or Nora. Confirm each one visibly cycles through idle, breathe, and blink/wave frames. Press `F` and confirm every talk prompt and first conversation works. Confirm Rowan identifies himself as Willowroot Market's owner and stands nearest it.
5. Confirm the farm has 18 plots arranged as matching left and right groups.
6. Till with `1` + `E`, plant with `2` + `E`, switch crops with the visible `Q`/`R` controls, and water with `3` + `E`.
7. Confirm three five-second days advance a watered crop through four visible stages.
8. Harvest with `E`, open inventory with `I`, and confirm produce and lifetime counters increase.
9. Open Willowroot Market with `B`. Verify one-line crop rows show buy price, sell price, owned seeds, owned produce, and Petalpal progress without up/down-arrow instructions. Confirm the world sign does not say `SEED`.
10. Sell produce, buy seeds, and confirm crop types unlock after one through four total sales.
11. Plant at least six seeds of one crop. Confirm the first five harvested are ordinary and the sixth **planted** crop is the Petalpal even if growth order changes.
12. Confirm the mature Petalpal wiggles, then harvest it. Open the PetalDex with `Tab`, verify its compact card is unclipped and readable through the middle, and confirm it is described as a fictional species.
13. Confirm the first collected companion is labeled **FIRST FRIEND**, bonds to the confirmed player name, roams, and collides with the farmer. Walk close and verify its name and cute sound appear on an opaque cream bubble with a dark border and dark text, then wait through its cooldown.
14. Discover the remaining Petalpals and verify each is assigned to a different active neighbor. Confirm the PetalDex accounts for one player bond plus four one-to-one neighbor bonds.
15. Verify every recurring status item appears along the bottom and no top-right status panel remains. At both 1280 x 720 and 1920 x 1080, confirm text is large, panels do not crop it, and words never turn white on hover, active, focus, or selection.
16. For each neighbor, close the introduction, discover their linked Petalpal, and close the linked memory. Confirm the short sentences are clear to a young reader and neither step counts as a final memory.
17. Find all five Petalpals, then close all four final neighbor stories. Confirm the final letter does not open early, appears after the fourth final story closes, names the lifelong first friend, and offers **Continue**, **End Game**, and **Restart**.
18. Choose **Continue** and confirm **Read Marianna's Letter** appears at the top right and reopens the same three ending choices.
19. Confirm the house sign follows the confirmed player name and ends in **HOME**.
20. The final check confirmed that `Assets/Audio/JuneSongbirds.ogg` imports, is assigned, and loops continuously at low volume through menus and gameplay. Repeat this already-passed check during classroom testing if audio output is available.

## Balance decisions

- Starting coins: 40.
- Starting corn seeds: 8, enough to demonstrate the first complete six-plant sequence.
- Growth: three progress steps across five-second days.
- Petalpal rule: five ordinary harvests; the sixth planted crop is reserved as the companion.
- Seed unlocks: 0, 1, 2, 3, and 4 total crop sales.
- Farm plots: 18, arranged symmetrically for readable batch planting.
- Bonds: the first harvested Petalpal stays with the player for life; the remaining four are assigned once each to the active neighbors.
- Completion: five Petalpals discovered and four unlocked final stories closed.

The one-hundred-crop idea remains a future data-driven expansion. Adding it to the graded runtime would contradict the instructor's short-session recommendation, so the current build proves the reusable format with five complete crops instead.

## Final verification status

The checked-in Parts 2/3 and final gameplay reports document passing automated checks, including the imported, assigned, looping ambience. `Screenshots/Gameplay` contains ten latest standalone captures: seven at 1280 x 720 and three at 1920 x 1080. The same Windows session completed a keyboard smoke with zero runtime log issues. `Screenshots/Pixilart` contains ten 1574 x 824 account/editor captures covering the autosave list and major final art sheets. The earlier five `Docs` captures remain the source images for Final 04, but the ten-image gameplay set is the latest standalone evidence. These records do not claim a separate full 1920 x 1080 manual playthrough; they document three specific 1080p captures plus the automated and keyboard-smoke facts.
