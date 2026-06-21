using UnityEngine;

namespace DancingLine.Core
{
    public class CameraFollower : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset;
        public float lerpSpeed = 12f;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                desiredPosition,
                lerpSpeed * Time.deltaTime
            );
        }
    }
}