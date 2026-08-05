using UnityEngine;

namespace Petalpals
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;

        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private Vector2 movementInput;

        public Vector2 MovementInput => movementInput;
        public bool InputEnabled { get; set; } = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (!InputEnabled)
            {
                movementInput = Vector2.zero;
                return;
            }

            float horizontal = 0f;
            float vertical = 0f;

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                horizontal -= 1f;
            }
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                horizontal += 1f;
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                vertical -= 1f;
            }
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                vertical += 1f;
            }

            movementInput = new Vector2(horizontal, vertical);

            if (movementInput.sqrMagnitude > 1f)
            {
                movementInput.Normalize();
            }

            if (spriteRenderer != null && Mathf.Abs(movementInput.x) > 0.01f)
            {
                spriteRenderer.flipX = movementInput.x < 0f;
            }
        }

        private void FixedUpdate()
        {
            if (!InputEnabled)
            {
                body.velocity = Vector2.zero;
                return;
            }

            Vector2 nextPosition = body.position + movementInput * moveSpeed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);
        }

        private void OnDisable()
        {
            movementInput = Vector2.zero;
            if (body != null)
            {
                body.velocity = Vector2.zero;
            }
        }
    }
}
