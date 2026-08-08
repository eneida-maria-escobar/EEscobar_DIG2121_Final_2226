using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Petalpals.EditorTools
{
    /// <summary>
    /// Creates the final Willowroot Earth pixel-art package entirely inside Unity.
    /// The generated PNG files are intentionally small, crisp, and ready to import
    /// into Pixilart as individual canvases for the student's artwork archive.
    /// </summary>
    public static class FinalArtGenerator
    {
        private static readonly Color32 Transparent = new Color32(0, 0, 0, 0);
        private static readonly Color32 Bark = Hex("#2D2925");
        private static readonly Color32 Walnut = Hex("#5A4136");
        private static readonly Color32 Clay = Hex("#8A5F47");
        private static readonly Color32 Rust = Hex("#9A6A52");
        private static readonly Color32 Moss = Hex("#63704A");
        private static readonly Color32 Pine = Hex("#3F5545");
        private static readonly Color32 Sage = Hex("#89977B");
        private static readonly Color32 Denim = Hex("#526A78");
        private static readonly Color32 Slate = Hex("#6E7B80");
        private static readonly Color32 Stone = Hex("#9AA09B");
        private static readonly Color32 Oat = Hex("#D7C9A5");
        private static readonly Color32 Cream = Hex("#EEE9DA");
        private static readonly Color32 Paper = Hex("#DCCCA8");
        private static readonly Color32 PaperLight = Hex("#F2E8D2");
        private static readonly Color32 Water = Hex("#76909A");
        private static readonly Color32 SkinFair = Hex("#E5BD99");
        private static readonly Color32 SkinPale = Hex("#F2DCC7");
        private static readonly Color32 SkinDeep = Hex("#8D674F");
        private static readonly Color32 SkinWarm = Hex("#C99B75");
        private static readonly Color32 SkinFairLight = Hex("#F3D5B5");
        private static readonly Color32 SkinFairShadow = Hex("#C88D68");
        private static readonly Color32 SkinPaleLight = Hex("#FFF3E5");
        private static readonly Color32 SkinPaleShadow = Hex("#D8AF8D");
        private static readonly Color32 Blonde = Hex("#9F824A");
        private static readonly Color32 BlondeLight = Hex("#C2A466");
        private static readonly Color32 BlondeDark = Hex("#705633");

        private enum Facing
        {
            Down,
            Up,
            Side
        }

        private static readonly Dictionary<char, string> TinyFont = new Dictionary<char, string>
        {
            { 'A', "010101111101101" }, { 'B', "110101110101110" },
            { 'C', "011100100100011" }, { 'D', "110101101101110" },
            { 'E', "111100110100111" }, { 'F', "111100110100100" },
            { 'G', "011100101101011" }, { 'H', "101101111101101" },
            { 'I', "111010010010111" }, { 'J', "001001001101010" },
            { 'K', "101101110101101" }, { 'L', "100100100100111" },
            { 'M', "101111111101101" }, { 'N', "101111111111101" },
            { 'O', "010101101101010" }, { 'P', "110101110100100" },
            { 'Q', "010101101111011" }, { 'R', "110101110101101" },
            { 'S', "011100010001110" }, { 'T', "111010010010010" },
            { 'U', "101101101101111" }, { 'V', "101101101101010" },
            { 'W', "101101111111101" }, { 'X', "101101010101101" },
            { 'Y', "101101010010010" }, { 'Z', "111001010100111" },
            { '0', "111101101101111" }, { '1', "010110010010111" },
            { '2', "110001010100111" }, { '3', "110001010001110" },
            { '4', "101101111001001" }, { '5', "111100110001110" },
            { '6', "011100110101010" }, { '7', "111001010010010" },
            { '8', "010101010101010" }, { '9', "010101011001110" },
            { '-', "000000111000000" }, { ' ', "000000000000000" }
        };

        [MenuItem("Petalpals/Generate Final Pixel Art")]
        public static void GenerateAll()
        {
            Texture2D grass = MakeGrassTile();
            Texture2D soil = MakeSoilTile();
            Texture2D path = MakePathTile();
            Texture2D fence = MakeFenceTile();
            Texture2D environment = MakeEnvironmentSheet(grass, soil, path, fence);
            Texture2D house = MakeFarmerHouse();
            Texture2D shop = MakeVillageShop();
            Texture2D townsfolk = MakeTownsfolkSheet();
            Texture2D townsfolkPixilartBoard = MakeTownsfolkPixilartBoard(townsfolk);
            Texture2D farmers = MakeFarmerOptions();
            Texture2D petalpals = MakePetalpalSheet();
            Texture2D crops = LoadExistingPng("Assets/Art/Crops/PetalpalsStarterCrops.png");

            WritePng(grass, "Assets/Art/Environment/grass_tile.png");
            WritePng(soil, "Assets/Art/Environment/soil_tile.png");
            WritePng(path, "Assets/Art/Environment/path_tile.png");
            WritePng(fence, "Assets/Art/Environment/fence_tile.png");
            WritePng(environment, "Assets/Art/Environment/WillowrootFarmTileset.png");
            WritePng(house, "Assets/Art/Buildings/farmer_house.png");
            WritePng(shop, "Assets/Art/Buildings/village_shop.png");
            WritePng(townsfolk, "Assets/Art/Characters/TownsfolkSheet.png");
            WritePng(townsfolkPixilartBoard, "Assets/Art/Characters/TownsfolkPixilartBoard.png");
            WritePng(farmers, "Assets/Art/Characters/FarmerOptions.png");
            WritePng(petalpals, "Assets/Art/Characters/PetalpalsAnimalSheet.png");

            Texture2D archive = MakeArchive(farmers, crops, petalpals, townsfolk, environment, house, shop);
            WritePng(archive, "Assets/Art/Concept/FinalPixilartImportArchive.png");

            Destroy(grass, soil, path, fence, environment, house, shop, townsfolk, townsfolkPixilartBoard, farmers, petalpals, crops, archive);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[PETALPALS] Final Unity-made pixel art generated. The PNG sheets are ready for Pixilart import.");
        }

        [MenuItem("Petalpals/Generate Townsfolk Pixilart Board")]
        public static void GenerateTownsfolkPixilartBoard()
        {
            Texture2D runtimeSheet = LoadExistingPng("Assets/Art/Characters/TownsfolkSheet.png");
            if (runtimeSheet == null || runtimeSheet.width != 720 || runtimeSheet.height != 48)
            {
                Destroy(runtimeSheet);
                throw new InvalidOperationException("The 720 x 48 runtime townsfolk sheet is required before making the Pixilart board.");
            }

            Texture2D board = MakeTownsfolkPixilartBoard(runtimeSheet);
            WritePng(board, "Assets/Art/Characters/TownsfolkPixilartBoard.png");
            Destroy(runtimeSheet, board);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[PETALPALS] Townsfolk Pixilart board generated at 240 x 144 without changing the runtime sheet.");
        }

        private static Texture2D MakeGrassTile()
        {
            // A calm, solid field keeps the farm readable and removes the
            // repeated confetti-like dots that appeared when this tile filled
            // the entire map.
            return NewTexture(16, 16, Moss);
        }

        private static Texture2D MakeSoilTile()
        {
            Texture2D texture = NewTexture(16, 16, Walnut);
            for (int y = 3; y <= 13; y += 5)
            {
                Block(texture, 1, y, 14, 1, Clay);
            }
            return texture;
        }

        private static Texture2D MakePathTile()
        {
            Texture2D texture = NewTexture(16, 16, Oat);
            Block(texture, 0, 0, 16, 1, Cream);
            Block(texture, 0, 7, 16, 1, Rust);
            Block(texture, 0, 8, 16, 1, PaperLight);
            Block(texture, 0, 15, 16, 1, Walnut);
            return texture;
        }

        private static Texture2D MakeFenceTile()
        {
            Texture2D texture = NewTexture(16, 16, Transparent);
            Block(texture, 2, 1, 5, 15, Bark);
            Block(texture, 3, 0, 3, 15, Clay);
            Block(texture, 4, 1, 1, 12, Oat);
            Block(texture, 10, 1, 5, 15, Bark);
            Block(texture, 11, 0, 3, 15, Clay);
            Block(texture, 12, 1, 1, 12, Oat);
            Block(texture, 0, 5, 16, 4, Bark);
            Block(texture, 0, 6, 16, 2, Rust);
            Block(texture, 0, 11, 16, 4, Bark);
            Block(texture, 0, 12, 16, 2, Rust);
            return texture;
        }

        private static Texture2D MakeEnvironmentSheet(Texture2D grass, Texture2D soil, Texture2D path, Texture2D fence)
        {
            Texture2D sheet = NewTexture(64, 16, Transparent);
            Blit(grass, sheet, 0, 0, 1, false);
            Blit(soil, sheet, 16, 0, 1, false);
            Blit(path, sheet, 32, 0, 1, false);
            Blit(fence, sheet, 48, 0, 1, false);
            return sheet;
        }

        private static Texture2D MakeFarmerHouse()
        {
            Texture2D texture = NewTexture(64, 64, Transparent);

            // Soft ground shadow and stone footing.
            Block(texture, 6, 58, 52, 4, Bark);
            Block(texture, 9, 56, 46, 4, Stone);
            for (int x = 10; x < 55; x += 7)
            {
                Pixel(texture, x, 57, Slate);
            }

            // Warm plaster body with timber framing.
            Block(texture, 8, 27, 48, 31, Bark);
            Block(texture, 10, 29, 44, 27, Oat);
            Block(texture, 12, 31, 40, 23, Cream);
            Block(texture, 10, 42, 44, 3, Walnut);
            Block(texture, 17, 29, 3, 27, Walnut);
            Block(texture, 44, 29, 3, 27, Walnut);

            // Slate roof with a mossy edge and irregular hand-laid shingles.
            for (int row = 0; row < 23; row++)
            {
                int half = 5 + row;
                Block(texture, 32 - half, 4 + row, half * 2 + 1, 1, Bark);
            }
            for (int row = 0; row < 19; row++)
            {
                int half = 4 + row;
                Block(texture, 32 - half, 6 + row, half * 2 + 1, 1, Slate);
                if (row % 4 == 2)
                {
                    for (int x = 32 - half + 2; x < 32 + half; x += 6)
                    {
                        Pixel(texture, x, 6 + row, Stone);
                    }
                }
            }
            Block(texture, 6, 26, 52, 4, Bark);
            Block(texture, 8, 26, 48, 2, Pine);
            Pixel(texture, 12, 25, Moss);
            Pixel(texture, 49, 25, Sage);

            // Chimney, door, windows, curtains, and flowers.
            Block(texture, 45, 8, 8, 16, Bark);
            Block(texture, 47, 9, 5, 14, Clay);
            Block(texture, 46, 8, 7, 3, Rust);

            Block(texture, 25, 39, 15, 19, Bark);
            Block(texture, 27, 41, 11, 17, Walnut);
            Block(texture, 29, 43, 7, 8, Clay);
            Pixel(texture, 36, 50, Oat);
            Block(texture, 11, 35, 12, 12, Bark);
            Block(texture, 13, 37, 8, 8, Water);
            Block(texture, 16, 37, 1, 8, Cream);
            Block(texture, 13, 40, 8, 1, Cream);
            Block(texture, 42, 35, 12, 12, Bark);
            Block(texture, 44, 37, 8, 8, Water);
            Block(texture, 47, 37, 1, 8, Cream);
            Block(texture, 44, 40, 8, 1, Cream);
            Block(texture, 11, 47, 12, 3, Walnut);
            Block(texture, 42, 47, 12, 3, Walnut);
            Pixel(texture, 13, 46, Sage);
            Pixel(texture, 17, 45, Rust);
            Pixel(texture, 21, 46, Moss);
            Pixel(texture, 44, 45, Oat);
            Pixel(texture, 48, 46, Sage);
            Pixel(texture, 52, 45, Rust);
            Block(texture, 22, 58, 21, 3, Paper);
            return texture;
        }

        private static Texture2D MakeVillageShop()
        {
            Texture2D texture = NewTexture(64, 64, Transparent);
            Block(texture, 5, 58, 54, 4, Bark);
            Block(texture, 7, 30, 50, 29, Bark);
            Block(texture, 9, 32, 46, 25, Clay);
            Block(texture, 11, 34, 42, 21, PaperLight);
            Block(texture, 11, 46, 42, 3, Walnut);

            // Deep green roof with a seed-sprout ridge.
            for (int row = 0; row < 20; row++)
            {
                int half = 8 + row;
                Block(texture, 32 - half, 5 + row, half * 2 + 1, 1, Bark);
            }
            for (int row = 0; row < 16; row++)
            {
                int half = 7 + row;
                Block(texture, 32 - half, 7 + row, half * 2 + 1, 1, Pine);
                if (row % 4 == 1)
                {
                    for (int x = 32 - half + 2; x < 32 + half; x += 7)
                    {
                        Pixel(texture, x, 7 + row, Moss);
                    }
                }
            }
            Block(texture, 3, 25, 58, 6, Bark);
            Block(texture, 5, 26, 54, 3, Moss);
            for (int x = 6; x < 59; x += 8)
            {
                Block(texture, x, 29, 4, 5, x % 16 == 6 ? Oat : Rust);
            }

            // Hanging shop sign. The sprout-and-seed emblem reads clearly at
            // native resolution without relying on tiny lettering.
            Block(texture, 21, 17, 22, 11, Bark);
            Block(texture, 23, 19, 18, 7, Oat);
            Oval(texture, 32, 23, 4, 2, Walnut);
            Block(texture, 31, 19, 2, 4, Pine);
            Pixel(texture, 29, 19, Moss);
            Pixel(texture, 30, 20, Sage);
            Pixel(texture, 34, 19, Moss);
            Pixel(texture, 33, 20, Sage);
            Pixel(texture, 31, 24, Cream);
            Pixel(texture, 33, 24, Cream);

            // Door, display window, seed sacks, and little produce crates.
            Block(texture, 11, 39, 14, 20, Bark);
            Block(texture, 13, 41, 10, 18, Pine);
            Block(texture, 15, 43, 6, 7, Water);
            Pixel(texture, 21, 52, Oat);
            Block(texture, 30, 37, 23, 15, Bark);
            Block(texture, 32, 39, 19, 11, Water);
            Block(texture, 41, 39, 2, 11, Cream);
            Block(texture, 32, 44, 19, 2, Cream);
            Block(texture, 29, 52, 25, 5, Walnut);
            Block(texture, 31, 53, 6, 4, Moss);
            Block(texture, 39, 53, 6, 4, Clay);
            Block(texture, 47, 53, 5, 4, Oat);
            Oval(texture, 4, 48, 4, 7, Bark);
            Oval(texture, 4, 48, 3, 6, Oat);
            Pixel(texture, 4, 46, Walnut);
            Pixel(texture, 5, 44, Moss);
            return texture;
        }

        private static Texture2D MakeTownsfolkSheet()
        {
            // Five people, three 48x48 animation frames each:
            // idle, breathing pose, and blink/wave pose.
            Texture2D texture = NewTexture(720, 48, Transparent);
            string[] people = { "ROWAN", "MAEVE", "JUN", "THEO", "NORA" };
            for (int person = 0; person < people.Length; person++)
            {
                for (int frame = 0; frame < 3; frame++)
                {
                    DrawTownsperson48(texture, (person * 3 + frame) * 48, people[person], frame);
                }
            }
            return texture;
        }

        private static Texture2D MakeTownsfolkPixilartBoard(Texture2D runtimeSheet)
        {
            // Pixilart can reject very wide images. Rearrange the exact runtime
            // pixels into five character columns and three animation rows:
            // idle, breathe, and blink/wave. No pixels are redrawn or rescaled.
            const int cellSize = 48;
            const int people = 5;
            const int frames = 3;
            Texture2D board = NewTexture(people * cellSize, frames * cellSize, Transparent);
            for (int person = 0; person < people; person++)
            {
                for (int frame = 0; frame < frames; frame++)
                {
                    int sourceX = (person * frames + frame) * cellSize;
                    int destinationX = person * cellSize;
                    int destinationY = frame * cellSize;
                    for (int y = 0; y < cellSize; y++)
                    {
                        for (int x = 0; x < cellSize; x++)
                        {
                            Pixel(board, destinationX + x, destinationY + y, ReadPixel(runtimeSheet, sourceX + x, y));
                        }
                    }
                }
            }
            return board;
        }

        private static void DrawTownsperson48(Texture2D texture, int ox, string name, int frame)
        {
            bool rowan = name == "ROWAN";
            bool maeve = name == "MAEVE";
            bool jun = name == "JUN";
            bool theo = name == "THEO";
            bool nora = name == "NORA";

            Color32 skin = maeve ? Hex("#9A6C52") : jun ? Hex("#C99572") : theo ? SkinPale : Hex("#E5BD99");
            Color32 skinLight = maeve ? Hex("#B98564") : jun ? Hex("#E0B18B") : theo ? SkinPaleLight : Hex("#F3D5B5");
            Color32 skinShadow = maeve ? Hex("#744B3B") : jun ? Hex("#A66F51") : theo ? SkinPaleShadow : Hex("#C98E6C");
            Color32 blush = maeve ? Hex("#B87967") : jun ? Hex("#C98272") : Hex("#D99A89");
            Color32 hairDark = rowan ? Hex("#5B6668") : maeve ? Hex("#2F2827") : jun ? Hex("#3B302A") : theo ? Hex("#6B5432") : Hex("#3C2928");
            Color32 hair = rowan ? Hex("#899294") : maeve ? Hex("#4A3933") : jun ? Hex("#5B4739") : theo ? Hex("#9D7E46") : Hex("#5B3D37");
            Color32 hairMid = rowan ? Hex("#B8BDB8") : maeve ? Hex("#694E42") : jun ? Hex("#80604B") : theo ? Hex("#B99A5D") : Hex("#775147");
            Color32 hairLight = rowan ? Cream : maeve ? Hex("#8C6953") : jun ? Hex("#A47B5C") : theo ? Hex("#D2B674") : Hex("#9B6B57");
            Color32 coat = rowan ? Pine : maeve ? Clay : jun ? Moss : theo ? Denim : Sage;
            Color32 coatDark = rowan ? Hex("#2E4035") : maeve ? Hex("#634033") : jun ? Hex("#465238") : theo ? Hex("#3D5563") : Hex("#52614D");
            Color32 accent = rowan ? Oat : maeve ? Sage : jun ? Oat : theo ? Cream : Denim;

            int lift = frame == 1 ? -1 : 0;
            bool blinkWave = frame == 2;

            // Grounding shadow, small boots, and a round/tapered body.
            Block(texture, ox + 13, 45, 22, 2, new Color32(Bark.r, Bark.g, Bark.b, 88));
            Block(texture, ox + 15, 39 + lift, 7, 7, rowan ? Slate : Walnut);
            Block(texture, ox + 27, 39 + lift, 7, 7, rowan ? Slate : Walnut);
            Block(texture, ox + 13, 43, 10, 3, Bark);
            Block(texture, ox + 27, 43, 10, 3, Bark);
            Pixel(texture, ox + 15, 43, Stone);
            Pixel(texture, ox + 34, 43, Stone);
            Oval(texture, ox + 24, 34 + lift, 13, 10, coatDark);
            Oval(texture, ox + 24, 33 + lift, 11, 9, coat);
            Block(texture, ox + 15, 30 + lift, 19, 8, coat);
            Block(texture, ox + 15, 37 + lift, 19, 3, Bark);
            Block(texture, ox + 18, 30 + lift, 13, 3, accent);

            // One relaxed arm and one true wave in the third frame.
            Block(texture, ox + 9, 28 + lift, 5, 11, coatDark);
            Block(texture, ox + 10, 29 + lift, 4, 7, coat);
            Block(texture, ox + 11, 36 + lift, 3, 4, skin);
            if (blinkWave)
            {
                Block(texture, ox + 35, 19 + lift, 5, 15, coatDark);
                Block(texture, ox + 35, 20 + lift, 4, 10, coat);
                Block(texture, ox + 36, 16 + lift, 3, 5, skin);
                Pixel(texture, ox + 35, 16 + lift, skinLight);
                Pixel(texture, ox + 39, 17 + lift, skinShadow);
            }
            else
            {
                Block(texture, ox + 35, 28 + lift, 5, 11, coatDark);
                Block(texture, ox + 35, 29 + lift, 4, 7, coat);
                Block(texture, ox + 35, 36 + lift, 3, 4, skin);
            }

            // Hair mass, then the softly rounded/tapered face.
            Oval(texture, ox + 24, 15 + lift, 14, 14, hairDark);
            if (maeve || nora)
            {
                Block(texture, ox + 8, 13 + lift, 7, 23, hairDark);
                Block(texture, ox + 34, 13 + lift, 7, 23, hairDark);
                Block(texture, ox + 10, 15 + lift, 5, 20, hair);
                Block(texture, ox + 34, 15 + lift, 5, 20, hair);
            }
            DrawTaperedFace(texture, ox + 24, 9 + lift, skin, skinLight, skinShadow);
            Block(texture, ox + 13, 13 + lift, 2, 5, skin);
            Block(texture, ox + 34, 13 + lift, 2, 5, skin);

            // Distinct silhouettes and three-to-four shade hairstyles.
            if (rowan)
            {
                Block(texture, ox + 12, 5 + lift, 24, 6, hairDark);
                Block(texture, ox + 13, 4 + lift, 21, 6, hair);
                Block(texture, ox + 16, 3 + lift, 12, 4, hairMid);
                Block(texture, ox + 13, 9 + lift, 5, 6, hair);
                Block(texture, ox + 28, 6 + lift, 7, 5, hairLight);
                Pixel(texture, ox + 18, 4 + lift, hairLight);
                Block(texture, ox + 18, 26 + lift, 4, 3, Oat);
                Block(texture, ox + 27, 26 + lift, 4, 3, Oat);
                Pixel(texture, ox + 24, 27 + lift, Clay);
                // Market-owner seed packet and walking cane.
                Block(texture, ox + 30, 32 + lift, 5, 6, Paper);
                Pixel(texture, ox + 32, 34 + lift, Moss);
                if (!blinkWave)
                {
                    Block(texture, ox + 41, 31, 2, 15, Walnut);
                    Block(texture, ox + 40, 30, 3, 2, Oat);
                }
            }
            else if (maeve)
            {
                // Soft curls, kerchief, side braid, and carpenter apron.
                Block(texture, ox + 11, 5 + lift, 27, 7, hairDark);
                Block(texture, ox + 13, 3 + lift, 22, 7, hair);
                Block(texture, ox + 16, 2 + lift, 14, 4, Sage);
                Block(texture, ox + 12, 8 + lift, 6, 7, hairMid);
                Block(texture, ox + 31, 7 + lift, 6, 8, hairMid);
                Pixel(texture, ox + 14, 5 + lift, hairLight);
                Pixel(texture, ox + 34, 8 + lift, hairLight);
                Block(texture, ox + 9, 28 + lift, 5, 12, hairMid);
                Block(texture, ox + 8, 36 + lift, 6, 4, hairDark);
                Pixel(texture, ox + 10, 33 + lift, hairLight);
                Block(texture, ox + 18, 32 + lift, 13, 7, Oat);
                Block(texture, ox + 20, 34 + lift, 2, 3, Clay);
                Block(texture, ox + 27, 34 + lift, 2, 3, Slate);
                // Tiny hammer tucked into the apron.
                Block(texture, ox + 31, 33 + lift, 2, 7, Walnut);
                Block(texture, ox + 29, 32 + lift, 6, 2, Slate);
            }
            else if (jun)
            {
                // Tousled hair, pine cap, tiny round glasses, scarf, notebook.
                Block(texture, ox + 11, 5 + lift, 26, 7, hairDark);
                Block(texture, ox + 13, 4 + lift, 22, 7, hair);
                Block(texture, ox + 15, 2 + lift, 18, 5, Pine);
                Block(texture, ox + 31, 5 + lift, 8, 3, Pine);
                Block(texture, ox + 14, 8 + lift, 6, 6, hairMid);
                Pixel(texture, ox + 16, 4 + lift, hairLight);
                Pixel(texture, ox + 33, 8 + lift, hairLight);
                Block(texture, ox + 16, 14 + lift, 7, 6, Slate);
                Block(texture, ox + 27, 14 + lift, 7, 6, Slate);
                Block(texture, ox + 17, 15 + lift, 5, 4, skin);
                Block(texture, ox + 28, 15 + lift, 5, 4, skin);
                Block(texture, ox + 23, 16 + lift, 4, 1, Slate);
                Block(texture, ox + 18, 28 + lift, 13, 3, Oat);
                Block(texture, ox + 34, 31 + lift, 6, 8, PaperLight);
                Pixel(texture, ox + 36, 33 + lift, Pine);
                Pixel(texture, ox + 37, 35 + lift, Clay);
            }
            else if (theo)
            {
                // Fluffy dirty-blond courier hair, scarf, flower, and satchel.
                Block(texture, ox + 12, 5 + lift, 25, 6, hairDark);
                Block(texture, ox + 14, 3 + lift, 22, 7, hair);
                Block(texture, ox + 18, 2 + lift, 8, 4, hairMid);
                Block(texture, ox + 13, 8 + lift, 7, 6, hairMid);
                Block(texture, ox + 29, 5 + lift, 7, 5, hairLight);
                Pixel(texture, ox + 17, 4 + lift, hairLight);
                Pixel(texture, ox + 25, 3 + lift, hairLight);
                Block(texture, ox + 18, 28 + lift, 13, 4, Cream);
                Block(texture, ox + 31, 30 + lift, 3, 10, Walnut);
                Block(texture, ox + 32, 35 + lift, 7, 5, Oat);
                Pixel(texture, ox + 34, 33 + lift, Rust);
                Pixel(texture, ox + 35, 32 + lift, Moss);
            }
            else if (nora)
            {
                // Long chestnut waves, ribbon, letter satchel, and flower pin.
                Block(texture, ox + 11, 5 + lift, 26, 7, hairDark);
                Block(texture, ox + 13, 3 + lift, 22, 7, hair);
                Block(texture, ox + 16, 2 + lift, 13, 4, hairMid);
                Block(texture, ox + 13, 8 + lift, 7, 7, hairMid);
                Block(texture, ox + 30, 6 + lift, 6, 7, hairLight);
                Pixel(texture, ox + 18, 4 + lift, hairLight);
                Block(texture, ox + 29, 3 + lift, 5, 3, Denim);
                Pixel(texture, ox + 34, 3 + lift, Cream);
                Pixel(texture, ox + 35, 4 + lift, Cream);
                Block(texture, ox + 31, 30 + lift, 3, 10, Walnut);
                Block(texture, ox + 32, 35 + lift, 7, 5, Oat);
                Block(texture, ox + 34, 36 + lift, 3, 2, PaperLight);
                Pixel(texture, ox + 18, 31 + lift, Cream);
                Pixel(texture, ox + 19, 30 + lift, Rust);
                Pixel(texture, ox + 19, 32 + lift, Moss);
            }

            DrawTownFaceFeatures48(texture, ox, lift, blinkWave, skinShadow, blush, hairDark, jun);
        }

        private static void DrawTownFaceFeatures48(
            Texture2D texture, int ox, int lift, bool blink, Color32 skinShadow, Color32 blush, Color32 brow, bool glasses)
        {
            if (blink)
            {
                Block(texture, ox + 17, 16 + lift, 3, 1, Bark);
                Block(texture, ox + 29, 16 + lift, 3, 1, Bark);
            }
            else
            {
                // Small 2x3 dark eyes with a single highlight pixel.
                Block(texture, ox + 17, 15 + lift, 2, 3, Bark);
                Block(texture, ox + 30, 15 + lift, 2, 3, Bark);
                Pixel(texture, ox + 17, 15 + lift, Cream);
                Pixel(texture, ox + 30, 15 + lift, Cream);
            }
            if (!glasses)
            {
                Block(texture, ox + 16, 12 + lift, 4, 1, brow);
                Block(texture, ox + 29, 12 + lift, 4, 1, brow);
            }
            Block(texture, ox + 14, 20 + lift, 3, 2, blush);
            Block(texture, ox + 33, 20 + lift, 3, 2, blush);
            Pixel(texture, ox + 24, 19 + lift, skinShadow);
            Pixel(texture, ox + 22, 22 + lift, Bark);
            Pixel(texture, ox + 23, 23 + lift, Bark);
            Block(texture, ox + 24, 23 + lift, 3, 1, Bark);
            Pixel(texture, ox + 27, 22 + lift, Bark);
        }

        private static void DrawTownsperson(Texture2D texture, int ox, string name, int frame)
        {
            Color32 skin = name == "MAEVE" ? SkinDeep : name == "JUN" ? SkinWarm : SkinFair;
            Color32 hair = name == "ROWAN" ? Slate : name == "THEO" ? Blonde : Walnut;
            Color32 hairLight = name == "ROWAN" ? Cream : name == "THEO" ? BlondeLight : Clay;
            Color32 coat = name == "ROWAN" ? Pine : name == "MAEVE" ? Clay : name == "JUN" ? Moss : name == "THEO" ? Denim : Sage;
            Color32 accent = name == "ROWAN" ? Oat : name == "MAEVE" ? Sage : name == "JUN" ? Oat : name == "THEO" ? Cream : Denim;
            Color32 skinLight = name == "MAEVE" ? SkinWarm : name == "JUN" ? SkinFair : SkinFairLight;
            Color32 skinShadow = name == "MAEVE" ? Clay : name == "JUN" ? Rust : SkinFairShadow;

            int lift = frame == 1 ? -1 : 0;
            bool blink = frame == 2;
            bool wave = frame == 2;

            // Soft ground shadow, sturdy little boots, and a rounded outfit.
            Block(texture, ox + 8, 29, 17, 2, new Color32(Bark.r, Bark.g, Bark.b, 110));
            Block(texture, ox + 9, 26, 6, 4, Bark);
            Block(texture, ox + 18, 26, 6, 4, Bark);
            Pixel(texture, ox + 10, 26, Stone);
            Pixel(texture, ox + 22, 26, Stone);
            Block(texture, ox + 10, 24 + lift, 5, 4, Walnut);
            Block(texture, ox + 18, 24 + lift, 5, 4, Walnut);
            Oval(texture, ox + 16, 21 + lift, 8, 6, Bark);
            Block(texture, ox + 9, 17 + lift, 15, 8, coat);
            Block(texture, ox + 11, 18 + lift, 11, 2, accent);
            Pixel(texture, ox + 15, 21 + lift, Oat);
            Pixel(texture, ox + 16, 21 + lift, Oat);

            // Arms really move in the third frame; the lifted hand reads as a wave.
            Block(texture, ox + 6, 18 + lift, 4, 7, Bark);
            Block(texture, ox + 7, 19 + lift, 3, 5, coat);
            if (wave)
            {
                Block(texture, ox + 23, 13 + lift, 4, 9, Bark);
                Block(texture, ox + 23, 14 + lift, 3, 6, coat);
                Block(texture, ox + 24, 11 + lift, 2, 3, skin);
                Pixel(texture, ox + 23, 11 + lift, skinLight);
            }
            else
            {
                Block(texture, ox + 23, 18 + lift, 4, 7, Bark);
                Block(texture, ox + 23, 19 + lift, 3, 5, coat);
                Block(texture, ox + 24, 24 + lift, 2, 2, skin);
            }
            Block(texture, ox + 7, 24 + lift, 2, 2, skin);

            // Large, open chibi face with ears, eye shine, blush, and a smile.
            Oval(texture, ox + 16, 10 + lift, 9, 8, Bark);
            Oval(texture, ox + 16, 11 + lift, 7, 6, skin);
            Block(texture, ox + 8, 10 + lift, 2, 3, skin);
            Block(texture, ox + 23, 10 + lift, 2, 3, skin);
            Block(texture, ox + 12, 7 + lift, 3, 2, skinLight);
            if (blink)
            {
                Block(texture, ox + 11, 11 + lift, 4, 1, Bark);
                Block(texture, ox + 19, 11 + lift, 4, 1, Bark);
            }
            else
            {
                Block(texture, ox + 11, 9 + lift, 4, 4, Bark);
                Block(texture, ox + 19, 9 + lift, 4, 4, Bark);
                Block(texture, ox + 12, 10 + lift, 2, 2, Cream);
                Block(texture, ox + 20, 10 + lift, 2, 2, Cream);
            }
            Block(texture, ox + 10, 14 + lift, 3, 2, skinShadow);
            Block(texture, ox + 21, 14 + lift, 3, 2, skinShadow);
            Pixel(texture, ox + 16, 13 + lift, skinShadow);
            Pixel(texture, ox + 15, 15 + lift, Bark);
            Pixel(texture, ox + 16, 16 + lift, Bark);
            Pixel(texture, ox + 17, 15 + lift, Bark);
            Pixel(texture, ox + 16, 15 + lift, skinLight);

            if (name == "ROWAN")
            {
                // Silver swoop, kind eyebrows, bow tie, flower, and little cane.
                Block(texture, ox + 9, 3 + lift, 15, 3, hair);
                Block(texture, ox + 7, 5 + lift, 18, 4, hair);
                Block(texture, ox + 8, 8 + lift, 3, 4, hair);
                Pixel(texture, ox + 10, 3 + lift, hairLight);
                Block(texture, ox + 13, 2 + lift, 8, 2, hairLight);
                Pixel(texture, ox + 22, 4 + lift, Cream);
                Block(texture, ox + 11, 8 + lift, 4, 1, Slate);
                Block(texture, ox + 19, 8 + lift, 4, 1, Slate);
                Pixel(texture, ox + 14, 17 + lift, Oat);
                Pixel(texture, ox + 16, 18 + lift, Clay);
                Pixel(texture, ox + 18, 17 + lift, Oat);
                Pixel(texture, ox + 22, 19 + lift, Cream);
                Pixel(texture, ox + 23, 18 + lift, Moss);
                if (!wave)
                {
                    Block(texture, ox + 27, 21, 2, 10, Walnut);
                    Pixel(texture, ox + 28, 20, Oat);
                }
            }
            else if (name == "MAEVE")
            {
                // Soft curls, sage kerchief, side braid, and carpenter apron.
                Block(texture, ox + 8, 3 + lift, 18, 5, hair);
                Block(texture, ox + 7, 6 + lift, 4, 10, hair);
                Block(texture, ox + 23, 6 + lift, 4, 9, hair);
                Pixel(texture, ox + 8, 5 + lift, hairLight);
                Pixel(texture, ox + 25, 8 + lift, hairLight);
                Block(texture, ox + 10, 2 + lift, 13, 2, Sage);
                Pixel(texture, ox + 23, 3 + lift, Oat);
                Block(texture, ox + 7, 15 + lift, 3, 7, hair);
                Block(texture, ox + 6, 21 + lift, 4, 3, hairLight);
                Block(texture, ox + 12, 19 + lift, 9, 7, Oat);
                Pixel(texture, ox + 16, 21 + lift, Clay);
            }
            else if (name == "JUN")
            {
                // Puffy hair under a pine cap, round glasses, scarf, and notebook.
                Block(texture, ox + 8, 4 + lift, 18, 5, hair);
                Block(texture, ox + 9, 2 + lift, 15, 4, Pine);
                Block(texture, ox + 22, 4 + lift, 6, 2, Pine);
                Pixel(texture, ox + 10, 5 + lift, Clay);
                Pixel(texture, ox + 24, 7 + lift, Clay);
                Block(texture, ox + 10, 9 + lift, 6, 5, Slate);
                Block(texture, ox + 18, 9 + lift, 6, 5, Slate);
                Block(texture, ox + 11, 10 + lift, 4, 3, Cream);
                Block(texture, ox + 19, 10 + lift, 4, 3, Cream);
                Block(texture, ox + 16, 11 + lift, 2, 1, Slate);
                Block(texture, ox + 12, 17 + lift, 10, 2, Oat);
                Block(texture, ox + 23, 19 + lift, 5, 7, Cream);
                Pixel(texture, ox + 25, 21 + lift, Pine);
            }
            else if (name == "THEO")
            {
                // Tousled dirty-blond curls, denim jacket, scarf, and flower pin.
                Block(texture, ox + 8, 4 + lift, 18, 5, BlondeDark);
                Block(texture, ox + 9, 2 + lift, 16, 5, hair);
                Block(texture, ox + 8, 5 + lift, 4, 4, hair);
                Pixel(texture, ox + 10, 2 + lift, hairLight);
                Block(texture, ox + 14, 1 + lift, 5, 2, hairLight);
                Pixel(texture, ox + 22, 3 + lift, hairLight);
                Pixel(texture, ox + 25, 5 + lift, hairLight);
                Block(texture, ox + 12, 17 + lift, 10, 3, Cream);
                Pixel(texture, ox + 22, 19 + lift, Rust);
                Pixel(texture, ox + 23, 18 + lift, Moss);
            }
            else
            {
                // Long chestnut waves, blue-grey ribbon, sage dress, tiny satchel.
                Block(texture, ox + 8, 3 + lift, 18, 5, hair);
                Block(texture, ox + 7, 6 + lift, 4, 17, hair);
                Block(texture, ox + 23, 6 + lift, 4, 17, hair);
                Pixel(texture, ox + 8, 13 + lift, hairLight);
                Pixel(texture, ox + 25, 16 + lift, hairLight);
                Pixel(texture, ox + 8, 21 + lift, hairLight);
                Pixel(texture, ox + 24, 22 + lift, hairLight);
                Block(texture, ox + 11, 2 + lift, 12, 2, Denim);
                Pixel(texture, ox + 23, 2 + lift, Cream);
                Pixel(texture, ox + 24, 3 + lift, Cream);
                Block(texture, ox + 12, 17 + lift, 10, 3, Cream);
                Block(texture, ox + 20, 21 + lift, 4, 4, Oat);
            }
        }

        private static Texture2D MakeFarmerOptions()
        {
            // Two farmers x three directions x three 48x48 frames.  The larger
            // canvas gives the faces room for small eyes, rounded cheeks, soft
            // hair shading, and clearly different arm/leg walk poses.
            Texture2D texture = NewTexture(144, 288, Transparent);
            for (int frame = 0; frame < 3; frame++)
            {
                int step = frame == 1 ? 1 : frame == 2 ? -1 : 0;
                DrawFarmer(texture, frame * 48, 0, false, Facing.Down, step);
                DrawFarmer(texture, frame * 48, 48, false, Facing.Up, step);
                DrawFarmer(texture, frame * 48, 96, false, Facing.Side, step);
                DrawFarmer(texture, frame * 48, 144, true, Facing.Down, step);
                DrawFarmer(texture, frame * 48, 192, true, Facing.Up, step);
                DrawFarmer(texture, frame * 48, 240, true, Facing.Side, step);
            }
            return texture;
        }

        private static void DrawFarmer(Texture2D texture, int ox, int oy, bool female, Facing facing, int step)
        {
            Color32 skin = female ? Hex("#F0D3C1") : SkinPale;
            Color32 skinLight = female ? Hex("#FFE8D9") : SkinPaleLight;
            Color32 skinShadow = female ? Hex("#D6A98F") : SkinPaleShadow;
            Color32 blush = female ? Hex("#D99082") : Hex("#DFA38F");
            Color32 hairDark = female ? Hex("#3C2A28") : Hex("#6A5432");
            Color32 hair = female ? Hex("#5A3E37") : Hex("#9B7C45");
            Color32 hairMid = female ? Hex("#765247") : Hex("#B99A5D");
            Color32 hairLight = female ? Hex("#9A6A55") : Hex("#D0B574");
            Color32 coat = female ? Hex("#758064") : Hex("#5D7480");
            Color32 coatDark = female ? Hex("#4D604E") : Hex("#405761");
            Color32 accent = female ? Hex("#B7A57B") : Hex("#71815B");
            Color32 trousers = female ? Hex("#596A70") : Hex("#52605B");

            int lift = step == 0 ? 0 : -1;
            int leftSwing = step > 0 ? -3 : step < 0 ? 3 : 0;
            int rightSwing = -leftSwing;

            // Soft shadow and a visibly alternating stride.
            Block(texture, ox + 13, oy + 45, 22, 2, new Color32(Bark.r, Bark.g, Bark.b, 90));
            if (facing == Facing.Side)
            {
                int rearX = step > 0 ? 14 : step < 0 ? 19 : 17;
                int frontX = step > 0 ? 27 : step < 0 ? 23 : 25;
                Block(texture, ox + rearX, oy + 38 + lift, 6, 7, trousers);
                Block(texture, ox + rearX - (step < 0 ? 2 : 0), oy + 43, 8, 3, Bark);
                Block(texture, ox + frontX, oy + 38 + lift, 6, 7, trousers);
                Block(texture, ox + frontX + (step > 0 ? 2 : 0), oy + 43, 8, 3, Bark);
            }
            else
            {
                int leftX = 14 + (step > 0 ? 3 : 0);
                int rightX = 27 + (step < 0 ? -3 : 0);
                int leftY = 38 + lift + (step < 0 ? -1 : 0);
                int rightY = 38 + lift + (step > 0 ? -1 : 0);
                Block(texture, ox + leftX, oy + leftY, 6, 7, trousers);
                Block(texture, ox + rightX, oy + rightY, 6, 7, trousers);
                Block(texture, ox + leftX - (step < 0 ? 2 : 0), oy + 43, 8, 3, Bark);
                Block(texture, ox + rightX + (step > 0 ? 2 : 0), oy + 43, 8, 3, Bark);
                Pixel(texture, ox + leftX + 1, oy + 43, female ? Oat : Stone);
                Pixel(texture, ox + rightX + 1, oy + 43, female ? Oat : Stone);
            }

            // Tapered body with an earth-tone shirt, belt, and small details.
            Oval(texture, ox + 24, oy + 34 + lift, 13, 10, coatDark);
            Oval(texture, ox + 24, oy + 33 + lift, 11, 9, coat);
            Block(texture, ox + 15, oy + 30 + lift, 19, 7, coat);
            Block(texture, ox + 15, oy + 37 + lift, 19, 3, Bark);
            Block(texture, ox + 17, oy + 29 + lift, 15, 3, female ? Cream : Oat);
            if (female)
            {
                Block(texture, ox + 19, oy + 31 + lift, 11, 7, accent);
                Block(texture, ox + 23, oy + 31 + lift, 2, 6, Cream);
                Pixel(texture, ox + 24, oy + 38 + lift, Oat);
            }
            else
            {
                Block(texture, ox + 19, oy + 30 + lift, 5, 8, accent);
                Pixel(texture, ox + 21, oy + 33 + lift, Bark);
                Pixel(texture, ox + 30, oy + 35 + lift, Cream);
            }

            // Opposing arm swings make both hands visibly travel while walking.
            DrawFarmerArm(texture, ox + 9, oy + 28 + lift + leftSwing, coatDark, coat, skin, true);
            DrawFarmerArm(texture, ox + 35, oy + 28 + lift + rightSwing, coatDark, coat, skin, false);

            if (facing == Facing.Up)
            {
                DrawFarmerBackHead(texture, ox, oy + lift, female, hairDark, hair, hairMid, hairLight, skin);
                return;
            }

            if (facing == Facing.Side)
            {
                DrawFarmerSideHead(texture, ox, oy + lift, female, skin, skinLight, skinShadow, blush, hairDark, hair, hairMid, hairLight);
                return;
            }

            DrawFarmerFrontHead(texture, ox, oy + lift, female, skin, skinLight, skinShadow, blush, hairDark, hair, hairMid, hairLight);
        }

        private static void DrawFarmerArm(Texture2D texture, int x, int y, Color32 outline, Color32 sleeve, Color32 skin, bool left)
        {
            Block(texture, x, y, 5, 10, outline);
            Block(texture, x + (left ? 1 : 0), y + 1, 4, 6, sleeve);
            Block(texture, x + (left ? 2 : 1), y + 7, 3, 4, skin);
            Pixel(texture, x + (left ? 2 : 3), y + 10, SkinPaleLight);
        }

        private static void DrawFarmerFrontHead(
            Texture2D texture, int ox, int oy, bool female,
            Color32 skin, Color32 skinLight, Color32 skinShadow, Color32 blush,
            Color32 hairDark, Color32 hair, Color32 hairMid, Color32 hairLight)
        {
            // Hair mass sits behind the softly rounded, gently tapered jaw.
            Oval(texture, ox + 24, oy + 15, 14, 14, hairDark);
            if (female)
            {
                Block(texture, ox + 8, oy + 13, 6, 23, hairDark);
                Block(texture, ox + 34, oy + 13, 6, 23, hairDark);
                Block(texture, ox + 10, oy + 15, 5, 20, hair);
                Block(texture, ox + 33, oy + 15, 5, 20, hair);
            }

            DrawTaperedFace(texture, ox + 24, oy + 9, skin, skinLight, skinShadow);
            Block(texture, ox + 13, oy + 13, 2, 5, skin);
            Block(texture, ox + 34, oy + 13, 2, 5, skin);

            if (female)
            {
                // Eneida: long chestnut hair, side part, braid, and sage ribbon.
                Block(texture, ox + 11, oy + 4, 25, 6, hairDark);
                Block(texture, ox + 13, oy + 3, 20, 6, hair);
                Block(texture, ox + 15, oy + 2, 11, 4, hairMid);
                Block(texture, ox + 15, oy + 7, 7, 5, hairMid);
                Block(texture, ox + 12, oy + 9, 5, 8, hair);
                Block(texture, ox + 31, oy + 7, 5, 6, hairDark);
                Block(texture, ox + 10, oy + 26, 5, 10, hairMid);
                Block(texture, ox + 9, oy + 34, 6, 4, hairDark);
                Pixel(texture, ox + 11, oy + 31, hairLight);
                Pixel(texture, ox + 12, oy + 36, hairLight);
                Block(texture, ox + 8, oy + 31, 3, 3, Sage);
                Pixel(texture, ox + 7, oy + 32, Oat);
                Pixel(texture, ox + 8, oy + 34, Cream);
                Block(texture, ox + 16, oy + 4, 8, 2, hairLight);
                Pixel(texture, ox + 27, oy + 5, hairLight);
            }
            else
            {
                // Kevin: fluffy dirty-blond fringe in four soft shades.
                Block(texture, ox + 12, oy + 5, 25, 6, hairDark);
                Block(texture, ox + 14, oy + 3, 21, 7, hair);
                Block(texture, ox + 18, oy + 2, 7, 4, hairMid);
                Block(texture, ox + 27, oy + 3, 6, 5, hairMid);
                Block(texture, ox + 11, oy + 8, 7, 6, hair);
                Block(texture, ox + 15, oy + 8, 6, 5, hairMid);
                Block(texture, ox + 22, oy + 7, 6, 5, hair);
                Block(texture, ox + 29, oy + 7, 5, 4, hairLight);
                Pixel(texture, ox + 16, oy + 4, hairLight);
                Pixel(texture, ox + 24, oy + 3, hairLight);
                Pixel(texture, ox + 34, oy + 7, hairLight);
            }

            DrawCuteFrontFeatures(texture, ox, oy, skinShadow, blush, hairDark);
        }

        private static void DrawFarmerSideHead(
            Texture2D texture, int ox, int oy, bool female,
            Color32 skin, Color32 skinLight, Color32 skinShadow, Color32 blush,
            Color32 hairDark, Color32 hair, Color32 hairMid, Color32 hairLight)
        {
            Oval(texture, ox + 24, oy + 15, 14, 14, hairDark);
            if (female)
            {
                Block(texture, ox + 8, oy + 12, 8, 24, hairDark);
                Block(texture, ox + 10, oy + 15, 6, 21, hair);
                Block(texture, ox + 10, oy + 31, 5, 7, hairMid);
                Block(texture, ox + 9, oy + 36, 6, 3, hairDark);
                Block(texture, ox + 8, oy + 33, 3, 3, Sage);
                Pixel(texture, ox + 8, oy + 37, hairLight);
            }
            DrawTaperedFace(texture, ox + 26, oy + 9, skin, skinLight, skinShadow);
            Block(texture, ox + 13, oy + 5, 21, 6, hair);
            Block(texture, ox + 15, oy + 3, 17, 5, hairMid);
            if (female)
            {
                Block(texture, ox + 14, oy + 8, 7, 8, hair);
                Block(texture, ox + 17, oy + 4, 8, 2, hairLight);
            }
            else
            {
                Block(texture, ox + 14, oy + 4, 22, 6, hair);
                Block(texture, ox + 18, oy + 2, 7, 4, hairMid);
                Block(texture, ox + 29, oy + 4, 6, 5, hairLight);
                Block(texture, ox + 13, oy + 8, 8, 6, hairMid);
            }
            Block(texture, ox + 31, oy + 14, 2, 3, Bark);
            Pixel(texture, ox + 31, oy + 14, Cream);
            Block(texture, ox + 30, oy + 12, 4, 1, hairDark);
            Pixel(texture, ox + 37, oy + 19, skinShadow);
            Pixel(texture, ox + 34, oy + 21, blush);
            Pixel(texture, ox + 35, oy + 22, Bark);
            Pixel(texture, ox + 34, oy + 23, Bark);
        }

        private static void DrawFarmerBackHead(
            Texture2D texture, int ox, int oy, bool female,
            Color32 hairDark, Color32 hair, Color32 hairMid, Color32 hairLight, Color32 skin)
        {
            Oval(texture, ox + 24, oy + 15, 14, 14, hairDark);
            Oval(texture, ox + 24, oy + 15, 12, 12, hair);
            Block(texture, ox + 14, oy + 5, 21, 7, hairMid);
            Block(texture, ox + 17, oy + 4, 14, 4, hairLight);
            if (female)
            {
                Block(texture, ox + 9, oy + 12, 7, 24, hairDark);
                Block(texture, ox + 33, oy + 12, 7, 24, hairDark);
                Block(texture, ox + 11, oy + 14, 5, 21, hair);
                Block(texture, ox + 33, oy + 14, 5, 21, hair);
                Block(texture, ox + 10, oy + 31, 5, 8, hairMid);
                Block(texture, ox + 9, oy + 36, 6, 3, hairDark);
                Block(texture, ox + 8, oy + 33, 3, 3, Sage);
                Pixel(texture, ox + 11, oy + 37, hairLight);
            }
            else
            {
                Block(texture, ox + 12, oy + 7, 7, 6, hairMid);
                Block(texture, ox + 29, oy + 6, 6, 5, hairLight);
                Pixel(texture, ox + 17, oy + 5, hairLight);
                Pixel(texture, ox + 25, oy + 4, hairLight);
            }
            Block(texture, ox + 20, oy + 25, 9, 4, skin);
        }

        private static void DrawTaperedFace(
            Texture2D texture, int centerX, int topY, Color32 skin, Color32 skinLight, Color32 skinShadow)
        {
            Block(texture, centerX - 8, topY, 17, 2, skin);
            Block(texture, centerX - 10, topY + 2, 21, 8, skin);
            Block(texture, centerX - 9, topY + 10, 19, 5, skin);
            Block(texture, centerX - 7, topY + 15, 15, 3, skin);
            Block(texture, centerX - 4, topY + 18, 9, 2, skin);
            Block(texture, centerX - 7, topY + 1, 8, 1, skinLight);
            Pixel(texture, centerX - 10, topY + 8, skinShadow);
            Pixel(texture, centerX + 10, topY + 8, skinShadow);
            Block(texture, centerX - 6, topY + 17, 13, 1, skinShadow);
        }

        private static void DrawCuteFrontFeatures(Texture2D texture, int ox, int oy, Color32 skinShadow, Color32 blush, Color32 brow)
        {
            // Deliberately tiny 2x3 dark eyes: no white rectangles or frames.
            Block(texture, ox + 17, oy + 15, 2, 3, Bark);
            Block(texture, ox + 29, oy + 15, 2, 3, Bark);
            Pixel(texture, ox + 17, oy + 15, Cream);
            Pixel(texture, ox + 29, oy + 15, Cream);
            Block(texture, ox + 16, oy + 12, 4, 1, brow);
            Block(texture, ox + 28, oy + 12, 4, 1, brow);
            Block(texture, ox + 14, oy + 20, 3, 2, blush);
            Block(texture, ox + 32, oy + 20, 3, 2, blush);
            Pixel(texture, ox + 24, oy + 19, skinShadow);
            Pixel(texture, ox + 22, oy + 22, Bark);
            Pixel(texture, ox + 23, oy + 23, Bark);
            Pixel(texture, ox + 24, oy + 23, Bark);
            Pixel(texture, ox + 25, oy + 23, Bark);
            Pixel(texture, ox + 26, oy + 22, Bark);
        }

        private static Texture2D MakePetalpalSheet()
        {
            Texture2D texture = NewTexture(120, 48, Transparent);
            for (int index = 0; index < 5; index++)
            {
                DrawPetalpal(texture, index * 24, 0, index, false);
                DrawPetalpal(texture, index * 24, 24, index, true);
            }
            return texture;
        }

        private static void DrawPetalpal(Texture2D texture, int ox, int oy, int kind, bool running)
        {
            int bob = running ? -1 : 0;
            Color32 body = kind == 0 ? Oat : kind == 1 ? Clay : kind == 2 ? Rust : kind == 3 ? Walnut : Cream;
            Color32 detail = kind == 0 ? BlondeLight : kind == 1 ? Rust : kind == 2 ? Oat : kind == 3 ? Clay : Slate;
            Color32 leaf = kind % 2 == 0 ? Pine : Moss;

            // Each creature is an original crop spirit rather than a real-world animal.
            Oval(texture, ox + 12, oy + 13 + bob, 8, 8, Bark);
            Oval(texture, ox + 12, oy + 13 + bob, 7, 7, body);
            Block(texture, ox + 8, oy + 15 + bob, 9, 4, detail);

            if (kind == 0)
            {
                // Cornocopia: kernel shell, husk fins, spiral cob tail.
                Block(texture, ox + 9, oy + 7 + bob, 7, 10, BlondeLight);
                Pixel(texture, ox + 10, oy + 9 + bob, Cream);
                Pixel(texture, ox + 14, oy + 9 + bob, Cream);
                Pixel(texture, ox + 12, oy + 12 + bob, Oat);
                Block(texture, ox + 5, oy + 8 + bob, 3, 7, leaf);
                Block(texture, ox + 17, oy + 8 + bob, 3, 7, leaf);
                Oval(texture, ox + 3, oy + 13 + bob, 3, 5, Bark);
                Pixel(texture, ox + 2, oy + 12 + bob, Oat);
                Pixel(texture, ox + 3, oy + 10 + bob, Walnut);
                Pixel(texture, ox + 4, oy + 13 + bob, Oat);
            }
            else if (kind == 1)
            {
                // Berrybell: heart mantle, leaf crown, bell-shaped chest light.
                Pixel(texture, ox + 7, oy + 5 + bob, leaf);
                Pixel(texture, ox + 10, oy + 3 + bob, leaf);
                Pixel(texture, ox + 12, oy + 5 + bob, leaf);
                Pixel(texture, ox + 15, oy + 3 + bob, leaf);
                Pixel(texture, ox + 18, oy + 5 + bob, leaf);
                Pixel(texture, ox + 9, oy + 12 + bob, Oat);
                Pixel(texture, ox + 15, oy + 12 + bob, Oat);
                Block(texture, ox + 11, oy + 15 + bob, 4, 3, Cream);
                Pixel(texture, ox + 12, oy + 18 + bob, Cream);
                Pixel(texture, ox + 8, oy + 15 + bob, Oat);
                Pixel(texture, ox + 16, oy + 15 + bob, Oat);
            }
            else if (kind == 2)
            {
                // Carrohare: towering leaf antennae and a bright root stripe.
                Block(texture, ox + 7, oy + 1 + bob, 4, 10, Bark);
                Block(texture, ox + 8, oy + 2 + bob, 2, 8, leaf);
                Block(texture, ox + 15, oy + 0 + bob, 4, 11, Bark);
                Block(texture, ox + 16, oy + 1 + bob, 2, 9, Sage);
                Block(texture, ox + 11, oy + 12 + bob, 4, 7, Oat);
                Pixel(texture, ox + 6, oy + 15 + bob, Cream);
            }
            else if (kind == 3)
            {
                // Pumpkit: ribbed mask, leaf crest, curling vine tail.
                Pixel(texture, ox + 10, oy + 5 + bob, leaf);
                Pixel(texture, ox + 12, oy + 3 + bob, leaf);
                Pixel(texture, ox + 15, oy + 5 + bob, leaf);
                Block(texture, ox + 9, oy + 9 + bob, 2, 7, Clay);
                Block(texture, ox + 14, oy + 9 + bob, 2, 7, Clay);
                Pixel(texture, ox + 12, oy + 14 + bob, Oat);
                Block(texture, ox + 3, oy + 12 + bob, 4, 3, Pine);
                Pixel(texture, ox + 2, oy + 11 + bob, Moss);
                Pixel(texture, ox + 3, oy + 9 + bob, Pine);
            }
            else
            {
                // Turnipuff: cloud-ring body, slate mask, sprout antlers.
                Oval(texture, ox + 12, oy + 13 + bob, 9, 7, Bark);
                Oval(texture, ox + 12, oy + 13 + bob, 8, 6, Cream);
                Block(texture, ox + 9, oy + 9 + bob, 7, 8, Slate);
                Pixel(texture, ox + 8, oy + 5 + bob, leaf);
                Pixel(texture, ox + 9, oy + 3 + bob, Pine);
                Pixel(texture, ox + 11, oy + 5 + bob, leaf);
                Pixel(texture, ox + 15, oy + 5 + bob, leaf);
                Pixel(texture, ox + 17, oy + 3 + bob, Pine);
                Pixel(texture, ox + 18, oy + 5 + bob, leaf);
            }

            // Expressive two-tone eyes and tiny smile shared by the species.
            Pixel(texture, ox + 9, oy + 10 + bob, Cream);
            Pixel(texture, ox + 16, oy + 10 + bob, Cream);
            Pixel(texture, ox + 9, oy + 11 + bob, Bark);
            Pixel(texture, ox + 16, oy + 11 + bob, Bark);
            Pixel(texture, ox + 12, oy + 13 + bob, Rust);
            Pixel(texture, ox + 13, oy + 14 + bob, Bark);

            int stride = running ? 2 : 0;
            Block(texture, ox + 6 + stride, oy + 20, 5, 3, Bark);
            Block(texture, ox + 14 - stride, oy + 20, 5, 3, Bark);
            Pixel(texture, ox + 7 + stride, oy + 20, Oat);
            Pixel(texture, ox + 15 - stride, oy + 20, Oat);
        }

        private static Texture2D MakeArchive(
            Texture2D farmers,
            Texture2D crops,
            Texture2D petalpals,
            Texture2D townsfolk,
            Texture2D environment,
            Texture2D house,
            Texture2D shop)
        {
            // The proof board is intentionally roomy: the 48-pixel farmer and
            // townsfolk frames remain crisp and inspectable when imported into
            // Pixilart as one canvas.
            Texture2D archive = NewTexture(1600, 920, PaperLight);
            Block(archive, 0, 0, 1600, 52, Pine);
            DrawTinyText(archive, 22, 15, "PIXILART FINAL DESIGN ARCHIVE", Cream, 2);

            DrawArchivePanel(archive, 18, 68, 330, 650, "FARMERS 48 PIXEL WALK CYCLES");
            Blit(farmers, archive, 39, 105, 2, true);
            DrawTinyText(archive, 42, 688, "KEVIN AND ENEIDA", Bark, 2);

            DrawArchivePanel(archive, 366, 68, 1216, 126, "TOWNSFOLK IDLE BREATHE BLINK WAVE");
            Blit(townsfolk, archive, 388, 104, 1, true);
            DrawTinyText(archive, 430, 160, "ROWAN", Bark, 1);
            DrawTinyText(archive, 574, 160, "MAEVE", Bark, 1);
            DrawTinyText(archive, 724, 160, "JUN", Bark, 1);
            DrawTinyText(archive, 862, 160, "THEO", Bark, 1);
            DrawTinyText(archive, 1006, 160, "NORA", Bark, 1);

            DrawArchivePanel(archive, 366, 212, 560, 214, "PETALPALS");
            Blit(petalpals, archive, 466, 258, 3, true);

            DrawArchivePanel(archive, 944, 212, 638, 214, "FIVE STARTER CROPS");
            if (crops != null)
            {
                BlitFit(crops, archive, new RectInt(1070, 252, 386, 148));
            }

            DrawArchivePanel(archive, 366, 444, 720, 170, "FARM TILES GRASS SOIL PATH FENCE");
            Blit(environment, archive, 548, 494, 5, true);

            DrawArchivePanel(archive, 1104, 444, 230, 426, "FARMER HOUSE");
            Blit(house, archive, 1123, 500, 3, true);
            DrawArchivePanel(archive, 1352, 444, 230, 426, "WILLOWROOT MARKET");
            Blit(shop, archive, 1371, 500, 3, true);

            DrawArchivePanel(archive, 18, 738, 1068, 132, "ORIGINAL EARTH TONE PIXEL ART MADE IN UNITY");
            DrawTinyText(archive, 48, 790, "BROWN GREEN BLUE GREY CREAM", Pine, 2);
            DrawTinyText(archive, 48, 826, "EIGHTEEN FARMER FRAMES FIFTEEN TOWNSFOLK FRAMES", Bark, 1);
            return archive;
        }

        private static void DrawArchivePanel(Texture2D texture, int x, int y, int width, int height, string label)
        {
            Block(texture, x, y, width, height, Bark);
            Block(texture, x + 2, y + 2, width - 4, height - 4, Paper);
            DrawTinyText(texture, x + 7, y + 7, label, Bark, 1);
        }

        private static void DrawTinyText(Texture2D texture, int x, int y, string text, Color32 color, int scale)
        {
            int cursor = x;
            foreach (char raw in text.ToUpperInvariant())
            {
                char character = TinyFont.ContainsKey(raw) ? raw : ' ';
                string bits = TinyFont[character];
                for (int row = 0; row < 5; row++)
                {
                    for (int column = 0; column < 3; column++)
                    {
                        if (bits[row * 3 + column] == '1')
                        {
                            Block(texture, cursor + column * scale, y + row * scale, scale, scale, color);
                        }
                    }
                }
                cursor += 4 * scale;
            }
        }

        private static Texture2D LoadExistingPng(string assetPath)
        {
            string fullPath = FullPath(assetPath);
            if (!File.Exists(fullPath))
            {
                return null;
            }

            byte[] bytes = File.ReadAllBytes(fullPath);
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.name = Path.GetFileNameWithoutExtension(assetPath);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.LoadImage(bytes, false);
            return texture;
        }

        private static Texture2D NewTexture(int width, int height, Color32 background)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, background);
                }
            }
            return texture;
        }

        // Pixel coordinates in all drawing code use a human-friendly top-left origin.
        private static void Pixel(Texture2D texture, int x, int y, Color32 color)
        {
            if (texture == null || x < 0 || y < 0 || x >= texture.width || y >= texture.height)
            {
                return;
            }
            texture.SetPixel(x, texture.height - 1 - y, color);
        }

        private static Color32 ReadPixel(Texture2D texture, int x, int y)
        {
            return texture.GetPixel(x, texture.height - 1 - y);
        }

        private static void Block(Texture2D texture, int x, int y, int width, int height, Color32 color)
        {
            for (int yy = 0; yy < height; yy++)
            {
                for (int xx = 0; xx < width; xx++)
                {
                    Pixel(texture, x + xx, y + yy, color);
                }
            }
        }

        private static void Oval(Texture2D texture, int centerX, int centerY, int radiusX, int radiusY, Color32 color)
        {
            for (int y = -radiusY; y <= radiusY; y++)
            {
                for (int x = -radiusX; x <= radiusX; x++)
                {
                    long left = (long)x * x * radiusY * radiusY + (long)y * y * radiusX * radiusX;
                    long right = (long)radiusX * radiusX * radiusY * radiusY;
                    if (left <= right)
                    {
                        Pixel(texture, centerX + x, centerY + y, color);
                    }
                }
            }
        }

        private static void Blit(Texture2D source, Texture2D destination, int destinationX, int destinationY, int scale, bool skipTransparent)
        {
            if (source == null || destination == null || scale <= 0)
            {
                return;
            }
            for (int y = 0; y < source.height; y++)
            {
                for (int x = 0; x < source.width; x++)
                {
                    Color32 color = ReadPixel(source, x, y);
                    if (skipTransparent && color.a == 0)
                    {
                        continue;
                    }
                    Block(destination, destinationX + x * scale, destinationY + y * scale, scale, scale, color);
                }
            }
        }

        private static void BlitFit(Texture2D source, Texture2D destination, RectInt area)
        {
            if (source == null || destination == null || area.width <= 0 || area.height <= 0)
            {
                return;
            }
            for (int y = 0; y < area.height; y++)
            {
                int sourceY = Mathf.Clamp(y * source.height / area.height, 0, source.height - 1);
                for (int x = 0; x < area.width; x++)
                {
                    int sourceX = Mathf.Clamp(x * source.width / area.width, 0, source.width - 1);
                    Color32 color = ReadPixel(source, sourceX, sourceY);
                    if (color.a > 0)
                    {
                        Pixel(destination, area.x + x, area.y + y, color);
                    }
                }
            }
        }

        private static void WritePng(Texture2D texture, string assetPath)
        {
            if (texture == null)
            {
                return;
            }
            texture.Apply(false, false);
            string fullPath = FullPath(assetPath);
            string directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            File.WriteAllBytes(fullPath, texture.EncodeToPNG());
        }

        private static string FullPath(string assetPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
        }

        private static void Destroy(params Texture2D[] textures)
        {
            foreach (Texture2D texture in textures)
            {
                if (texture != null)
                {
                    UnityEngine.Object.DestroyImmediate(texture);
                }
            }
        }

        private static Color32 Hex(string value)
        {
            Color color;
            if (!ColorUtility.TryParseHtmlString(value, out color))
            {
                throw new ArgumentException("Invalid color value: " + value);
            }
            return color;
        }
    }
}
