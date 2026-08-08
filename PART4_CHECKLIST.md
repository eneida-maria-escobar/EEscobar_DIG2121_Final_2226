# Part 4 Completion Checklist

## Story and townsfolk

- [x] Opening story explains that Grandmother Marianna has passed away and left Willowroot Homestead to the player.
- [x] A single large, readable letter contains the complete inheritance story, essential instructions, five-harvest goal, lifelong first-friend promise, and **Begin the farm** choice without cropping its closing lines.
- [x] Marianna's opening says Rowan, Maeve, Jun, and the garden courier are eagerly waiting to talk to the farmer.
- [x] Farmer choice, name entry, and letter screens use an opaque light-brown background instead of showing the farm beneath them.
- [x] Four neighbors are placed around `y = 4.9`, above the crop rows and below the buildings at `y = 6.7`: Rowan, Maeve, Jun, and gender-responsive Theo or Nora.
- [x] The 720 x 48 five-neighbor source sheet contains three detailed 48 x 48 frames per person: idle, breathe, and blink/wave.
- [x] A pixel-identical 240 x 144 townsfolk board arranges five characters across and three poses vertically; **Townsfolk48** and the complete **PetalpalsAllFinalSprites** archive are independently visible named editor autosaves, not additional gallery submissions while six earlier uploads await approval.
- [x] Every active neighbor animates between those cute earth-tone frames, has a solid collider, and cannot be walked through.
- [x] A nearby on-screen `F` prompt can open a conversation.
- [x] Each neighbor follows a three-part story arc written in short, warm language a seven-year-old can understand: introduction, a memory linked to one specific Petalpal, and a final heartwarming closing story.
- [x] Rowan owns Willowroot Market and remembers being Marianna's former sweetheart; Maeve recalls their lifelong friendship; Jun describes Marianna's farming mentorship; Theo or Nora develops a lightly flirty friendship with the player.
- [x] The first Petalpal harvested bonds permanently with the player as a lifelong first friend; the four remaining Petalpals each link to exactly one active neighbor.
- [x] An introduction never counts as completion, and a linked Petalpal memory never counts as completion.
- [x] A neighbor counts toward the ending only after all five Petalpals are found and that neighbor's final story panel is closed.

## Completion and testing

- [x] After all five Petalpals are found and all four final stories have been closed, a final Marianna letter celebrates the player for continuing her legacy.
- [x] The final letter offers **Continue**, **End Game**, and **Restart**.
- [x] Choosing **Continue** adds a top-right **Read Marianna's Letter** button that reopens the same Continue/End/Restart letter.
- [x] Story body text is 24 px at 720p and 27 px at 1080p; buttons and headings scale too and retain dark text in normal, hover, active, focused, and selected states.
- [x] Part 4 verification checks the one-page opening, permanent name, four story roles, `F` interaction, final letter, test notes, and crop data template.
- [x] The reusable crop data-table format remains documented in `Docs/FutureCropDataTemplate.csv`.
- [x] The graded build remains at five crops and five Petalpals, following Professor Brown's scope feedback.
- [x] Five-second days and a five-harvest goal keep the main loop demonstrable within ten minutes.
- [x] One hundred crops remain a future expansion, not an unfinished requirement in the course build.

Part 4 milestone target: **complete and testable after final Unity play verification**. The farm includes an inheritance story, four connected three-part neighbor arcs, the full five-crop loop, a Petalpal ending, and documented tests.
