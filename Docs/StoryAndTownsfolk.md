# Story and Townsfolk

## Opening

After choosing Kevin or Eneida, the player may keep the default name or enter one custom name. Confirmation locks that name for the rest of the session. Farmer choice, name entry, and story appear on an opaque light-brown background so the farm is not visible behind the setup screens.

The player then receives one large letter from Grandmother Marianna. It gently explains that she has passed away and left Willowroot Homestead to her grandchild. The same letter introduces the inherited tools, PetalDex, five ordinary harvests, the special sixth planted crop, and the promise that the first Petalpal will choose the player as a lifelong friend. Marianna also says that Rowan, Maeve, Jun, and the garden courier are eagerly waiting to talk. The complete closing and signature fit on this one page above a clearly labeled **Begin the farm** button. Farming and the day timer pause while a letter or conversation is open. After the name is confirmed, the cottage sign changes to the uppercase player name followed by **HOME**.

## Village cast

| Neighbor | Role | Story connection | Visual direction |
|---|---|---|---|
| Rowan | Willowroot Market owner and retired orchardist | Marianna's former sweetheart; one of the four remaining Petalpals helps him understand that young love can become a kind lifelong friendship | Layered silver swept hair, bright eyes, brows, cheeks, pine coat, flower, and cane |
| Maeve | Village carpenter | Marianna's lifelong childhood friend; her unique Petalpal recalls the cozy places they made and their promise to care for anyone who needed a home | Dark skin, layered braid, expressive face, sage kerchief, clay work clothes, and oat apron |
| Jun | Apprentice farmer | A student Marianna mentored with patience; his unique Petalpal carries her lesson to keep trying and follow the work he loves | Warm skin, layered hair beneath a pine cap, bright face, moss work clothes, scarf, and seed notebook |
| Theo | Garden courier | A lightly flirty potential friend who appears for Eneida; his unique Petalpal gives him courage to begin a new friendship | Tousled dirty-blonde hair, muted-denim jacket, cream shirt, and flower pin |
| Nora | Garden courier | A lightly flirty potential friend who appears for Kevin; her unique Petalpal gives her courage to begin a new friendship | Long walnut waves, sage coat, muted-denim ribbon, and cream accents |

The 720 x 48 source sheet is `Assets/Art/Characters/TownsfolkSheet.png`. It holds three 48 x 48 animation frames for each of five people: idle, breathe, and blink/wave. Four neighbors are active in a playthrough. A pixel-identical 240 x 144 board at `Assets/Art/Characters/TownsfolkPixilartBoard.png` rearranges the five people across and three poses vertically. It is ready locally, but Pixilart did not accept its upload while the **EneidaMariaEsc** account had six earlier submissions pending approval, so it is not saved online. The cute-face pass uses softly tapered faces, small dark highlighted eyes, brows, blush, tiny smiles and noses, three- or four-shade hair, short limbs, and role props. Every active neighbor animates, has a solid collider, and cannot be walked through.

The buildings are positioned around `y = 6.7`; the neighbors are around `y = 4.9`, above the crops. Rowan stands closest to Willowroot Market because he owns it. The market world sign says **Willowroot Market** and contains no `SEED` label.

## Three-part story sequence

The story uses short sentences and familiar words so a seven-year-old can understand the relationships. Each active neighbor follows the same clear order without skipping ahead:

1. **Introduction:** the neighbor explains their work and connection to Marianna. Rowan identifies himself as Willowroot Market's owner and Marianna's former sweetheart; Maeve describes their lifelong friendship; Jun explains Marianna's patient mentorship; Theo or Nora begins a warm, lightly flirty friendship with the player.
2. **Linked Petalpal memory:** the first Petalpal harvested is reserved for the player and never reassigned. In crop-list order, the four remaining Petalpals are assigned once each to Rowan, Maeve, Jun, and Theo or Nora. Each neighbor's dialogue inserts that Petalpal's name into a simple memory, so every species has exactly one bonded character and the mapping remains valid no matter which species the player discovers first.
3. **Final story:** after all five Petalpals are found, each neighbor offers a final reflection about love, friendship, family, or passion. The story counts only when its dialogue panel is closed.

Walk within interaction range and press `F` or click the visible talk prompt. Press `F`, `Space`, `Enter`, `Escape`, or the close button to finish the conversation. Closing an introduction or linked memory does not advance final completion. Closing each unlocked final story advances **Final Memories** exactly once.

## Final legacy letter

When the player has discovered all five Petalpals and closed all four active neighbors' final stories, Marianna's final letter appears. It names the first Petalpal, says that this little friend made the farm feel like home, and promises that the player will love and care for it for life like a family's oldest and dearest pet. The letter also names the four dynamically linked Petalpals and explains how they helped Rowan, Maeve, Jun, and Theo or Nora. Marianna celebrates a home filled with family, friendship, love, and meaningful work. Three clear choices follow: **Continue** returns to free play, **End Game** closes the session, and **Restart** begins the game again. After **Continue**, a top-right **Read Marianna's Letter** button reopens this same letter and its choices.
