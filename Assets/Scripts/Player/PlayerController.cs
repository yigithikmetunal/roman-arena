using System;
using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Top-down Roman archer movement, evade dash, health, invulnerability frames, and visual feedback.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 6.2f;
        public float chargingMoveMultiplier = 0.68f;

        [Header("Dash / Evade")]
        public float dashSpeed = 16.5f;
        public float dashDuration = 0.16f;
        public float dashCooldown = 1.4f;

        [Header("Health")]
        public int maxHealth = 100;
        public float invulnerabilityDuration = 0.65f;

        public int CurrentHealth { get; private set; }
        public float DashCooldownNormalized => dashCooldown <= 0f ? 1f : Mathf.Clamp01(1f - (dashCooldownTimer / dashCooldown));
        public bool IsDashing => dashTimer > 0f;
        public bool IsDead => CurrentHealth <= 0;

        public event Action<int, int> OnHealthChanged;
        public event Action<float> OnDashCooldownChanged;

        private Rigidbody2D rb;
        private SpriteRenderer bodyRenderer;
        private BowController bowController;

        private Vector2 moveInput;
        private Vector2 lastMoveDirection = Vector2.right;
        private Vector2 dashDirection;
        private float dashTimer;
        private float dashCooldownTimer;
        private float invulnTimer;
        private float flashTimer;
        private Vector2 knockbackVelocity;
        private Color baseColor = Color.white;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var col = GetComponent<CircleCollider2D>();
            col.radius = 0.42f;

            bodyRenderer = GetComponent<SpriteRenderer>();
            bowController = GetComponent<BowController>();

            CurrentHealth = maxHealth;
        }

        public void ApplyVisuals(Sprite playerSprite)
        {
            if (bodyRenderer == null) bodyRenderer = GetComponent<SpriteRenderer>();
            bodyRenderer.sprite = playerSprite;
            bodyRenderer.color = Color.white;
            bodyRenderer.sortingOrder = 6;
            baseColor = Color.white;
            transform.localScale = Vector3.one * 1.15f;
        }

        public void ResetPlayer()
        {
            transform.position = Vector3.zero;
            rb.linearVelocity = Vector2.zero;
            knockbackVelocity = Vector2.zero;
            CurrentHealth = maxHealth;
            dashTimer = 0f;
            dashCooldownTimer = 0f;
            invulnTimer = 0.5f;
            flashTimer = 0f;

            if (bodyRenderer != null)
            {
                bodyRenderer.color = baseColor;
            }

            if (bowController != null)
            {
                bowController.ResetBowState();
            }

            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnDashCooldownChanged?.Invoke(1f);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing || IsDead)
            {
                moveInput = Vector2.zero;
                return;
            }

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            moveInput = new Vector2(h, v);
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            if (moveInput.sqrMagnitude > 0.01f)
            {
                lastMoveDirection = moveInput;
            }

            if (dashCooldownTimer > 0f)
            {
                dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.deltaTime);
                OnDashCooldownChanged?.Invoke(DashCooldownNormalized);
            }

            if (dashTimer > 0f)
            {
                dashTimer -= Time.deltaTime;
            }

            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1)) && dashCooldownTimer <= 0f && !IsDashing)
            {
                StartDash();
            }

            if (invulnTimer > 0f)
            {
                invulnTimer -= Time.deltaTime;
            }

            UpdateVisualFeedback();
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing || IsDead)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (knockbackVelocity.sqrMagnitude > 0.05f)
            {
                knockbackVelocity = Vector2.Lerp(knockbackVelocity, Vector2.zero, Time.fixedDeltaTime * 10f);
            }
            else
            {
                knockbackVelocity = Vector2.zero;
            }

            if (IsDashing)
            {
                rb.linearVelocity = dashDirection * dashSpeed;
            }
            else
            {
                float speed = moveSpeed;
                if (bowController != null && bowController.IsCharging)
                {
                    speed *= chargingMoveMultiplier;
                }

                rb.linearVelocity = moveInput * speed + knockbackVelocity;
            }

            ClampInsideArena();
        }

        private void StartDash()
        {
            dashDirection = moveInput.sqrMagnitude > 0.05f ? moveInput.normalized : lastMoveDirection;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            invulnTimer = Mathf.Max(invulnTimer, dashDuration + 0.08f);

            OnDashCooldownChanged?.Invoke(0f);
            AudioManager.Instance?.PlayDash();
            CombatEffects.SpawnBurst(transform.position, new Color(0.86f, 0.78f, 0.6f, 0.85f), 8, 2.8f);
        }

        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (IsDead || invulnTimer > 0f) return;
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            invulnTimer = invulnerabilityDuration;
            flashTimer = 0.16f;

            Vector2 away = ((Vector2)transform.position - sourcePosition).normalized;
            if (away.sqrMagnitude < 0.01f) away = Vector2.up;
            knockbackVelocity = away * 7.5f;

            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            GameManager.Instance.ResetCombo();
            GameManager.Instance.CameraController?.Shake(0.24f, 0.22f);
            AudioManager.Instance?.PlayPlayerHurt();
            CombatEffects.SpawnBurst(transform.position, new Color(0.85f, 0.14f, 0.14f), 10, 4.2f);
            CombatEffects.SpawnFloatingText(transform.position + Vector3.up * 0.65f, $"-{amount}", new Color(1f, 0.3f, 0.3f), 1.05f);

            if (CurrentHealth <= 0)
            {
                rb.linearVelocity = Vector2.zero;
                GameManager.Instance.TriggerGameOver();
            }
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0) return;

            int before = CurrentHealth;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            int healed = CurrentHealth - before;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (healed > 0)
            {
                AudioManager.Instance?.PlayPickup();
                CombatEffects.SpawnBurst(transform.position, new Color(0.35f, 0.95f, 0.45f), 8, 3.2f);
                CombatEffects.SpawnFloatingText(transform.position + Vector3.up * 0.7f, $"+{healed} CAN", new Color(0.45f, 1f, 0.55f), 1f);
            }
        }

        private void UpdateVisualFeedback()
        {
            if (bodyRenderer == null) return;

            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                bodyRenderer.color = new Color(1f, 0.3f, 0.3f, 1f);
            }
            else if (IsDashing)
            {
                bodyRenderer.color = new Color(0.95f, 0.92f, 0.75f, 0.65f);
            }
            else if (invulnTimer > 0f)
            {
                float pulse = Mathf.PingPong(Time.time * 18f, 1f);
                bodyRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.55f, 1f, pulse));
            }
            else
            {
                bodyRenderer.color = baseColor;
            }
        }

        private void ClampInsideArena()
        {
            Vector2 pos = rb.position;
            float rx = ArenaBuilder.ArenaHalfWidth - 0.65f;
            float ry = ArenaBuilder.ArenaHalfHeight - 0.65f;

            float norm = (pos.x * pos.x) / (rx * rx) + (pos.y * pos.y) / (ry * ry);
            if (norm > 1f)
            {
                float inv = 1f / Mathf.Sqrt(norm);
                rb.position = new Vector2(pos.x * inv, pos.y * inv);
            }
        }
    }
}
