# Audio Credit, Conversion, and Verification Status

## Downloaded ambience

- Title: **June Songbirds**
- Source: Google Actions Sound Library
- Type/category: sound effect, Animals
- Local Unity path: `Assets/Audio/JuneSongbirds.ogg`
- Direct source file: https://actions.google.com/sounds/v1/animals/june_songbirds.ogg
- Official catalog: https://developers.google.com/assistant/tools/sound-library/animals
- License: Creative Commons Attribution 4.0 International (**CC BY 4.0**)
- License text: https://creativecommons.org/licenses/by/4.0/
- Accessed and downloaded: August 7, 2026
- Duration: approximately 2:34
- Original download format: Ogg Opus
- Unity project format: high-quality Ogg Vorbis

## Attribution

“June Songbirds” from the Google Actions Sound Library, licensed under CC BY 4.0.

## Conversion and verification status

The original official Ogg Opus source was backed up outside the project before conversion. Unity 2022 rejected that Opus stream, so it was converted to high-quality Ogg Vorbis while retaining the project path `Assets/Audio/JuneSongbirds.ogg`. Unity successfully imported the converted file and generated `Assets/Audio/JuneSongbirds.ogg.meta`; the farm scene assigns the clip to the ambience player.

The Parts 2/3 and final gameplay verifiers both pass the audio check and confirm that the clip is assigned and configured to loop through menus and gameplay. The rebuilt Windows standalone completed a keyboard smoke and ten-image gameplay capture session with **0 runtime log issues**. Continuous low-volume playback and looping are therefore recorded as verified in the final build.
