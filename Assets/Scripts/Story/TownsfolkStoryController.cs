using System;
using System.Collections.Generic;
using UnityEngine;

namespace Petalpals
{
    [DefaultExecutionOrder(120)]
    public sealed class TownsfolkStoryController : MonoBehaviour
    {
        private sealed class Townsperson
        {
            public string Name;
            public string Role;
            public Sprite Portrait;
            public Transform Transform;
            public Vector3 RestPosition;
            public float BobOffset;
        }

        [Header("Story References")]
        [SerializeField] private PlayerMovement player;
        [SerializeField] private FarmerChoiceController farmerChoice;
        [SerializeField] private PetalpalsGameController game;
        [SerializeField] private Texture2D townsfolkSheet;

        [Header("Village Cast")]
        [SerializeField] private string[] townsfolkNames = { "Maeve", "Jun", "Lila", "Bram" };
        [SerializeField] private string[] townsfolkRoles = { "Carpenter", "Seed Keeper", "Naturalist", "Baker" };
        [SerializeField] private Vector2[] villagePositions =
        {
            new Vector2(-7.2f, 4.25f),
            new Vector2(-2.4f, 4.25f),
            new Vector2(2.4f, 4.25f),
            new Vector2(4.6f, 4.25f)
        };

        private readonly List<Townsperson> townsfolk = new List<Townsperson>();
        private readonly string[] openingPages =
        {
            "Dear {PLAYER},\n\nIf you are reading this, I have passed on and Willowroot Homestead now belongs to you. Please do not think of it as an empty farm. It is a place full of small memories waiting to grow.\n\nWith love, Grandmother Marianna",
            "Your grandmother Marianna left you her favorite hoe, watering can, seed bag, and a little field guide called the PetalDex. She believed that patient farmers could awaken kind crop spirits called Petalpals.",
            "The neighbors remember Marianna well. Maeve, Jun, Lila, and Bram each know a different piece of her story. Visit them as your farm grows; they may share more when they see what you have accomplished.",
            "Begin with five starter crops: corn, strawberries, carrots, pumpkins, and turnips. Harvest five of one crop, grow it once more, and its Petalpal may appear. Restore the homestead one tiny friendship at a time."
        };

        private readonly string[,] milestoneDialogue =
        {
            {
                "Welcome to Willowroot! I am Maeve, the village carpenter. I repaired this porch with Marianna many summers ago. Press F whenever you want to talk.",
                "Five harvests already! Marianna always said a farm wakes up when its first basket is full. The old wood around here is starting to feel cheerful again.",
                "You found your first Petalpal! Your grandmother carved tiny paw prints beneath the porch rail. I thought they were decorations, but now I understand.",
                "Three little friends! Marianna asked me to build low gates because Petalpals dislike feeling trapped. That is why your fences have roomy openings.",
                "All five Petalpals are home. Marianna would be proud. I will keep a place on every future building for their tiny doors."
            },
            {
                "Hello! I am Jun, keeper of the village seed counter. Marianna saved every seed in labeled paper envelopes so no crop would be forgotten.",
                "Your harvest proves the soil still has plenty of life. Sell crops at the shop and I can unlock more of Marianna's five starter seeds for you.",
                "A Petalpal chose you! Marianna believed seeds remember kindness. She always watered slowly and spoke to every new sprout.",
                "Three Petalpals means the old seed stories were true. Marianna gave me the last turnip packet and asked me to save it for you.",
                "You completed Marianna's starter collection. The five seed envelopes are together again, exactly where she hoped they would be."
            },
            {
                "Hi, farmer! I am Lila, the village naturalist. I study footprints, feathers, leaves, and every mysterious rustle near the crops.",
                "Five harvested crops give me enough clues to begin a field journal. Keep checking your PetalDex; every friend has a favorite crop.",
                "Your first Petalpal is wonderful! Watch how it bobs and runs. That movement means it feels safe enough to explore the farm.",
                "Three discoveries! Petalpals are not prizes to store away. They are neighbors, so I love that yours can roam freely outside.",
                "Five out of five! Your PetalDex is a complete little ecosystem record. Marianna's theory has become something we can all see."
            },
            {
                "Good to meet you! I am Bram, the village baker. Your grandmother taught me to make turnip rolls without burning the bottoms.",
                "That first basket deserves a snack. Farming is easier when goals are small: till, plant, water, harvest, then celebrate.",
                "A tiny farm friend! Marianna used to leave berry crumbs on the windowsill. I always wondered who carried them away.",
                "Three Petalpals running around will keep me busy baking. Pumpkit likes warm corners, and Carrohare is much faster than I am.",
                "The full Petalpal family is here! Tonight the village will share Marianna's turnip rolls and celebrate the home you brought back to life."
            }
        };

