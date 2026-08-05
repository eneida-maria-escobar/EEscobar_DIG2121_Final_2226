using System;
using System.Collections;
using UnityEngine;

namespace Petalpals
{
    [DefaultExecutionOrder(100)]
    public sealed class FarmerChoiceController : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerPixelAnimator playerAnimator;
        [SerializeField] private Sprite[] boyFrames;
        [SerializeField] private Sprite[] girlFrames;

        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle cardStyle;
        private bool hasChosenFarmer;
        private string pendingFarmer = string.Empty;
        private string pendingName = string.Empty;
        private Sprite[] pendingFrames;

        public bool HasChosenFarmer => hasChosenFarmer;
        public string SelectedFarmer { get; private set; }
        public string PlayerName { get; private set; }

        public void Configure(
            PlayerMovement movement,
            PlayerPixelAnimator animator,
            Sprite[] boyWalkFrames,
            Sprite[] girlWalkFrames
        )
        {
            playerMovement = movement;
            playerAnimator = animator;
            boyFrames = boyWalkFrames;
            girlFrames = girlWalkFrames;
        }

        private void Start()
        {
            hasChosenFarmer = false;
            SelectedFarmer = string.Empty;
            PlayerName = string.Empty;
            if (playerMovement != null)
            {
                playerMovement.InputEnabled = false;
            }

            string previewPath = GetPreviewPath();
            if (!string.IsNullOrWhiteSpace(previewPath))
            {
                StartCoroutine(CaptureInterfacePreview(previewPath));
            }
        }

