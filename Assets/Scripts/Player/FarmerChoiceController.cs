using System;
using System.Collections;
using UnityEngine;

namespace Petalpals
{
    [DefaultExecutionOrder(100)]
    public sealed class FarmerChoiceController : MonoBehaviour
    {
        private enum PreviewMode
        {
            Standard,
            FarmerChoice,
            Ending
        }

        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerPixelAnimator playerAnimator;
        [SerializeField] private Sprite[] boyFrames;
        [SerializeField] private Sprite[] girlFrames;

        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle cardStyle;
        private GUIStyle buttonStyle;
        private GUIStyle textFieldStyle;
        private bool stylesUseLargeLayout;
        private bool stylesBuilt;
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

#if !UNITY_WEBGL || UNITY_EDITOR
            string previewPath = GetPreviewPath();
            if (!string.IsNullOrWhiteSpace(previewPath))
            {
                StartCoroutine(CaptureInterfacePreview(previewPath, GetPreviewMode()));
            }
#endif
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
            if (frames == null || frames.Length < 9 || playerAnimator == null)
            {
                return;
            }

            pendingFarmer = choice;
            pendingName = defaultName;
            pendingFrames = frames;
        }

        private void ConfirmFarmer()
        {
            if (pendingFrames == null || pendingFrames.Length < 9 || playerAnimator == null)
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
            playerAnimator.Configure(pendingFrames);
            hasChosenFarmer = true;
            if (playerMovement != null)
            {
                playerMovement.InputEnabled = true;
            }
        }

#if !UNITY_WEBGL || UNITY_EDITOR
        private IEnumerator CaptureInterfacePreview(string outputPath, PreviewMode previewMode)
        {
            yield return null;

            // This mode intentionally leaves pendingFarmer, SelectedFarmer, and
            // PlayerName untouched so the capture proves the real first screen.
            if (previewMode == PreviewMode.FarmerChoice)
            {
                yield return new WaitForSecondsRealtime(0.35f);
                ScreenCapture.CaptureScreenshot(outputPath);
                yield return new WaitForSecondsRealtime(0.75f);
                Application.Quit();
                yield break;
            }

            ChooseFarmer("Girl", "Eneida", girlFrames);
            ConfirmFarmer();

            if (previewMode == PreviewMode.Ending)
            {
                PetalpalsGameController game = FindObjectOfType<PetalpalsGameController>();
                if (game == null || !game.TryPrepareEndingPreview())
                {
                    Debug.LogError("[PETALPALS] Ending preview could not prepare the verified five-Petalpal, four-memory completion state.");
                    Application.Quit();
                    yield break;
                }
            }

            yield return new WaitForSecondsRealtime(0.35f);
            ScreenCapture.CaptureScreenshot(outputPath);
            yield return new WaitForSecondsRealtime(0.75f);
            Application.Quit();
        }

        private static PreviewMode GetPreviewMode()
        {
            foreach (string argument in Environment.GetCommandLineArgs())
            {
                if (argument.StartsWith("--petalpals-choice-preview=", StringComparison.OrdinalIgnoreCase))
                {
                    return PreviewMode.FarmerChoice;
                }
                if (argument.StartsWith("--petalpals-ending-preview=", StringComparison.OrdinalIgnoreCase))
                {
                    return PreviewMode.Ending;
                }
            }

            return PreviewMode.Standard;
        }