        private bool openingStarted;
        private bool openingComplete;
        private bool villagePreview;
        private int openingPage;
        private Townsperson nearbyTownsperson;
        private Townsperson speakingTownsperson;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle centeredStyle;
        private GUIStyle nameStyle;
        private GUIStyle buttonStyle;

        public bool OpeningStoryComplete => openingComplete;
        public int OpeningPageCount => openingPages.Length;
        public int TownsfolkCount => townsfolkNames == null ? 0 : townsfolkNames.Length;
        public int DialogueMilestoneCount => milestoneDialogue.GetLength(1);
        public string[] TownsfolkNames => townsfolkNames;
        public Texture2D TownsfolkSheet => townsfolkSheet;

        public void Configure(
            PlayerMovement movement,
            FarmerChoiceController choiceController,
            PetalpalsGameController gameController,
            Texture2D spriteSheet
        )
        {
            player = movement;
            farmerChoice = choiceController;
            game = gameController;
            townsfolkSheet = spriteSheet;
        }

        private void Start()
        {
            villagePreview = HasVillagePreviewArgument();
            SpawnTownsfolk();
        }

        private void Update()
        {
            if (farmerChoice != null && !farmerChoice.HasChosenFarmer)
            {
                SetGameplayPaused(true);
                return;
            }

            if (!openingStarted)
            {
                openingStarted = true;
                if (villagePreview)
                {
                    openingComplete = true;
                    if (player != null)
                    {
                        player.transform.position = new Vector3(0f, 1.2f, 0f);
                    }
                    SetGameplayPaused(false);
                }
                else
                {
                    SetGameplayPaused(true);
                }
            }

            AnimateTownsfolk();

            if (!openingComplete)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    AdvanceOpening();
                }
                return;
            }

            UpdateNearbyTownsperson();
            if (speakingTownsperson != null)
            {
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
                {
                    speakingTownsperson = null;
                    SetGameplayPaused(false);
                }
                return;
            }

