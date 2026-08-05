using UnityEngine;

namespace Petalpals
{
    public sealed class PetalpalCompanion : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite runSprite;
        [SerializeField] private Vector2 minimum = new Vector2(-9.2f, -4.8f);
        [SerializeField] private Vector2 maximum = new Vector2(9.2f, 4.7f);
        [SerializeField] private float moveSpeed = 1.55f;

        private Vector2 target;
        private float waitTimer;
        private float frameTimer;
        private bool secondFrame;
        private float bobOffset;

        public void Configure(Sprite idle, Sprite running, Vector2 spawnPosition)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            idleSprite = idle;
            runSprite = running != null ? running : idle;
            transform.position = new Vector3(spawnPosition.x, spawnPosition.y, 0f);
            bobOffset = Random.Range(0f, Mathf.PI * 2f);

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = idleSprite;
                spriteRenderer.sortingOrder = 18;
            }

            ChooseNewTarget();
        }

        private void Update()
        {
            Vector2 current = transform.position;
            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                SetAnimatedSprite(false);
                BobGently();
                return;
            }

            Vector2 next = Vector2.MoveTowards(current, target, moveSpeed * Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, 0f);
            SetAnimatedSprite(true);
            BobGently();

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

        private void ChooseNewTarget()
        {
            Vector2 current = transform.position;
            Vector2 direction = Random.insideUnitCircle.normalized;
            float distance = Random.Range(1.6f, 4.2f);
            target = current + direction * distance;
            target.x = Mathf.Clamp(target.x, minimum.x, maximum.x);
            target.y = Mathf.Clamp(target.y, minimum.y, maximum.y);
        }
    }
}
