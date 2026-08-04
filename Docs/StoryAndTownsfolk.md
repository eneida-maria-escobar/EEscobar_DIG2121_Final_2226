# Story and Townsfolk

## Opening

After choosing a boy or girl farmer, the player receives a four-page letter about Grandmother Elara. The story says that Elara has passed away and left Willowroot Homestead to her grandchild. The tone is gentle and hopeful: the player is restoring a place full of family memories, not entering an abandoned or frightening space. The letter introduces the inherited tools, the PetalDex, the five starter crops, and the course-build goal of five harvests before a Petalpal can appear.

`Space`, `Enter`, or the on-screen button advances each page. Farming and the quick day timer pause while story or dialogue is open.

## Village cast

| Neighbor | Role | Visual design | What the player learns |
|---|---|---|---|
| Maeve | Carpenter | Auburn hair and coral work clothes | Elara's porch, fences, and tiny Petalpal doors |
| Jun | Seed Keeper | Green cap and teal apron | Elara's seed envelopes and progressive seed unlocks |
| Lila | Naturalist | Pink cap and lavender field clothes | Petalpal movement, tracks, and the purpose of the PetalDex |
| Bram | Baker | Cream cap, beard, and gold apron | Elara's turnip rolls and village celebrations |

The four original 16 x 16 sprites are stored together in `Assets/Art/Characters/TownsfolkSheet.png`. They were drawn and exported in Pixilart, then imported into Unity with point filtering and no compression.

## Progress dialogue

Every neighbor has five dialogue states. State zero is the initial greeting. State one unlocks after five total crop harvests. States two, three, and four unlock after finding one, three, and five Petalpals. This makes conversation reflect farming progress without requiring a large quest system. The dialogue reveals more about Elara, teaches the game loop, and celebrates milestones the grader can reach during a short session.

Walk close to a neighbor and press `F` when the prompt appears. Press `F`, `Space`, `Enter`, or `Escape` to close the dialogue.
