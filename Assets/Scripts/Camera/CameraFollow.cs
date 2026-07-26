using UnityEngine;

namespace Petalpals
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;
        [SerializeField] private Vector2 minimum = new Vector2(-6.5f, -2.5f);
        [SerializeField] private Vector2 maximum = new Vector2(6.5f, 2.5f);

        private Vector3 velocity;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float x = Mathf.Clamp(target.position.x, minimum.x, maximum.x);
            float y = Mathf.Clamp(target.position.y, minimum.y, maximum.y);
            Vector3 desired = new Vector3(x, y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }
    }
}
