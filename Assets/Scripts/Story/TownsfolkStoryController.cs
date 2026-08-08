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
            public Sprite[] AnimationFrames;
            public SpriteRenderer Renderer;
            public Transform Transform;
            public Vector3 RestPosition;
            public float BobOffset;
            public int Index;
            public int ConversationsCompleted;
            public bool Introduced;
            public bool LinkedMemoryHeard;
            public bool FinalStoryHeard;
        }

        [Header("Story References")]
        [SerializeField] private PlayerMovement player;
        [SerializeField] private FarmerChoiceController farmerChoice;
        [SerializeField] private PetalpalsGameController game;
        [SerializeField] private Texture2D townsfolkSheet;

        [Header("Village Cast")]
        [SerializeField] private string[] townsfolkNames = { "Rowan", "Maeve", "Jun", "Theo" };
        [SerializeField] private string[] townsfolkRoles = { "Market Owner & Retired Orchardist", "Village Carpenter", "Apprentice Farmer", "Garden Courier" };
        [SerializeField] private Vector2[] villagePositions =
        {
            new Vector2(-4.8f, 4.15f),
            new Vector2(-1.7f, 4.15f),
            new Vector2(1.6f, 4.15f),
            new Vector2(4.7f, 4.15f)
        };

        private readonly List<Townsperson> townsfolk = new List<Townsperson>();
        private const string OpeningLetter =
            "Dear {PLAYER},\n\n"
            + "Willowroot Homestead is yours now. It may look quiet, but it is full of love and memories. I hope you will make it your home.\n\n"
            + "I left you my hoe, seed bag, watering can, and PetalDex. Grow five of one crop. Then plant a sixth. That crop will wake up as a Petalpal. The first Petalpal will choose you as a lifelong friend.\n\n"
            + "Rowan, Maeve, Jun, and the garden courier are eagerly waiting to talk to you. Each one has a special Petalpal story. Please listen to them.\n\n"
            + "When all five Petalpals are home, talk to my friends again. They will help you understand why I loved this place so much.\n\n"
            + "Love always,\nGrandmother Marianna";

        private readonly string[,] milestoneDialogue =
        {
            {
                "Welcome! I am Rowan, and I own Willowroot Market. Marianna was my first love. She chose your grandfather, and that hurt. But she was kind, and we became dear friends for life.",
                "Marianna and I saved our best seeds every fall. I still sell seeds because a new garden always feels full of hope.",
                "{PAL} likes to visit my market. Caring for this little friend helps me remember Marianna with a smile. {PAL} will always have a warm place here.",
                "Your Petalpals make the village feel happy again. Selling seeds is not just my job now. It is my way of helping new friendships grow.",
                "All five Petalpals are home. Marianna taught me something important: love can change and still stay kind. My love for her became a friendship I kept all my life."
            },
            {
                "Hello! I am Maeve, the village carpenter. Marianna was my best friend from the time we were little. We built funny birdhouses and promised to grow old as neighbors.",
                "We shared berry picnics and silly notes. When one of us felt scared, the other always came to help.",
                "{PAL} feels safe near my workshop. I will build this little friend a cozy shelter. That is what Marianna and I did for anyone who needed a home.",
                "I can hear Petalpals running past my repairs. Their tiny feet remind me of two little girls laughing over a crooked birdhouse.",
                "You made our old home bright again, {PLAYER}. A house is made of wood, but a home is made of family and good friends."
            },
            {
                "Hi! I am Jun. Marianna taught me how to farm. I made lots of mistakes, but she never laughed at me. Her patience helped me find the work I love.",
                "My first crop was a very crooked carrot. Marianna cheered as if I had found treasure. She taught me to keep trying.",
                "{PAL} helps me work in the garden. This friend reminds me that small steps can grow into big dreams. I hope we can learn together.",
                "You care for your Petalpals with patience. That is the heart of farming: do your best, share what you know, and never give up.",
                "Marianna helped me become a farmer. Now you and {PAL} have helped me feel like I belong here. Thank you for being my friend and family."
            },
            {
                "Hello, {PLAYER}! I am {FLIRT}, the garden courier. Marianna put a flower in every delivery. She said a gift should carry a little piece of your heart.",
                "I can see how your first Petalpal follows you. That kind of love makes this farm feel warm. I hope I can become a good friend to you, too.",
                "{PAL} waits for my deliveries. I always bring one extra treat. Seeing you care for this friend makes me want to know you better.",
                "I keep finding reasons to visit. Some are for the garden. Some are because working beside you makes me happy.",
                "You brought every Petalpal home. Marianna's love is still here. I hope our friendship can grow, too. Maybe it can become love when the time is right."
            }
        };

        private bool openingStarted;
        private bool openingComplete;
        private float openingInputReadyAt;
        private bool villagePreview;
        private bool talkKeyHeld;
        private Townsperson nearbyTownsperson;
        private Townsperson speakingTownsperson;
        private int speakingMilestone = -1;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle centeredStyle;
        private GUIStyle nameStyle;
        private GUIStyle buttonStyle;

        public bool OpeningStoryComplete => openingComplete;
        public int OpeningPageCount => 1;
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
                SetNeighborPromptActive(false);
                SetGameplayPaused(true);
                return;
            }

            if (!openingStarted)
            {
                openingStarted = true;
                // The farmer-name screen can confirm with ENTER or SPACE. Give
                // that keypress time to end before the letter accepts input so
                // one press cannot both confirm a name and skip Marianna's letter.
                openingInputReadyAt = Time.unscaledTime + 0.4f;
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
            RefreshResponsiveNeighbor();

            if (!openingComplete)
            {
                SetNeighborPromptActive(false);
                if (Time.unscaledTime >= openingInputReadyAt &&
                    (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                {
                    AdvanceOpening();
                }
                return;
            }

            bool talkDown = Input.GetKey(KeyCode.F);
            bool talkPressed = talkDown && !talkKeyHeld;
            talkKeyHeld = talkDown;

            UpdateNearbyTownsperson();
            if (speakingTownsperson != null)
            {
                SetNeighborPromptActive(false);
                if (talkPressed || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
                {
                    EndConversation();
                }
                return;
            }

            SetNeighborPromptActive(nearbyTownsperson != null);
            if (nearbyTownsperson != null && talkPressed)
            {
                BeginConversation(nearbyTownsperson);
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
                int spriteIndex = i;
                Sprite[] animationFrames = CreateTownFrames(spriteIndex, townsfolkNames[i]);
                Sprite sprite = animationFrames[0];

                GameObject personObject = new GameObject(
                    townsfolkNames[i] + " - " + townsfolkRoles[i],
                    typeof(SpriteRenderer),
                    typeof(BoxCollider2D)
                );
                personObject.transform.SetParent(transform);
                personObject.transform.position = new Vector3(villagePositions[i].x, villagePositions[i].y, 0f);
                SpriteRenderer renderer = personObject.GetComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 19;

                BoxCollider2D collider = personObject.GetComponent<BoxCollider2D>();
                collider.size = new Vector2(0.68f, 0.82f);
                collider.offset = new Vector2(0f, -0.08f);

                townsfolk.Add(new Townsperson
                {
                    Name = townsfolkNames[i],
                    Role = townsfolkRoles[i],
                    Portrait = sprite,
                    AnimationFrames = animationFrames,
                    Renderer = renderer,
                    Transform = personObject.transform,
                    RestPosition = personObject.transform.position,
                    BobOffset = i * 0.7f,
                    Index = i
                });
            }

            RefreshResponsiveNeighbor(true);
        }

        private Sprite[] CreateTownFrames(int spriteIndex, string spriteName)
        {
            Sprite[] frames = new Sprite[3];
            for (int frame = 0; frame < frames.Length; frame++)
            {
                frames[frame] = CreateTownSprite(spriteIndex, frame, spriteName);
            }
            return frames;
        }

        private Sprite CreateTownSprite(int spriteIndex, int frameIndex, string spriteName)
        {
            const int cellSize = 48;
            const int framesPerPerson = 3;
            int cellIndex = spriteIndex * framesPerPerson + frameIndex;
            if (townsfolkSheet == null || townsfolkSheet.width < (cellIndex + 1) * cellSize || townsfolkSheet.height < cellSize)
            {
                return null;
            }

            Sprite sprite = Sprite.Create(
                townsfolkSheet,
                new Rect(cellIndex * cellSize, 0f, cellSize, cellSize),
                new Vector2(0.5f, 0.5f),
                cellSize,
                0,
                SpriteMeshType.FullRect
            );
            string pose = frameIndex == 0 ? "Idle" : frameIndex == 1 ? "Breathe" : "BlinkWave";
            sprite.name = spriteName + "_" + pose + "_VillageSprite";
            return sprite;
        }

        private void RefreshResponsiveNeighbor(bool force = false)
        {
            if (townsfolk.Count < 4 || farmerChoice == null || !farmerChoice.HasChosenFarmer)
            {
                return;
            }

            Townsperson person = townsfolk[3];
            bool selectedKevin = farmerChoice.SelectedFarmer == "Boy";
            string desiredName = selectedKevin ? "Nora" : "Theo";
            int desiredSprite = selectedKevin ? 4 : 3;
            if (!force && person.Name == desiredName)
            {
                return;
            }

            person.Name = desiredName;
            person.Role = "Garden Courier";
            person.AnimationFrames = CreateTownFrames(desiredSprite, desiredName);
            person.Portrait = person.AnimationFrames[0];
            if (person.Renderer != null)
            {
                person.Renderer.sprite = person.Portrait;
            }
            if (person.Transform != null)
            {
                person.Transform.gameObject.name = desiredName + " - Garden Courier";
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

                // A calm breathe frame and a quick blink/wave frame make every
                // villager visibly alive without frantic motion.
                int animationTick = Mathf.FloorToInt((Time.unscaledTime + person.BobOffset) * 4f) % 12;
                int animationFrame = animationTick == 2 || animationTick == 3
                    ? 1
                    : animationTick == 9 ? 2 : 0;
                if (person.Renderer != null
                    && person.AnimationFrames != null
                    && animationFrame < person.AnimationFrames.Length
                    && person.AnimationFrames[animationFrame] != null)
                {
                    person.Renderer.sprite = person.AnimationFrames[animationFrame];
                }

                float bob = Mathf.Sin(Time.unscaledTime * 2.1f + person.BobOffset) * 0.025f;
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

            float closest = 2.05f;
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
            openingComplete = true;
            SetNeighborPromptActive(false);
            SetGameplayPaused(false);
        }

        private void BeginConversation(Townsperson person)
        {
            if (person == null)
            {
                return;
            }

            speakingTownsperson = person;
            speakingMilestone = DialogueMilestoneFor(person);
            SetNeighborPromptActive(false);
            SetGameplayPaused(true);
        }

        private void EndConversation()
        {
            Townsperson finishedPerson = speakingTownsperson;
            bool completedEndingStory = speakingMilestone >= 4;
            if (finishedPerson != null)
            {
                finishedPerson.ConversationsCompleted++;
                if (speakingMilestone == 0)
                {
                    finishedPerson.Introduced = true;
                }
                else if (speakingMilestone == 2)
                {
                    finishedPerson.LinkedMemoryHeard = true;
                }
                else if (speakingMilestone >= 4)
                {
                    finishedPerson.FinalStoryHeard = true;
                }
            }
            speakingTownsperson = null;
            speakingMilestone = -1;
            SetNeighborPromptActive(false);
            SetGameplayPaused(false);
            if (game != null && finishedPerson != null)
            {
                game.NotifyTownspersonConversation(finishedPerson.Name, completedEndingStory);
            }
        }

        private void OnDisable()
        {
            SetNeighborPromptActive(false);
        }

        private void SetNeighborPromptActive(bool active)
        {
            if (game != null)
            {
                game.NeighborPromptActive = active;
            }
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
#if UNITY_WEBGL && !UNITY_EDITOR
            return false;
#else
            string[] prefixes =
            {
                "--petalpals-village-preview=",
                "--petalpals-shop-preview=",
                "--petalpals-inventory-preview=",
                "--petalpals-petaldex-preview="
            };
            foreach (string argument in Environment.GetCommandLineArgs())
            {
                foreach (string prefix in prefixes)
                {
                    if (argument.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            return false;
#endif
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

        private int DialogueMilestoneFor(Townsperson person)
        {
            if (person == null || !person.Introduced)
            {
                return 0;
            }

            if (!person.LinkedMemoryHeard && game != null && game.HasDiscoveredTownsfolkLinkedPetalpal(person.Index))
            {
                return 2;
            }

            if (!person.FinalStoryHeard && game != null && game.DiscoveredPetalpalCount >= 5)
            {
                return 4;
            }

            if (!person.LinkedMemoryHeard)
            {
                return 1;
            }

            return Mathf.Max(1, Mathf.Min(3, CurrentDialogueMilestone()));
        }

        private void OnGUI()
        {
            if (farmerChoice != null && !farmerChoice.HasChosenFarmer)
            {
                return;
            }

            // The completion letter is the final, full-screen interaction. Keep
            // world labels and the nearby-person prompt behind it.
            if (game != null && (game.CompletionLetterOpen || game.HasOpenPanel))
            {
                return;
            }

            GUI.depth = -50;
            BuildStyles();
            ApplyResponsiveFontSizes();

            if (!openingComplete)
            {
                DrawOpeningStory();
                return;
            }

            if (speakingTownsperson != null)
            {
                DrawDialogue(speakingTownsperson);
                return;
            }

            DrawTownsfolkLabels();
            if (nearbyTownsperson != null)
            {
                Rect prompt = PetalpalsGameController.GetActionPromptRect();
                DrawPanel(prompt, new Color32(45, 41, 37, 255), new Color32(215, 201, 165, 248), 4f);
                Rect talkButton = new Rect(prompt.x + 4f, prompt.y + 4f, prompt.width - 8f, prompt.height - 8f);
                if (GUI.Button(talkButton, "F  TALK WITH " + nearbyTownsperson.Name, buttonStyle))
                {
                    BeginConversation(nearbyTownsperson);
                }
            }
        }

        private void DrawOpeningStory()
        {
            Color oldColor = GUI.color;
            GUI.color = new Color32(190, 166, 132, 255);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;

            float width = Mathf.Min(Screen.width - 24f, Screen.height >= 900 ? 1200f : 1120f);
            float height = Mathf.Min(Screen.height - 16f, Screen.height >= 900 ? 820f : 700f);
            Rect letter = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawPanel(letter, new Color32(90, 65, 54, 255), new Color32(246, 237, 216, 255), 9f);

            GUI.Label(new Rect(letter.x + 36f, letter.y + 18f, letter.width - 72f, 54f), "A LETTER FROM GRANDMOTHER MARIANNA", titleStyle);
            DrawPanel(
                new Rect(letter.x + 44f, letter.y + 82f, letter.width - 88f, 2f),
                new Color32(154, 106, 82, 255),
                new Color32(154, 106, 82, 255),
                0f
            );
            float footerY = letter.yMax - 66f;
            Rect body = new Rect(letter.x + 54f, letter.y + 92f, letter.width - 108f, footerY - (letter.y + 92f) - 12f);
            GUI.Label(body, GetOpeningPageText(), bodyStyle);
            if (Time.unscaledTime >= openingInputReadyAt &&
                GUI.Button(new Rect(letter.xMax - 284f, footerY, 240f, 54f), "Begin the farm", buttonStyle))
            {
                AdvanceOpening();
            }
            GUI.Label(new Rect(letter.x + 44f, footerY + 7f, 390f, 40f), "SPACE or ENTER begins the farm", centeredStyle);
        }

        private string GetOpeningPageText()
        {
            string playerName = farmerChoice == null || string.IsNullOrWhiteSpace(farmerChoice.PlayerName)
                ? "grandchild"
                : farmerChoice.PlayerName;
            return OpeningLetter.Replace("{PLAYER}", playerName);
        }

        private void DrawDialogue(Townsperson person)
        {
            float width = Mathf.Min(1060f, Screen.width - 32f);
            float height = Mathf.Min(360f, Screen.height - 32f);
            Rect window = new Rect((Screen.width - width) * 0.5f, Screen.height - height - 22f, width, height);
            DrawPanel(window, new Color32(82, 106, 120, 255), new Color32(238, 233, 218, 252), 6f);
            DrawSprite(new Rect(window.x + 24f, window.y + 52f, 160f, 160f), person.Portrait);
            GUI.Label(new Rect(window.x + 210f, window.y + 22f, window.width - 240f, 42f), person.Name + "  •  " + person.Role, nameStyle);

            int personIndex = Mathf.Max(0, townsfolk.IndexOf(person));
            int milestone = Mathf.Clamp(speakingMilestone, 0, milestoneDialogue.GetLength(1) - 1);
            string line = FormatDialogue(milestoneDialogue[personIndex, milestone], person);
            GUI.Label(new Rect(window.x + 210f, window.y + 72f, window.width - 240f, 205f), line, bodyStyle);
            if (GUI.Button(new Rect(window.xMax - 230f, window.yMax - 62f, 200f, 50f), "CLOSE STORY", buttonStyle))
            {
                EndConversation();
            }
            GUI.Label(new Rect(window.x + 210f, window.yMax - 58f, 410f, 44f), "F / SPACE / ENTER also closes", centeredStyle);
        }

        private string FormatDialogue(string line, Townsperson person)
        {
            string playerName = farmerChoice == null || string.IsNullOrWhiteSpace(farmerChoice.PlayerName)
                ? "farmer"
                : farmerChoice.PlayerName;
            string flirtName = farmerChoice != null && farmerChoice.SelectedFarmer == "Boy" ? "Nora" : "Theo";
            int personIndex = person == null ? 0 : Mathf.Max(0, person.Index);
            string petalpalName = game == null ? "a Petalpal" : game.GetTownsfolkLinkedPetalpalName(personIndex);
            string cropName = game == null ? "crop" : game.GetTownsfolkLinkedCropName(personIndex);
            return (line ?? string.Empty)
                .Replace("{PLAYER}", playerName)
                .Replace("{FLIRT}", flirtName)
                .Replace("{PAL}", petalpalName)
                .Replace("{CROP}", cropName);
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

                Rect label = new Rect(screen.x - 78f, Screen.height - screen.y - 20f, 156f, 40f);
                float overlayTop = game != null && game.IsToastVisible
                    ? PetalpalsGameController.GetToastPanelRect().y
                    : PetalpalsGameController.GetActionPromptRect().y;
                label.y = Mathf.Min(label.y, overlayTop - label.height - 8f);
                label.x = Mathf.Clamp(label.x, 8f, Screen.width - label.width - 8f);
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
                fontSize = 34,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(90, 65, 54, 255) }
            };
            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                wordWrap = true,
                normal = { textColor = new Color32(45, 41, 37, 255) }
            };
            centeredStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 21,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(45, 41, 37, 255) }
            };
            nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 27,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color32(82, 106, 120, 255) }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            ConfigureButtonState(buttonStyle.normal, new Color32(45, 41, 37, 255), new Color32(215, 201, 165, 255));
            ConfigureButtonState(buttonStyle.hover, new Color32(45, 41, 37, 255), new Color32(226, 216, 188, 255));
            ConfigureButtonState(buttonStyle.active, new Color32(45, 41, 37, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(buttonStyle.focused, new Color32(45, 41, 37, 255), new Color32(215, 201, 165, 255));
            ConfigureButtonState(buttonStyle.onNormal, new Color32(45, 41, 37, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(buttonStyle.onHover, new Color32(45, 41, 37, 255), new Color32(207, 216, 217, 255));
            ConfigureButtonState(buttonStyle.onActive, new Color32(45, 41, 37, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(buttonStyle.onFocused, new Color32(45, 41, 37, 255), new Color32(196, 205, 185, 255));

            ConfigureTextStateColors(titleStyle, new Color32(90, 65, 54, 255));
            ConfigureTextStateColors(bodyStyle, new Color32(45, 41, 37, 255));
            ConfigureTextStateColors(centeredStyle, new Color32(45, 41, 37, 255));
            ConfigureTextStateColors(nameStyle, new Color32(82, 106, 120, 255));
        }

        private void ApplyResponsiveFontSizes()
        {
            bool large = Screen.height >= 900;
            titleStyle.fontSize = large ? 38 : 34;
            bodyStyle.fontSize = large ? 27 : 24;
            centeredStyle.fontSize = large ? 23 : 21;
            nameStyle.fontSize = large ? 30 : 27;
            buttonStyle.fontSize = large ? 24 : 22;
        }

        private static void ConfigureTextStateColors(GUIStyle style, Color32 text)
        {
            style.normal.textColor = text;
            style.hover.textColor = text;
            style.active.textColor = text;
            style.focused.textColor = text;
            style.onNormal.textColor = text;
            style.onHover.textColor = text;
            style.onActive.textColor = text;
            style.onFocused.textColor = text;
        }

        private static void ConfigureButtonState(GUIStyleState state, Color32 text, Color32 background)
        {
            state.textColor = text;
            state.background = MakeTexture(background);
        }

        private static Texture2D MakeTexture(Color32 color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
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
