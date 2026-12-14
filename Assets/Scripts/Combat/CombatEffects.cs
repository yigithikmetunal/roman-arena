using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Lightweight procedural particle bursts and world-space floating combat text.
    /// </summary>
    public static class CombatEffects
    {
        public static void SpawnBurst(Vector3 position, Color color, int count = 8, float speed = 4f)
        {
            for (int i = 0; i < count; i++)
            {
                var p = new GameObject("FxParticle");
                p.transform.position = position;

                var sr = p.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralSprites.ParticleCircleSprite;
                sr.color = color;
                sr.sortingOrder = 14;

                var mover = p.AddComponent<SimpleParticleMover>();
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float spd = speed * Random.Range(0.45f, 1.15f);
                Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spd;
                float size = Random.Range(0.11f, 0.24f);
                float life = Random.Range(0.22f, 0.45f);
                mover.Initialize(vel, size, life, color);
            }
        }

        public static void SpawnRingTelegraph(Vector3 position, Color color, float duration, float maxScale = 1.4f)
        {
            var go = new GameObject("SpawnTelegraph");
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.RingSprite;
            sr.color = color;
            sr.sortingOrder = 2;

            var anim = go.AddComponent<RingPulseEffect>();
            anim.Initialize(duration, maxScale, color);
        }

        public static void SpawnFloatingText(Vector3 position, string message, Color color, float scale = 1f)
        {
            var go = new GameObject("FloatingText");
            go.transform.position = position;

            var tm = go.AddComponent<TextMesh>();
            tm.text = message;
            tm.fontSize = 36;
            tm.characterSize = 0.085f * scale;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontStyle = FontStyle.Bold;
            tm.color = color;

            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingOrder = 22;
            }

            var floater = go.AddComponent<FloatingTextMover>();
            floater.Initialize(color);
        }
    }

    internal class SimpleParticleMover : MonoBehaviour
    {
        private Vector2 velocity;
        private float lifetime;
        private float elapsed;
        private float initialScale;
        private Color baseColor;
        private SpriteRenderer sr;

        public void Initialize(Vector2 vel, float size, float life, Color color)
        {
            velocity = vel;
            initialScale = size;
            lifetime = life;
            baseColor = color;
            sr = GetComponent<SpriteRenderer>();
            transform.localScale = Vector3.one * initialScale;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            float t = elapsed / lifetime;
            transform.position += (Vector3)(velocity * Time.deltaTime);
            velocity *= Mathf.Clamp01(1f - Time.deltaTime * 5.5f);

            float scale = Mathf.Lerp(initialScale, 0.02f, t);
            transform.localScale = Vector3.one * scale;

            if (sr != null)
            {
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - t));
            }
        }
    }

    internal class RingPulseEffect : MonoBehaviour
    {
        private float duration;
        private float elapsed;
        private float maxScale;
        private Color baseColor;
        private SpriteRenderer sr;

        public void Initialize(float dur, float maxScl, Color color)
        {
            duration = Mathf.Max(0.1f, dur);
            maxScale = maxScl;
            baseColor = color;
            sr = GetComponent<SpriteRenderer>();
            transform.localScale = Vector3.one * 0.25f;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= duration)
            {
                Destroy(gameObject);
                return;
            }

            float t = elapsed / duration;
            float scale = Mathf.Lerp(0.35f, maxScale, t);
            transform.localScale = Vector3.one * scale;

            if (sr != null)
            {
                float alpha = Mathf.Sin(t * Mathf.PI) * baseColor.a;
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            }
        }
    }

    internal class FloatingTextMover : MonoBehaviour
    {
        private float elapsed;
        private const float Duration = 0.75f;
        private Color baseColor;
        private TextMesh tm;

        public void Initialize(Color color)
        {
            baseColor = color;
            tm = GetComponent<TextMesh>();
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= Duration)
            {
                Destroy(gameObject);
                return;
            }

            float t = elapsed / Duration;
            transform.position += Vector3.up * (1.35f * Time.deltaTime);
            if (tm != null)
            {
                tm.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - t * t);
            }
        }
    }
}
