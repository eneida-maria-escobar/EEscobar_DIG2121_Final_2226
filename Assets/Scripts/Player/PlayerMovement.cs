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

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            movementInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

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
            Vector2 nextPosition = body.position + movementInput * moveSpeed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);
        }
    }
}
