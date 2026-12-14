using System.Collections.Generic;
using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// High-velocity Roman arrow with trail rendering, shield-breaking full-charge power,
    /// wall collision, and impact effects.
    /// </summary>
    public class ArrowProjectile : MonoBehaviour
    {
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private BoxCollider2D boxCollider;
        private TrailRenderer trail;

        private int damage = 25;
        private float knockbackForce = 4f;
        private bool isFullCharge;
        private int remainingPierces;
        private float lifeTimer = 3.2f;
        private bool hasImpacted;
        private readonly HashSet<EnemyController> hitEnemies = new HashSet<EnemyController>();

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

            boxCollider = GetComponent<BoxCollider2D>();
            if (boxCollider == null) boxCollider = gameObject.AddComponent<BoxCollider2D>();
            boxCollider.isTrigger = true;
            boxCollider.size = new Vector2(0.85f, 0.24f);
        }

        public void Launch(Vector2 direction, float speed, int arrowDamage, float knockback, bool fullCharge)
        {
            damage = arrowDamage;
            knockbackForce = knockback;
            isFullCharge = fullCharge;
            remainingPierces = fullCharge ? 1 : 0;

            transform.localScale = fullCharge ? new Vector3(1.22f, 1.12f, 1f) : Vector3.one;

            spriteRenderer.sprite = ProceduralSprites.ArrowSprite;
            spriteRenderer.color = fullCharge ? new Color(1f, 0.94f, 0.65f) : Color.white;
            spriteRenderer.sortingOrder = 8;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            SetupTrail(fullCharge);

            rb.linearVelocity = direction.normalized * speed;
        }

        private void SetupTrail(bool fullCharge)
        {
            trail = GetComponent<TrailRenderer>();
            if (trail == null) trail = gameObject.AddComponent<TrailRenderer>();

            trail.time = fullCharge ? 0.20f : 0.11f;
            trail.startWidth = fullCharge ? 0.16f : 0.08f;
            trail.endWidth = 0.01f;
            trail.sortingOrder = 7;
            trail.material = new Material(Shader.Find("Sprites/Default"));

            Gradient grad = new Gradient();
            if (fullCharge)
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(new Color(1f, 0.85f, 0.25f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.1f), 1f) },
                    new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) }
                );
            }
            else
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(new Color(0.95f, 0.92f, 0.82f), 0f), new GradientColorKey(new Color(0.8f, 0.72f, 0.58f), 1f) },
                    new[] { new GradientAlphaKey(0.55f, 0f), new GradientAlphaKey(0f, 1f) }
                );
            }

            trail.colorGradient = grad;
        }

        private void Update()
        {
            if (hasImpacted) return;

            lifeTimer -= Time.deltaTime;
            if (lifeTimer <= 0f || IsOutsideArena())
            {
                if (IsOutsideArena())
                {
                    ImpactStone(transform.position);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        private bool IsOutsideArena()
        {
            Vector2 pos = transform.position;
            float rx = ArenaBuilder.ArenaHalfWidth - 0.15f;
            float ry = ArenaBuilder.ArenaHalfHeight - 0.15f;
            return (pos.x * pos.x) / (rx * rx) + (pos.y * pos.y) / (ry * ry) > 1.02f;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasImpacted || other == null) return;

            if (other.GetComponent<PlayerController>() != null) return;
            if (other.GetComponent<ArrowProjectile>() != null) return;
            if (other.GetComponent<HealthPickup>() != null) return;

            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                if (!hitEnemies.Add(enemy)) return;

                Vector2 dir = rb.linearVelocity.sqrMagnitude > 0.01f
                    ? rb.linearVelocity.normalized
                    : (Vector2)transform.right;

                bool blockedByShield = enemy.TakeArrowHit(damage, dir, knockbackForce, isFullCharge);

                if (!blockedByShield && remainingPierces > 0)
                {
                    remainingPierces--;
                    damage = Mathf.RoundToInt(damage * 0.75f);
                    return;
                }

                hasImpacted = true;
                Destroy(gameObject);
                return;
            }

            // Solid arena pillar or wall obstacle
            if (!other.isTrigger)
            {
                ImpactStone(transform.position);
            }
        }

        private void ImpactStone(Vector3 pos)
        {
            if (hasImpacted) return;
            hasImpacted = true;
            AudioManager.Instance?.PlayWallHit();
            CombatEffects.SpawnBurst(pos, new Color(0.86f, 0.80f, 0.68f), 6, 3.0f);
            Destroy(gameObject);
        }
    }
}
