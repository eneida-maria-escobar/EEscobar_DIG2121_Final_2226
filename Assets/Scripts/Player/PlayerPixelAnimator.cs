using UnityEngine;

namespace Petalpals
{
    [RequireComponent(typeof(SpriteRenderer), typeof(PlayerMovement))]
    public sealed class PlayerPixelAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite walkSpriteA;
        [SerializeField] private Sprite walkSpriteB;
        [SerializeField, Min(0.05f)] private float frameDuration = 0.14f;

        private PlayerMovement movement;
        private SpriteRenderer spriteRenderer;
        private float frameTimer;
        private bool alternateFrame;

        public void Configure(Sprite idle, Sprite walkA, Sprite walkB)
        {
            idleSprite = idle;
            walkSpriteA = walkA;
            walkSpriteB = walkB;

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = idleSprite;
            }
        }

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (movement == null || movement.MovementInput.sqrMagnitude < 0.01f)
            {
                frameTimer = 0f;
                alternateFrame = false;
                spriteRenderer.sprite = idleSprite;
                return;
            }

            frameTimer += Time.deltaTime;
            if (frameTimer >= frameDuration)
            {
                frameTimer -= frameDuration;
                alternateFrame = !alternateFrame;
            }

            spriteRenderer.sprite = alternateFrame ? walkSpriteA : walkSpriteB;
        }
    }
}
