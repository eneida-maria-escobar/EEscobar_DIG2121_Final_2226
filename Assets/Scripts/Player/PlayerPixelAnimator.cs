using UnityEngine;

namespace Petalpals
{
    [RequireComponent(typeof(SpriteRenderer), typeof(PlayerMovement))]
    public sealed class PlayerPixelAnimator : MonoBehaviour
    {
        private const int FramesPerDirection = 3;
        private const int DownDirection = 0;
        private const int UpDirection = 1;
        private const int SideDirection = 2;

        [SerializeField] private Sprite[] directionFrames;
        [SerializeField, Min(0.05f)] private float frameDuration = 0.14f;

        private PlayerMovement movement;
        private SpriteRenderer spriteRenderer;
        private float frameTimer;
        private bool alternateFrame;
        private int facingDirection = DownDirection;

        public void Configure(Sprite[] frames)
        {
            directionFrames = frames;
            facingDirection = DownDirection;

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = false;
                spriteRenderer.sprite = GetFrame(DownDirection, 0);
            }
        }

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            Vector2 input = movement == null ? Vector2.zero : movement.MovementInput;
            if (input.sqrMagnitude < 0.01f)
            {
                frameTimer = 0f;
                alternateFrame = false;
                spriteRenderer.sprite = GetFrame(facingDirection, 0);
                return;
            }

            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                facingDirection = SideDirection;
                spriteRenderer.flipX = input.x < 0f;
            }
            else
            {
                facingDirection = input.y > 0f ? UpDirection : DownDirection;
                spriteRenderer.flipX = false;
            }

            frameTimer += Time.deltaTime;
            if (frameTimer >= frameDuration)
            {
                frameTimer -= frameDuration;
                alternateFrame = !alternateFrame;
            }

            spriteRenderer.sprite = GetFrame(facingDirection, alternateFrame ? 1 : 2);
        }

        private Sprite GetFrame(int direction, int frame)
        {
            int index = direction * FramesPerDirection + frame;
            if (directionFrames != null && index >= 0 && index < directionFrames.Length && directionFrames[index] != null)
            {
                return directionFrames[index];
            }

            return directionFrames != null && directionFrames.Length > 0 ? directionFrames[0] : null;
        }
    }
}
