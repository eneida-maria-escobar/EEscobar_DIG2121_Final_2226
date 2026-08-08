using UnityEngine;

namespace Petalpals
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;
        [SerializeField] private Vector2 minimum = new Vector2(-6.5f, -2.5f);
        [SerializeField] private Vector2 maximum = new Vector2(6.5f, 2.5f);
        [SerializeField] private bool reserveBottomHudArea = true;

        private Vector3 velocity;
        private Camera followCamera;

        private void Awake()
        {
            followCamera = GetComponent<Camera>();
            ApplyGameplayViewport();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void LateUpdate()
        {
            ApplyGameplayViewport();

            if (target == null)
            {
                return;
            }

            float x = Mathf.Clamp(target.position.x, minimum.x, maximum.x);
            float y = Mathf.Clamp(target.position.y, minimum.y, maximum.y);
            Vector3 desired = new Vector3(x, y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }

        private void ApplyGameplayViewport()
        {
            if (followCamera == null)
            {
                followCamera = GetComponent<Camera>();
            }

            if (followCamera == null)
            {
                return;
            }

            if (!reserveBottomHudArea)
            {
                followCamera.rect = new Rect(0f, 0f, 1f, 1f);
                return;
            }

            // Keep the playable farm fully above the same responsive HUD height
            // used by every action, toast, and speech-bubble layout.
            float bottomBarHeight = PetalpalsGameController.GetBottomHudHeight();
            float reservedPixels = bottomBarHeight + 10f;
            float reservedNormalized = Mathf.Clamp(reservedPixels / Mathf.Max(1f, Screen.height), 0f, 0.48f);
            followCamera.rect = new Rect(0f, reservedNormalized, 1f, 1f - reservedNormalized);
        }
    }
}
