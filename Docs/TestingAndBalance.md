# Testing and Balance Record

## Course-build target

Professor Darius Brown advised that one hundred crops and a fifty-harvest Petalpal threshold would require too many hours to develop and grade. The test target is therefore one complete, understandable loop with five crops, five Petalpals, five-second days, and a five-harvest threshold. The goal is for a new player to demonstrate farming, selling, unlocking, and a Petalpal discovery within ten minutes.

## Verification performed

- Unity regenerates `FarmScene.unity` from the editor bootstrap without missing references.
- The Part 1 verifier checks the 2D farm, Tilemaps, collision, player, camera, and movement foundation.
- The Parts 2 and 3 verifier checks the boy/girl walk cycles, 15 plots, five crop data assets, growth art, economy, counters, five Petalpals, wiggle, roaming behavior, and PetalDex.
- The Part 4 verifier checks the four-page inheritance story, four townsfolk, Pixilart sprite sheet, five dialogue tiers, scope settings, and documentation.
- The Windows player is built from `Assets/Scenes/FarmScene.unity` and launched to capture the actual opening interface.

## Manual classroom test route

1. Choose either farmer and read four short story pages.
2. Walk with WASD and confirm the camera follows and fences block leaving the farm.
3. Approach Maeve, Jun, Lila, or Bram and press `F` for the first greeting.
4. Till a plot with `1` + `E`, plant with `2` + `E`, and water with `3` + `E`.
5. Confirm that three five-second days advance a watered crop through its four visual stages.
6. Harvest with `E`, open inventory with `I`, and confirm the produce and lifetime counter increased.
7. Open the shop with `B`, sell produce, buy seeds, and confirm seed types unlock after one through four total sales.
8. Harvest five of one crop, grow one more, and confirm the mature Petalpal wiggles.
9. Harvest the Petalpal, open the PetalDex with `Tab`, and confirm its page appears and the creature roams the farm.
10. Return to each neighbor after five harvests and after Petalpal milestones to confirm the dialogue changes.

## Balance decisions

- Starting coins: 40, enough to learn the shop without waiting.
- Starting corn seeds: 8, enough to reach the first Petalpal threshold.
- Growth: three stages of progress across five-second days.
- Petalpal threshold: 5 normal harvests; the next mature crop becomes the friend.
- Seed unlocks: 0, 1, 2, 3, and 4 total crop sales.
- Farm plots: 15, allowing several crops to grow at once while remaining readable.

The one-hundred-crop idea remains a future data-driven expansion. Adding it to the graded runtime would contradict the instructor's short-session recommendation, so the current build proves the reusable data format with the five complete crops instead.
