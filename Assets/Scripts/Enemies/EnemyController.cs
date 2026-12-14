using System;
using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// AI and combat controller for all three Roman gladiator types:
    /// Velites (fast), Murmillo (frontal Scutum shield), and Brute (telegraphed charge lunge).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class EnemyController : MonoBehaviour
    {
        public EnemyType Type { get; private set; }
        public event Action<EnemyController> OnDefeated;

        private EnemyStats stats;
        private int currentHealth;
        private bool isDead;

        private Rigidbody2D rb;
        private SpriteRenderer bodyRenderer;
        private Transform healthBarRoot;
        private SpriteRenderer healthBarFill;

        private Vector2 knockbackVelocity;
        private float flashTimer;
        private float attackCooldown;

        // Brute charge state
        private enum ChargePhase { None, Telegraphing, Lunging }
        private ChargePhase chargePhase = ChargePhase.None;
        private float chargeCooldown = 3.2f;
        private float chargePhaseTimer;
        private Vector2 chargeDir;

        public static EnemyController Spawn(EnemyType type, Vector3 position, int waveNumber)
        {
            var go = new GameObject($"Enemy_{type}");
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;

            var enemy = go.AddComponent<EnemyController>();
            enemy.Initialize(type, waveNumber);
            return enemy;
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            bodyRenderer = GetComponent<SpriteRenderer>();
        }

        public void Initialize(EnemyType type, int waveNumber)
        {
            Type = type;
            stats = EnemyStats.GetFor(type, waveNumber);
            currentHealth = stats.MaxHealth;
            isDead = false;

            transform.localScale = Vector3.one * stats.VisualScale;

            var col = GetComponent<CircleCollider2D>();
            col.radius = stats.ColliderRadius / stats.VisualScale;

            bodyRenderer.sprite = ProceduralSprites.GetEnemySprite(type);
            bodyRenderer.color = Color.white;

            CreateHealthBar();
        }

        private void CreateHealthBar()
        {
            var barRoot = new GameObject("HealthBar");
            barRoot.transform.SetParent(transform, false);
            barRoot.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            healthBarRoot = barRoot.transform;

            var bg = barRoot.AddComponent<SpriteRenderer>();
            bg.sprite = ProceduralSprites.SolidSquareSprite;
            bg.color = new Color(0.1f, 0.06f, 0.06f, 0.85f);
            bg.sortingOrder = 12;
            barRoot.transform.localScale = new Vector3(0.85f, 0.12f, 1f);

            var fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(healthBarRoot, false);
            fillObj.transform.localPosition = new Vector3(-0.46f, 0f, 0f);

            healthBarFill = fillObj.AddComponent<SpriteRenderer>();
            healthBarFill.sprite = ProceduralSprites.LeftAlignedBarSprite;
            healthBarFill.color = new Color(0.88f, 0.18f, 0.18f);
            healthBarFill.sortingOrder = 13;

            healthBarRoot.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (isDead) return;
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

            if (attackCooldown > 0f) attackCooldown -= Time.deltaTime;

            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                bodyRenderer.color = new Color(1f, 0.45f, 0.45f);
            }
            else if (chargePhase == ChargePhase.Telegraphing)
            {
                float pulse = Mathf.PingPong(Time.time * 16f, 1f);
                bodyRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.28f, 0.15f), pulse);
            }
            else
            {
                bodyRenderer.color = Color.white;
            }

            if (healthBarRoot != null && healthBarRoot.gameObject.activeSelf)
            {
                healthBarRoot.rotation = Quaternion.identity;
                healthBarRoot.position = transform.position + new Vector3(0f, 0.78f * stats.VisualScale * 0.85f, 0f);
            }
        }

        private void FixedUpdate()
        {
            if (isDead)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing || GameManager.Instance.Player == null)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            PlayerController player = GameManager.Instance.Player;
            Vector2 toPlayer = (Vector2)(player.transform.position - transform.position);
            float distance = toPlayer.magnitude;
            Vector2 dirToPlayer = distance > 0.01f ? toPlayer / distance : Vector2.right;

            if (knockbackVelocity.sqrMagnitude > 0.05f)
            {
                knockbackVelocity = Vector2.Lerp(knockbackVelocity, Vector2.zero, Time.fixedDeltaTime * 9f);
            }
            else
            {
                knockbackVelocity = Vector2.zero;
            }

            Vector2 desiredVelocity;

            if (stats.CanChargeLunge)
            {
                desiredVelocity = UpdateBruteMovement(dirToPlayer, distance);
            }
            else
            {
                Vector2 separation = ComputeSeparationForce();
                Vector2 moveDir = (dirToPlayer + separation * 0.65f).normalized;
                desiredVelocity = moveDir * stats.MoveSpeed;
                FaceDirection(dirToPlayer);
            }

            rb.linearVelocity = desiredVelocity + knockbackVelocity;

            // Melee strike when close to the archer
            if (distance <= stats.ColliderRadius + 0.56f && attackCooldown <= 0f)
            {
                attackCooldown = 0.85f;
                player.TakeDamage(stats.ContactDamage, transform.position);
            }
        }

        private Vector2 UpdateBruteMovement(Vector2 dirToPlayer, float distance)
        {
            if (chargePhase == ChargePhase.Telegraphing)
            {
                chargePhaseTimer -= Time.fixedDeltaTime;
                FaceDirection(chargeDir);
                if (chargePhaseTimer <= 0f)
                {
                    chargePhase = ChargePhase.Lunging;
                    chargePhaseTimer = 0.42f;
                    AudioManager.Instance?.PlayBruteCharge();
                    CombatEffects.SpawnBurst(transform.position, new Color(0.95f, 0.55f, 0.2f), 7, 3.6f);
                }

                return Vector2.zero;
            }

            if (chargePhase == ChargePhase.Lunging)
            {
                chargePhaseTimer -= Time.fixedDeltaTime;
                FaceDirection(chargeDir);
                if (chargePhaseTimer <= 0f)
                {
                    chargePhase = ChargePhase.None;
                    chargeCooldown = 3.8f;
                }

                return chargeDir * 9.6f;
            }

            chargeCooldown -= Time.fixedDeltaTime;
            if (chargeCooldown <= 0f && distance < 7.8f && distance > 2.2f)
            {
                chargePhase = ChargePhase.Telegraphing;
                chargePhaseTimer = 0.48f;
                chargeDir = dirToPlayer;
                CombatEffects.SpawnFloatingText(transform.position + Vector3.up * 0.9f, "!", new Color(1f, 0.35f, 0.15f), 1.3f);
                return Vector2.zero;
            }

            Vector2 separation = ComputeSeparationForce();
            FaceDirection(dirToPlayer);
            return (dirToPlayer + separation * 0.45f).normalized * stats.MoveSpeed;
        }

        private void FaceDirection(Vector2 dir)
        {
            if (dir.sqrMagnitude < 0.001f) return;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private Vector2 ComputeSeparationForce()
        {
            Vector2 force = Vector2.zero;
            Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, stats.ColliderRadius * 2.1f);
            foreach (var col in nearby)
            {
                if (col.gameObject == gameObject) continue;
                if (col.GetComponent<EnemyController>() == null) continue;

                Vector2 away = (Vector2)(transform.position - col.transform.position);
                float dist = away.magnitude;
                if (dist > 0.001f && dist < stats.ColliderRadius * 2.0f)
                {
                    force += away.normalized * (1f - dist / (stats.ColliderRadius * 2.0f));
                }
            }

            return force;
        }

        /// <summary>
        /// Processes an arrow hit. Returns true if the shot was deflected by a frontal shield.
        /// </summary>
        public bool TakeArrowHit(int rawDamage, Vector2 arrowDirection, float knockback, bool isFullCharge)
        {
            if (isDead) return false;

            bool blocked = false;
            int finalDamage = rawDamage;

            if (stats.HasFrontalShield)
            {
                // Enemy faces along transform.right; arrow coming from the front has opposite direction
                float facingDot = Vector2.Dot((Vector2)transform.right, -arrowDirection.normalized);
                if (facingDot > 0.25f)
                {
                    if (isFullCharge)
                    {
                        // Heavy full-charge arrow punches right through the Scutum shield!
                        CombatEffects.SpawnBurst(transform.position + transform.right * 0.4f, new Color(1f, 0.85f, 0.25f), 10, 5.2f);
                        CombatEffects.SpawnFloatingText(transform.position + Vector3.up * 0.9f, "DELİCİ!", new Color(1f, 0.85f, 0.25f), 0.95f);
                    }
                    else
                    {
                        blocked = true;
                        finalDamage = Mathf.Max(6, Mathf.RoundToInt(rawDamage * 0.35f));
                        AudioManager.Instance?.PlayShieldClang();
                        CombatEffects.SpawnBurst(transform.position + transform.right * 0.4f, new Color(0.95f, 0.92f, 0.72f), 9, 4.8f);
                        CombatEffects.SpawnFloatingText(transform.position + Vector3.up * 0.75f, $"KALKAN -{finalDamage}", new Color(0.85f, 0.88f, 0.95f), 0.85f);
                    }
                }
            }

            currentHealth = Mathf.Max(0, currentHealth - finalDamage);
            flashTimer = 0.12f;

            float kbResist = Type == EnemyType.Brute ? 0.35f : (Type == EnemyType.Murmillo ? 0.6f : 1f);
            knockbackVelocity += arrowDirection.normalized * (knockback * kbResist);

            if (!blocked)
            {
                AudioManager.Instance?.PlayEnemyHit(isFullCharge);
                Color hitColor = isFullCharge ? new Color(1f, 0.75f, 0.2f) : new Color(0.9f, 0.18f, 0.18f);
                CombatEffects.SpawnBurst(transform.position, hitColor, isFullCharge ? 11 : 7, 4.2f);
                string dmgText = isFullCharge ? $"{finalDamage}!" : $"{finalDamage}";
                CombatEffects.SpawnFloatingText(transform.position + Vector3.up * 0.65f, dmgText, isFullCharge ? new Color(1f, 0.85f, 0.2f) : Color.white, isFullCharge ? 1.15f : 0.9f);
            }

            UpdateHealthBar();

            if (currentHealth <= 0)
            {
                Die();
            }

            return blocked;
        }

        private void UpdateHealthBar()
        {
            if (healthBarRoot == null || healthBarFill == null) return;

            float pct = Mathf.Clamp01((float)currentHealth / stats.MaxHealth);
            healthBarRoot.gameObject.SetActive(pct < 0.999f && pct > 0f);
            healthBarFill.transform.localScale = new Vector3(Mathf.Max(0.02f, pct * 0.92f), 0.72f, 1f);
        }

        private void Die()
        {
            if (isDead) return;
            isDead = true;

            AudioManager.Instance?.PlayEnemyDeath();
            CombatEffects.SpawnBurst(transform.position, new Color(0.75f, 0.12f, 0.12f), 14, 5.2f);
            GameManager.Instance?.CameraController?.Shake(0.10f, 0.09f);
            GameManager.Instance?.RegisterEnemyKill(stats.ScoreValue, transform.position);

            if (UnityEngine.Random.value <= stats.HealthDropChance)
            {
                HealthPickup.Spawn(transform.position, 22);
            }

            OnDefeated?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