        private void Update()
        {
            if (hasChosenFarmer)
            {
                return;
            }

            if (!string.IsNullOrEmpty(pendingFarmer))
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    ConfirmFarmer();
                }
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    pendingFarmer = string.Empty;
                    pendingName = string.Empty;
                    pendingFrames = null;
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                ChooseFarmer("Boy", "Kevin", boyFrames);
            }
            else if (Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                ChooseFarmer("Girl", "Eneida", girlFrames);
            }
        }

        private void ChooseFarmer(string choice, string defaultName, Sprite[] frames)
        {
            if (frames == null || frames.Length < 3 || playerAnimator == null)
            {
                return;
            }

            pendingFarmer = choice;
            pendingName = defaultName;
            pendingFrames = frames;
        }

        private void ConfirmFarmer()
        {
            if (pendingFrames == null || pendingFrames.Length < 3 || playerAnimator == null)
            {
                return;
            }

            string fallback = pendingFarmer == "Girl" ? "Eneida" : "Kevin";
            string cleanedName = string.IsNullOrWhiteSpace(pendingName) ? fallback : pendingName.Trim();
            if (cleanedName.Length > 16)
            {
                cleanedName = cleanedName.Substring(0, 16);
            }

            SelectedFarmer = pendingFarmer;
            PlayerName = cleanedName;
            playerAnimator.Configure(pendingFrames[0], pendingFrames[1], pendingFrames[2]);
            hasChosenFarmer = true;
            if (playerMovement != null)
            {
                playerMovement.InputEnabled = true;
            }
        }

        private IEnumerator CaptureInterfacePreview(string outputPath)
        {
            yield return null;
            ChooseFarmer("Girl", "Eneida", girlFrames);
            ConfirmFarmer();
            yield return new WaitForSecondsRealtime(0.35f);
            ScreenCapture.CaptureScreenshot(outputPath);
            yield return new WaitForSecondsRealtime(0.75f);
            Application.Quit();
        }

        private static string GetPreviewPath()
        {
            string[] prefixes = { "--petalpals-preview=", "--petalpals-village-preview=" };
            foreach (string argument in Environment.GetCommandLineArgs())
            {
                foreach (string prefix in prefixes)
                {
                    if (argument.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        return argument.Substring(prefix.Length).Trim('"');
                    }
                }
            }

            return string.Empty;
        }

        private void OnGUI()
        {
            if (hasChosenFarmer)
            {
                return;
            }

            BuildStyles();
            Color oldColor = GUI.color;
            GUI.color = new Color(0.08f, 0.12f, 0.12f, 0.94f);
            GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), string.Empty);
            GUI.color = oldColor;

            float width = Mathf.Min(760f, Screen.width - 40f);
            float height = Mathf.Min(520f, Screen.height - 40f);
            Rect window = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            GUI.Box(window, string.Empty);

            if (!string.IsNullOrEmpty(pendingFarmer))
            {
                DrawNameStep(window);
                return;
            }

            GUI.Label(new Rect(window.x + 20f, window.y + 22f, window.width - 40f, 46f), "CHOOSE YOUR FARMER", titleStyle);
            GUI.Label(
                new Rect(window.x + 40f, window.y + 70f, window.width - 80f, 52f),
                "Choose Kevin or Eneida. You can keep the default name or type your own before the adventure begins.",
                subtitleStyle
            );

            float cardWidth = Mathf.Min(280f, (window.width - 90f) * 0.5f);
            Rect boyCard = new Rect(window.x + 35f, window.y + 135f, cardWidth, 310f);
            Rect girlCard = new Rect(window.xMax - 35f - cardWidth, window.y + 135f, cardWidth, 310f);
            DrawChoiceCard(boyCard, "KEVIN", "B or 1", boyFrames, "Denim cap, moss scarf, field jacket, and a little backpack", true);
            DrawChoiceCard(girlCard, "ENEIDA", "G or 2", girlFrames, "Sage headband, long walnut hair, cream shirt, and denim satchel", false);
        }

        private void DrawNameStep(Rect window)
        {
            bool girl = pendingFarmer == "Girl";
            Sprite[] frames = girl ? girlFrames : boyFrames;
            GUI.Label(new Rect(window.x + 20f, window.y + 24f, window.width - 40f, 46f), "NAME YOUR FARMER", titleStyle);
            GUI.Label(
                new Rect(window.x + 70f, window.y + 72f, window.width - 140f, 48f),
                "This is your one chance to choose a name. After you confirm, the name stays for the rest of the game.",
                subtitleStyle
            );

            if (frames != null && frames.Length > 0)
            {
                DrawSprite(new Rect(window.x + 70f, window.y + 140f, 176f, 176f), frames[0]);
            }

            GUI.Label(new Rect(window.x + 280f, window.y + 145f, window.width - 340f, 32f), "Farmer name", cardStyle);
            GUI.SetNextControlName("FarmerNameField");
            pendingName = GUI.TextField(
                new Rect(window.x + 280f, window.y + 188f, window.width - 350f, 48f),
                pendingName ?? string.Empty,
                16
            );
            GUI.Label(
                new Rect(window.x + 280f, window.y + 244f, window.width - 350f, 50f),
                "Default: " + (girl ? "Eneida" : "Kevin") + "  •  Maximum 16 letters",
                subtitleStyle
            );

            if (GUI.Button(new Rect(window.x + 280f, window.y + 314f, 196f, 48f), "Confirm forever"))
            {
                ConfirmFarmer();
            }
            if (GUI.Button(new Rect(window.x + 492f, window.y + 314f, 150f, 48f), "Go back"))
            {
                pendingFarmer = string.Empty;
                pendingName = string.Empty;
                pendingFrames = null;
            }
            GUI.Label(new Rect(window.x + 260f, window.yMax - 74f, window.width - 300f, 32f), "ENTER confirms  •  ESC goes back", subtitleStyle);
        }

        private void DrawChoiceCard(
            Rect card,
            string heading,
            string shortcut,
            Sprite[] frames,
            string description,
            bool boy
        )
        {
            Color previousBackground = GUI.backgroundColor;
            GUI.backgroundColor = boy ? new Color32(82, 106, 120, 255) : new Color32(99, 112, 74, 255);
            GUI.Box(card, string.Empty);
            GUI.backgroundColor = previousBackground;

            GUI.Label(new Rect(card.x + 10f, card.y + 14f, card.width - 20f, 34f), heading, cardStyle);
            if (frames != null && frames.Length > 0)
            {
                DrawSprite(new Rect(card.x + card.width * 0.5f - 72f, card.y + 58f, 144f, 144f), frames[0]);
            }
            GUI.Label(new Rect(card.x + 20f, card.y + 207f, card.width - 40f, 48f), description, subtitleStyle);

            if (GUI.Button(new Rect(card.x + 30f, card.yMax - 54f, card.width - 60f, 38f), "Choose  [" + shortcut + "]"))
            {
                ChooseFarmer(boy ? "Boy" : "Girl", boy ? "Kevin" : "Eneida", boy ? boyFrames : girlFrames);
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
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(238, 233, 218, 255) }
            };
            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            cardStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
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
