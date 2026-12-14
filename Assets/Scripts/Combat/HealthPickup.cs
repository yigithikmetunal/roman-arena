using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Roman terracotta healing amphora dropped by defeated gladiators.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class HealthPickup : MonoBehaviour
    {
        public int healAmount = 22;
        public float lifetime = 14f;

        private Vector3 startPos;
        private float spawnTime;
        private SpriteRenderer sr;

        public static HealthPickup Spawn(Vector3 position, int amount = 22)
        {
            var go = new GameObject("HealthAmphora");
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralSprites.HealthPickupSprite;
            sr.sortingOrder = 4;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;

            var pickup = go.AddComponent<HealthPickup>();
            pickup.healAmount = amount;
            return pickup;
        }

        private void Start()
        {
            startPos = transform.position;
            spawnTime = Time.time;
            sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            float age = Time.time - spawnTime;
            if (age >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            float bob = Mathf.Sin(age * 4.2f) * 0.10f;
            transform.position = startPos + new Vector3(0f, bob, 0f);

            // Blink gently in the final 3 seconds
            if (sr != null && lifetime - age < 3f)
            {
                float alpha = Mathf.Lerp(0.35f, 1f, Mathf.PingPong(age * 8f, 1f));
                sr.color = new Color(1f, 1f, 1f, alpha);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null && !player.IsDead)
            {
                if (player.CurrentHealth < player.maxHealth)
                {
                    player.Heal(healAmount);
                    Destroy(gameObject);
                }
            }
        }
    }
}
