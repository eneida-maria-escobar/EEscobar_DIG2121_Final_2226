# Story and Townsfolk

## Opening

After choosing Kevin or Eneida, the player can keep the default name or type one custom name and confirm it permanently for the session. The player then receives a four-page letter about Grandmother Marianna. The story says that Marianna has passed away and left Willowroot Homestead to her grandchild. The tone is gentle and hopeful: the player is restoring a place full of family memories, not entering an abandoned or frightening space. The letter introduces the inherited tools, the PetalDex, the five starter crops, and the course-build goal of five harvests before a Petalpal can appear.

`Space`, `Enter`, or the on-screen button advances each page. Farming and the quick day timer pause while story or dialogue is open.

## Village cast

| Neighbor | Role | Visual design | What the player learns |
|---|---|---|---|
| Maeve | Carpenter | Walnut hair and clay work clothes | Marianna's porch, fences, and tiny Petalpal doors |
| Jun | Seed Keeper | Pine cap and moss apron | Marianna's seed envelopes and progressive seed unlocks |
| Lila | Naturalist | Walnut hair and muted-denim field clothes | Petalpal movement, tracks, and the purpose of the PetalDex |
| Bram | Baker | Warm-white cap, slate trim, beard, and clay apron | Marianna's turnip rolls and village celebrations |

The four original 24 x 24 sprites are stored together in `Assets/Art/Characters/TownsfolkSheet.png`. The higher-resolution character pass adds expressive faces, hair highlights, layered clothing, hands, belts, and role props. They were drawn and exported in Pixilart, then imported into Unity with point filtering and no compression.

## Progress dialogue

Every neighbor has five dialogue states. State zero is the initial greeting. State one unlocks after five total crop harvests. States two, three, and four unlock after finding one, three, and five Petalpals. This makes conversation reflect farming progress without requiring a large quest system. The dialogue reveals more about Marianna, teaches the game loop, and celebrates milestones the grader can reach during a short session.

Walk close to a neighbor and press `F` when the prompt appears. Press `F`, `Space`, `Enter`, or `Escape` to close the dialogue.