        private static string GetPreviewPath()
        {
            string[] prefixes =
            {
                "--petalpals-preview=",
                "--petalpals-village-preview=",
                "--petalpals-shop-preview=",
                "--petalpals-inventory-preview=",
                "--petalpals-petaldex-preview=",
                "--petalpals-choice-preview=",
                "--petalpals-ending-preview="
            };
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
#endif

        private void OnGUI()
        {
            if (hasChosenFarmer)
            {
                return;
            }

            BuildStyles();
            Color oldColor = GUI.color;
            GUI.color = new Color32(190, 166, 132, 255);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;

            bool largeLayout = Screen.height >= 900f;
            float width = Mathf.Min(largeLayout ? 1100f : 1040f, Screen.width - 24f);
            float height = Mathf.Min(largeLayout ? 720f : 680f, Screen.height - 20f);
            Rect window = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            DrawPanel(window, new Color32(90, 65, 54, 255), new Color32(238, 229, 207, 255), 8f);

            if (!string.IsNullOrEmpty(pendingFarmer))
            {
                DrawNameStep(window);
                return;
            }

            GUI.Label(new Rect(window.x + 20f, window.y + 20f, window.width - 40f, 54f), "CHOOSE YOUR FARMER", titleStyle);
            GUI.Label(
                new Rect(window.x + 64f, window.y + 76f, window.width - 128f, 68f),
                "Choose Kevin or Eneida. You can keep the default name or type your own before the adventure begins.",
                subtitleStyle
            );

            float cardWidth = Mathf.Min(400f, (window.width - 140f) * 0.5f);
            float cardHeight = window.height - 178f;
            Rect boyCard = new Rect(window.x + 60f, window.y + 154f, cardWidth, cardHeight);
            Rect girlCard = new Rect(window.xMax - 60f - cardWidth, window.y + 154f, cardWidth, cardHeight);
            DrawChoiceCard(boyCard, "KEVIN", "B or 1", boyFrames, true);
            DrawChoiceCard(girlCard, "ENEIDA", "G or 2", girlFrames, false);
        }

        private void DrawNameStep(Rect window)
        {
            bool girl = pendingFarmer == "Girl";
            Sprite[] frames = girl ? girlFrames : boyFrames;
            GUI.Label(new Rect(window.x + 20f, window.y + 22f, window.width - 40f, 54f), "NAME YOUR FARMER", titleStyle);
            GUI.Label(
                new Rect(window.x + 72f, window.y + 78f, window.width - 144f, 66f),
                "This is your one chance to choose a name. After you confirm, the name stays for the rest of the game.",
                subtitleStyle
            );

            float portraitSize = Mathf.Min(192f, window.width * 0.24f);
            if (frames != null && frames.Length > 0)
            {
                DrawSprite(new Rect(window.x + 62f, window.y + 160f, portraitSize, portraitSize), frames[0]);
            }

            float contentX = window.x + 92f + portraitSize;
            float contentWidth = window.xMax - 58f - contentX;
            GUI.Label(new Rect(contentX, window.y + 160f, contentWidth, 38f), "Farmer name", cardStyle);
            GUI.SetNextControlName("FarmerNameField");
            pendingName = GUI.TextField(
                new Rect(contentX, window.y + 206f, contentWidth, 58f),
                pendingName ?? string.Empty,
                16,
                textFieldStyle
            );
            GUI.Label(
                new Rect(contentX, window.y + 274f, contentWidth, 58f),
                "Default: " + (girl ? "Eneida" : "Kevin") + "  •  Maximum 16 letters",
                subtitleStyle
            );

            float confirmWidth = Mathf.Min(236f, contentWidth * 0.55f);
            float buttonGap = 16f;
            float backWidth = Mathf.Max(150f, contentWidth - confirmWidth - buttonGap);
            if (GUI.Button(new Rect(contentX, window.y + 348f, confirmWidth, 56f), "Confirm forever", buttonStyle))
            {
                ConfirmFarmer();
            }
            if (GUI.Button(new Rect(contentX + confirmWidth + buttonGap, window.y + 348f, backWidth, 56f), "Go back", buttonStyle))
            {
                pendingFarmer = string.Empty;
                pendingName = string.Empty;
                pendingFrames = null;
            }
            GUI.Label(new Rect(contentX, window.yMax - 78f, contentWidth, 42f), "ENTER confirms  •  ESC goes back", subtitleStyle);
        }

        private void DrawChoiceCard(
            Rect card,
            string heading,
            string shortcut,
            Sprite[] frames,
            bool boy
        )
        {
            DrawPanel(
                card,
                boy ? new Color32(72, 91, 99, 255) : new Color32(85, 102, 72, 255),
                boy ? new Color32(207, 216, 217, 255) : new Color32(214, 220, 196, 255),
                6f
            );

            GUI.Label(new Rect(card.x + 10f, card.y + 14f, card.width - 20f, 44f), heading, cardStyle);
            if (frames != null && frames.Length > 0)
            {
                // 48px source art at an exact 4x scale stays crisp and avoids
                // the harsh, uneven enlargement that made earlier faces uncanny.
                float spriteSize = Mathf.Min(192f, card.width - 80f);
                DrawSprite(new Rect(card.x + (card.width - spriteSize) * 0.5f, card.y + 66f, spriteSize, spriteSize), frames[0]);
            }
            GUI.Label(
                new Rect(card.x + 20f, card.y + 300f, card.width - 40f, 42f),
                "Default name: " + heading,
                subtitleStyle
            );

            if (GUI.Button(new Rect(card.x + 30f, card.yMax - 68f, card.width - 60f, 52f), "Choose  [" + shortcut + "]", buttonStyle))
            {
                ChooseFarmer(boy ? "Boy" : "Girl", boy ? "Kevin" : "Eneida", boy ? boyFrames : girlFrames);
            }
        }

        private void BuildStyles()
        {
            bool useLargeLayout = Screen.height >= 900f;
            if (stylesBuilt && stylesUseLargeLayout == useLargeLayout && titleStyle != null)
            {
                return;
            }

            stylesBuilt = true;
            stylesUseLargeLayout = useLargeLayout;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 38,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(72, 52, 48, 255) }
            };
            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = new Color32(63, 49, 55, 255) }
            };
            cardStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(63, 49, 55, 255) }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                padding = new RectOffset(8, 8, 6, 6)
            };
            ConfigureButtonState(buttonStyle.normal, new Color32(72, 52, 48, 255), new Color32(215, 201, 165, 255));
            ConfigureButtonState(buttonStyle.hover, new Color32(72, 52, 48, 255), new Color32(226, 216, 188, 255));
            ConfigureButtonState(buttonStyle.active, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(buttonStyle.focused, new Color32(72, 52, 48, 255), new Color32(215, 201, 165, 255));
            ConfigureButtonState(buttonStyle.onNormal, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(buttonStyle.onHover, new Color32(72, 52, 48, 255), new Color32(207, 216, 217, 255));
            ConfigureButtonState(buttonStyle.onActive, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));
            ConfigureButtonState(buttonStyle.onFocused, new Color32(72, 52, 48, 255), new Color32(196, 205, 185, 255));

            textFieldStyle = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 26,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(12, 12, 6, 6)
            };
            textFieldStyle.normal.textColor = new Color32(45, 41, 37, 255);
            textFieldStyle.hover.textColor = new Color32(45, 41, 37, 255);
            textFieldStyle.focused.textColor = new Color32(45, 41, 37, 255);
            textFieldStyle.active.textColor = new Color32(45, 41, 37, 255);

            ConfigureTextStateColors(titleStyle, new Color32(72, 52, 48, 255));
            ConfigureTextStateColors(subtitleStyle, new Color32(63, 49, 55, 255));
            ConfigureTextStateColors(cardStyle, new Color32(63, 49, 55, 255));
            ConfigureTextStateColors(textFieldStyle, new Color32(45, 41, 37, 255));

            if (useLargeLayout)
            {
                titleStyle.fontSize = 42;
                subtitleStyle.fontSize = 24;
                cardStyle.fontSize = 28;
                buttonStyle.fontSize = 24;
                textFieldStyle.fontSize = 28;
            }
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
            GUI.DrawTexture(
                new Rect(rect.x + borderSize, rect.y + borderSize, rect.width - borderSize * 2f, rect.height - borderSize * 2f),
                Texture2D.whiteTexture
            );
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
