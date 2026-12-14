using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Smooth top-down arena camera with gentle mouse look-ahead, boundary clamping, and impact shake.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        public Transform target;
        public float followSmooth = 7.5f;
        public float mouseLookAhead = 1.15f;
        public float orthoSize = 7.4f;

        private Camera cam;
        private float shakeDuration;
        private float shakeMagnitude;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.backgroundColor = new Color(0.14f, 0.11f, 0.10f, 1f);
        }

        public void Shake(float duration, float magnitude)
        {
            shakeDuration = Mathf.Max(shakeDuration, duration);
            shakeMagnitude = Mathf.Max(shakeMagnitude, magnitude);
        }

        private void LateUpdate()
        {
            Vector3 desired = new Vector3(0f, 0f, -10f);

            if (target != null)
            {
                Vector3 focus = target.position;

                if (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing && cam != null)
                {
                    Vector3 mouseScreen = Input.mousePosition;
                    mouseScreen.z = -transform.position.z;
                    Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
                    Vector2 offset = (Vector2)(mouseWorld - focus);
                    offset = Vector2.ClampMagnitude(offset * 0.14f, mouseLookAhead);
                    focus += (Vector3)offset;
                }

                // Keep camera comfortably framed over the Colosseum
                float maxX = Mathf.Max(1.5f, ArenaBuilder.ArenaHalfWidth - 7.5f);
                float maxY = Mathf.Max(1.5f, ArenaBuilder.ArenaHalfHeight - 4.8f);
                focus.x = Mathf.Clamp(focus.x, -maxX, maxX);
                focus.y = Mathf.Clamp(focus.y, -maxY, maxY);

                desired = new Vector3(focus.x, focus.y, -10f);
            }

            Vector3 smoothed = Vector3.Lerp(transform.position, desired, Time.unscaledDeltaTime * followSmooth);

            if (shakeDuration > 0f)
            {
                shakeDuration -= Time.unscaledDeltaTime;
                Vector2 jitter = Random.insideUnitCircle * shakeMagnitude;
                smoothed.x += jitter.x;
                smoothed.y += jitter.y;
                if (shakeDuration <= 0f) shakeMagnitude = 0f;
            }

            transform.position = smoothed;
        }
    }
}
