# Part 4 Completion Checklist

## Story and Townsfolk

- [x] Opening story explains that Grandmother Marianna has passed away and left Willowroot Homestead to the player.
- [x] Four short, readable story pages introduce the farm tools, PetalDex, five crops, and five-harvest goal.
- [x] Four townsfolk are placed beside the village shop: Maeve, Jun, Lila, and Bram.
- [x] Each townsperson has an original 16 x 16 Pixilart sprite, name, role, and distinct color silhouette.
- [x] Townsfolk gently bob so the village feels alive.
- [x] A nearby prompt clearly says to press `F` to talk.
- [x] Each neighbor has a first greeting and four progress-based dialogue updates.
- [x] Dialogue changes after five total harvests and after one, three, and five Petalpals are found.
- [x] Townsfolk reveal memories of Marianna and information about seeds, Petalpals, buildings, and village food.

## Testing and Scope

- [x] Part 4 scene verifier checks the story, four townsfolk, art, dialogue tiers, test notes, and crop data template.
- [x] Parts 1 through 3 verifiers still pass after the Part 4 additions.
- [x] The Windows build compiles and launches from the generated farm scene.
- [x] The opening story is captured from the running Windows build for visual review.
- [x] The complete manual test route is documented in `Docs/TestingAndBalance.md`.
- [x] The reusable crop data-table format is documented in `Docs/FutureCropDataTemplate.csv`.
- [x] The graded build remains at five crops and five Petalpals, following Professor Brown's scope feedback.
- [x] Five-second days and a five-harvest threshold keep the main loop demonstrable within ten minutes.
- [x] One hundred crops are identified as future expansion, not an unfinished requirement in the course build.

Part 4 milestone: **complete and testable**. The farm now includes an inheritance story, four responsive neighbors, milestone dialogue, the full five-crop farming and Petalpal loop, and a documented testing plan.
