using UnityEngine;

namespace Petalpals
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PetalpalCompanion : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite runSprite;
        [SerializeField] private Vector2 minimum = new Vector2(-9.2f, -4.8f);
        [SerializeField] private Vector2 maximum = new Vector2(9.2f, 2.8f);
        [SerializeField] private float moveSpeed = 1.55f;
        [SerializeField] private float chatterDistance = 1.85f;

        private Vector2 target;
        private float waitTimer;
        private float frameTimer;
        private bool secondFrame;
        private float bobOffset;
        private Rigidbody2D body;
        private Transform farmer;
        private PetalpalsGameController game;
        private string displayName = "Petalpal";
        private string chatter = "Pip-pip!";
        private bool farmerNearby;
        private GUIStyle chatterStyle;
        private float chatterTimer;
        private float chatterCooldown;
        private bool lifelongFarmerFriend;
        private static PetalpalCompanion activeSpeaker;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.bodyType = RigidbodyType2D.Kinematic;
                body.gravityScale = 0f;
                body.freezeRotation = true;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                body.useFullKinematicContacts = true;
            }
        }

        public void Configure(
            Sprite idle,
            Sprite running,
            Vector2 spawnPosition,
            Transform farmerTransform,
            string petalpalName,
            string chatterText,
            bool stayNearFarmer = false,
            PetalpalsGameController gameController = null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }
            idleSprite = idle;
            runSprite = running != null ? running : idle;
            farmer = farmerTransform;
            game = gameController;
            displayName = string.IsNullOrWhiteSpace(petalpalName) ? "Petalpal" : petalpalName;
            chatter = string.IsNullOrWhiteSpace(chatterText) ? "Pip-pip!" : chatterText;
            lifelongFarmerFriend = stayNearFarmer;
            transform.position = new Vector3(spawnPosition.x, spawnPosition.y, 0f);
            bobOffset = Random.Range(0f, Mathf.PI * 2f);
            chatterCooldown = Random.Range(0.15f, 0.65f);

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = idleSprite;
                spriteRenderer.sortingOrder = 18;
            }

            ChooseNewTarget();
        }

        private void Update()
        {
            farmerNearby = farmer != null
                && Vector2.Distance(transform.position, farmer.position) <= chatterDistance;
            UpdateChatter();

            if (lifelongFarmerFriend
                && farmer != null
                && Vector2.Distance(transform.position, farmer.position) > 3.4f)
            {
                waitTimer = 0f;
                ChooseNewTarget();
            }

            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                SetAnimatedSprite(false);
                BobGently();
                return;
            }

            SetAnimatedSprite(true);
            BobGently();
        }

        private void FixedUpdate()
        {
            if (body == null || waitTimer > 0f)
            {
                return;
            }

            Vector2 current = body.position;
            float speed = lifelongFarmerFriend && farmer != null
                && Vector2.Distance(current, farmer.position) > 2.8f
                    ? moveSpeed * 1.65f
                    : moveSpeed;
            Vector2 next = Vector2.MoveTowards(current, target, speed * Time.fixedDeltaTime);
            body.MovePosition(next);

            if (spriteRenderer != null && Mathf.Abs(target.x - current.x) > 0.03f)
            {
                spriteRenderer.flipX = target.x < current.x;
            }

            if (Vector2.Distance(next, target) < 0.08f)
            {
                waitTimer = Random.Range(0.45f, 1.35f);
                ChooseNewTarget();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            waitTimer = Random.Range(0.18f, 0.42f);
            ChooseNewTarget();
        }

        private void SetAnimatedSprite(bool moving)
        {
            if (spriteRenderer == null)
            {
                return;
            }

            if (!moving)
            {
                spriteRenderer.sprite = idleSprite;
                return;
            }

            frameTimer += Time.deltaTime;
            if (frameTimer >= 0.16f)
            {
                frameTimer = 0f;
                secondFrame = !secondFrame;
            }

            spriteRenderer.sprite = secondFrame ? runSprite : idleSprite;
        }

        private void BobGently()
        {
            float scale = 1f + Mathf.Sin(Time.time * 5.5f + bobOffset) * 0.035f;
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        private void OnGUI()
        {
            if (!farmerNearby
                || activeSpeaker != this
                || chatterTimer <= 0f
                || Camera.main == null
                || (game != null && game.BlocksWorldOverlays))
            {
                return;
            }

            if (chatterStyle == null)
            {
                chatterStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 24,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true
                };
                Color32 ink = new Color32(45, 41, 37, 255);
                chatterStyle.normal.textColor = ink;
                chatterStyle.hover.textColor = ink;
                chatterStyle.active.textColor = ink;
                chatterStyle.focused.textColor = ink;
                chatterStyle.onNormal.textColor = ink;
                chatterStyle.onHover.textColor = ink;
                chatterStyle.onActive.textColor = ink;
                chatterStyle.onFocused.textColor = ink;
            }
            chatterStyle.fontSize = Screen.height >= 900 ? 27 : 24;

            Vector3 screen = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.95f);
            if (screen.z <= 0f)
            {
                return;
            }

            int previousDepth = GUI.depth;
            GUI.depth = -100;

            const float bubbleWidth = 240f;
            const float bubbleHeight = 84f;
            float bounce = Mathf.Sin(Time.unscaledTime * 5f + bobOffset) * 4f;
            float bubbleX = Mathf.Clamp(screen.x - bubbleWidth * 0.5f, 8f, Screen.width - bubbleWidth - 8f);
            float maximumBubbleY = Mathf.Max(
                8f,
                PetalpalsGameController.GetToastPanelRect().y - bubbleHeight - 16f
            );
            float bubbleY = Mathf.Clamp(Screen.height - screen.y - 94f + bounce, 8f, maximumBubbleY);
            Rect bubble = new Rect(bubbleX, bubbleY, bubbleWidth, bubbleHeight);
            DrawBubblePanel(bubble);
            GUI.Label(
                new Rect(bubble.x + 10f, bubble.y + 7f, bubble.width - 20f, bubble.height - 14f),
                displayName + "\n" + chatter,
                chatterStyle
            );
            GUI.depth = previousDepth;
        }

        private static void DrawBubblePanel(Rect bubble)
        {
            Color oldColor = GUI.color;
            GUI.color = new Color32(90, 65, 54, 255);
            GUI.DrawTexture(bubble, Texture2D.whiteTexture);
            GUI.color = new Color32(255, 253, 246, 255);
            GUI.DrawTexture(new Rect(bubble.x + 4f, bubble.y + 4f, bubble.width - 8f, bubble.height - 8f), Texture2D.whiteTexture);

            Rect tailBorder = new Rect(bubble.center.x - 8f, bubble.yMax - 1f, 16f, 11f);
            GUI.color = new Color32(90, 65, 54, 255);
            GUI.DrawTexture(tailBorder, Texture2D.whiteTexture);
            GUI.color = new Color32(255, 253, 246, 255);
            GUI.DrawTexture(new Rect(tailBorder.x + 4f, tailBorder.y, tailBorder.width - 8f, tailBorder.height - 4f), Texture2D.whiteTexture);
            GUI.color = oldColor;
        }

        private void UpdateChatter()
        {
            if (!farmerNearby)
            {
                chatterTimer = 0f;
                chatterCooldown = Mathf.Min(chatterCooldown, 0.35f);
                if (activeSpeaker == this)
                {
                    activeSpeaker = null;
                }
                return;
            }

            if (chatterTimer > 0f)
            {
                chatterTimer -= Time.unscaledDeltaTime;
                if (chatterTimer <= 0f)
                {
                    activeSpeaker = null;
                    chatterCooldown = Random.Range(8f, 14f);
                }
                return;
            }

            chatterCooldown -= Time.unscaledDeltaTime;
            if (chatterCooldown <= 0f && activeSpeaker == null)
            {
                activeSpeaker = this;
                chatterTimer = Random.Range(1.6f, 2.2f);
            }
        }

        private void OnDestroy()
        {
            if (activeSpeaker == this)
            {
                activeSpeaker = null;
            }
        }

        private void ChooseNewTarget()
        {
            Vector2 current = lifelongFarmerFriend && farmer != null
                ? (Vector2)farmer.position
                : (Vector2)transform.position;
            Vector2 direction = Random.insideUnitCircle.normalized;
            float distance = lifelongFarmerFriend ? Random.Range(0.9f, 2.1f) : Random.Range(1.6f, 4.2f);
            target = current + direction * distance;
            target.x = Mathf.Clamp(target.x, minimum.x, maximum.x);
            target.y = Mathf.Clamp(target.y, minimum.y, maximum.y);
        }
    }
}