            if (nearbyTownsperson != null && Input.GetKeyDown(KeyCode.F))
            {
                speakingTownsperson = nearbyTownsperson;
                SetGameplayPaused(true);
            }
        }

        private void SpawnTownsfolk()
        {
            if (townsfolkSheet == null || townsfolkNames == null || townsfolkRoles == null || villagePositions == null)
            {
                return;
            }

            int count = Mathf.Min(4, Mathf.Min(townsfolkNames.Length, Mathf.Min(townsfolkRoles.Length, villagePositions.Length)));
            for (int i = 0; i < count; i++)
            {
                Sprite sprite = Sprite.Create(
                    townsfolkSheet,
                    new Rect(i * 16f, 0f, 16f, 16f),
                    new Vector2(0.5f, 0.5f),
                    16f,
                    0,
                    SpriteMeshType.FullRect
                );
                sprite.name = townsfolkNames[i] + "_VillageSprite";

                GameObject personObject = new GameObject(townsfolkNames[i] + " - " + townsfolkRoles[i], typeof(SpriteRenderer));
                personObject.transform.SetParent(transform);
                personObject.transform.position = new Vector3(villagePositions[i].x, villagePositions[i].y, 0f);
                SpriteRenderer renderer = personObject.GetComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 19;

                townsfolk.Add(new Townsperson
                {
                    Name = townsfolkNames[i],
                    Role = townsfolkRoles[i],
                    Portrait = sprite,
                    Transform = personObject.transform,
                    RestPosition = personObject.transform.position,
                    BobOffset = i * 0.7f
                });
            }
        }

        private void AnimateTownsfolk()
        {
            foreach (Townsperson person in townsfolk)
            {
                if (person.Transform == null)
                {
                    continue;
                }

                float bob = Mathf.Sin(Time.unscaledTime * 2.1f + person.BobOffset) * 0.055f;
                person.Transform.position = person.RestPosition + Vector3.up * bob;
            }
        }

        private void UpdateNearbyTownsperson()
        {
            nearbyTownsperson = null;
            if (player == null)
            {
                return;
            }

            float closest = 1.7f;
            foreach (Townsperson person in townsfolk)
            {
                float distance = Vector2.Distance(player.transform.position, person.RestPosition);
                if (distance < closest)
                {
                    closest = distance;
                    nearbyTownsperson = person;
                }
            }
        }

        private void AdvanceOpening()
        {
            openingPage++;
            if (openingPage < openingPages.Length)
            {
                return;
            }

            openingComplete = true;
            openingPage = openingPages.Length - 1;
            SetGameplayPaused(false);
        }

        private void SetGameplayPaused(bool paused)
        {
            if (player != null)
            {
                player.InputEnabled = !paused;
            }
            if (game != null)
            {
                game.InputPaused = paused;
            }
        }

        private static bool HasVillagePreviewArgument()
        {
            const string prefix = "--petalpals-village-preview=";
            foreach (string argument in Environment.GetCommandLineArgs())
            {
                if (argument.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private int CurrentDialogueMilestone()
        {
            if (game == null)
            {
                return 0;
            }
            if (game.DiscoveredPetalpalCount >= 5)
            {
                return 4;
            }
            if (game.DiscoveredPetalpalCount >= 3)
            {
                return 3;
            }
            if (game.DiscoveredPetalpalCount >= 1)
            {
                return 2;
            }
            return game.TotalHarvested >= 5 ? 1 : 0;
        }

        private void OnGUI()
        {
            if (farmerChoice != null && !farmerChoice.HasChosenFarmer)
            {
                return;
            }

            BuildStyles();
            DrawTownsfolkLabels();

            if (!openingComplete)
            {
                DrawOpeningStory();
                return;
            }

            if (speakingTownsperson != null)
            {
                DrawDialogue(speakingTownsperson);
            }
            else if (nearbyTownsperson != null)
            {
                Rect prompt = new Rect(Screen.width * 0.5f - 190f, Screen.height - 322f, 380f, 42f);
                DrawPanel(prompt, new Color32(45, 41, 37, 255), new Color32(215, 201, 165, 248), 4f);
                GUI.Label(prompt, "Press F to talk with " + nearbyTownsperson.Name, centeredStyle);
            }
        }

        private void DrawOpeningStory()
        {
            Color oldColor = GUI.color;
            GUI.color = new Color(0.08f, 0.12f, 0.12f, 0.90f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;

            float width = Mathf.Min(760f, Screen.width - 40f);
            float height = Mathf.Min(470f, Screen.height - 40f);
            Rect letter = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawPanel(letter, new Color32(90, 65, 54, 255), new Color32(238, 233, 218, 255), 8f);

            GUI.Label(new Rect(letter.x + 36f, letter.y + 28f, letter.width - 72f, 42f), "A LETTER FROM GRANDMOTHER MARIANNA", titleStyle);
            GUI.Label(new Rect(letter.x + 54f, letter.y + 92f, letter.width - 108f, 230f), GetOpeningPageText(), bodyStyle);
            GUI.Label(new Rect(letter.x + 54f, letter.yMax - 105f, 250f, 32f), "Page " + (openingPage + 1) + " of " + openingPages.Length, nameStyle);
            if (GUI.Button(new Rect(letter.xMax - 250f, letter.yMax - 112f, 196f, 48f), openingPage == openingPages.Length - 1 ? "Begin the farm" : "Read next page", buttonStyle))
            {
                AdvanceOpening();
            }
            GUI.Label(new Rect(letter.x + 54f, letter.yMax - 55f, letter.width - 108f, 24f), "SPACE or ENTER also continues", centeredStyle);
        }

        private string GetOpeningPageText()
        {
            string playerName = farmerChoice == null || string.IsNullOrWhiteSpace(farmerChoice.PlayerName)
                ? "grandchild"
                : farmerChoice.PlayerName;
            return openingPages[openingPage].Replace("{PLAYER}", playerName);
        }

        private void DrawDialogue(Townsperson person)
        {
            Rect window = new Rect(Screen.width * 0.5f - 410f, Screen.height - 360f, 820f, 208f);
            DrawPanel(window, new Color32(82, 106, 120, 255), new Color32(238, 233, 218, 252), 6f);
            DrawSprite(new Rect(window.x + 24f, window.y + 31f, 116f, 116f), person.Portrait);
            GUI.Label(new Rect(window.x + 164f, window.y + 22f, 300f, 34f), person.Name + "  •  " + person.Role, nameStyle);

            int personIndex = Mathf.Max(0, townsfolk.IndexOf(person));
            string line = milestoneDialogue[personIndex, CurrentDialogueMilestone()];
            GUI.Label(new Rect(window.x + 164f, window.y + 61f, window.width - 194f, 92f), line, bodyStyle);
            GUI.Label(new Rect(window.x + 164f, window.yMax - 45f, window.width - 194f, 28f), "F / SPACE / ENTER closes", centeredStyle);
        }

        private void DrawTownsfolkLabels()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            foreach (Townsperson person in townsfolk)
            {
                if (person.Transform == null)
                {
                    continue;
                }

                Vector3 screen = camera.WorldToScreenPoint(person.Transform.position + Vector3.up * 0.85f);
                if (screen.z <= 0f)
                {
                    continue;
                }

                Rect label = new Rect(screen.x - 52f, Screen.height - screen.y - 13f, 104f, 26f);
                DrawPanel(label, new Color32(63, 85, 69, 220), new Color32(215, 201, 165, 230), 2f);
                GUI.Label(label, person.Name, centeredStyle);
            }
        }

        private void BuildStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 25,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(90, 65, 54, 255) }
            };
            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                wordWrap = true,
                normal = { textColor = new Color32(45, 41, 37, 255) }
            };
            centeredStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(45, 41, 37, 255) }
            };
            nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color32(82, 106, 120, 255) }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color32(45, 41, 37, 255) }
            };
        }

        private static void DrawPanel(Rect rect, Color32 border, Color32 fill, float borderSize)
        {
            Color oldColor = GUI.color;
            GUI.color = border;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = fill;
            GUI.DrawTexture(new Rect(rect.x + borderSize, rect.y + borderSize, rect.width - borderSize * 2f, rect.height - borderSize * 2f), Texture2D.whiteTexture);
            GUI.color = oldColor;
        }

        private static void DrawSprite(Rect destination, Sprite sprite)
        {
            if (sprite == null || sprite.texture == null)
            {
                return;
            }

            Rect textureRect = sprite.textureRect;
            Rect uv = new Rect(
                textureRect.x / sprite.texture.width,
                textureRect.y / sprite.texture.height,
                textureRect.width / sprite.texture.width,
                textureRect.height / sprite.texture.height
            );
            GUI.DrawTextureWithTexCoords(destination, sprite.texture, uv, true);
        }
    }
}
