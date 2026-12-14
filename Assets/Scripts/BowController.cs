using UnityEngine;
using RomanArena;

/// <summary>
/// Controls bow aiming, charge bar, bow visuals, and arrow shooting.
/// </summary>
public class BowController : MonoBehaviour
{
    public GameObject arrowPrefab;
    public Transform shootPoint;

    [Header("Charge & Arrow Settings")]
    public float maxChargeTime = 1.15f;
    public float minSpeed = 13f;
    public float maxSpeed = 28f;
    public int minDamage = 22;
    public int maxDamage = 58;
    public float fireCooldown = 0.14f;

    public bool IsCharging => isCharging;
    public float ChargePercent => maxChargeTime > 0f ? Mathf.Clamp01(currentChargeTime / maxChargeTime) : 0f;

    private float currentChargeTime;
    private bool isCharging;
    private float cooldownTimer;
    private bool fullChargeNotified;

    private Transform bowVisualPivot;
    private SpriteRenderer bowRenderer;
    private SpriteRenderer drawnArrowRenderer;
    private Transform chargeBarRoot;
    private SpriteRenderer chargeBarFill;

    private void Start()
    {
        EnsureBowRig();
    }

    public void EnsureBowRig()
    {
        if (shootPoint == null)
        {
            var spObj = new GameObject("ShootPoint");
            spObj.transform.SetParent(transform, false);
            spObj.transform.localPosition = new Vector3(0.75f, 0f, 0f);
            shootPoint = spObj.transform;
        }

        if (bowVisualPivot == null)
        {
            var pivotObj = new GameObject("BowVisual");
            pivotObj.transform.SetParent(transform, false);
            pivotObj.transform.localPosition = new Vector3(0.45f, 0f, 0f);
            bowVisualPivot = pivotObj.transform;

            bowRenderer = pivotObj.AddComponent<SpriteRenderer>();
            bowRenderer.sprite = ProceduralSprites.BowSprite;
            bowRenderer.sortingOrder = 7;

            var drawnObj = new GameObject("DrawnArrow");
            drawnObj.transform.SetParent(bowVisualPivot, false);
            drawnObj.transform.localPosition = new Vector3(0.08f, 0f, 0f);
            drawnObj.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            drawnArrowRenderer = drawnObj.AddComponent<SpriteRenderer>();
            drawnArrowRenderer.sprite = ProceduralSprites.ArrowSprite;
            drawnArrowRenderer.sortingOrder = 8;
            drawnArrowRenderer.enabled = false;
        }

        if (chargeBarRoot == null)
        {
            var barObj = new GameObject("ChargeBar");
            barObj.transform.SetParent(transform, false);
            barObj.transform.localPosition = new Vector3(0f, -0.78f, 0f);
            chargeBarRoot = barObj.transform;

            var bg = barObj.AddComponent<SpriteRenderer>();
            bg.sprite = ProceduralSprites.SolidSquareSprite;
            bg.color = new Color(0.08f, 0.06f, 0.05f, 0.78f);
            bg.sortingOrder = 14;
            barObj.transform.localScale = new Vector3(0.95f, 0.13f, 1f);

            var fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(chargeBarRoot, false);
            fillObj.transform.localPosition = new Vector3(-0.46f, 0f, 0f);
            chargeBarFill = fillObj.AddComponent<SpriteRenderer>();
            chargeBarFill.sprite = ProceduralSprites.LeftAlignedBarSprite;
            chargeBarFill.color = new Color(0.95f, 0.72f, 0.2f);
            chargeBarFill.sortingOrder = 15;

            chargeBarRoot.gameObject.SetActive(false);
        }
    }

    public void ResetBowState()
    {
        isCharging = false;
        currentChargeTime = 0f;
        cooldownTimer = 0f;
        fullChargeNotified = false;
        if (drawnArrowRenderer != null) drawnArrowRenderer.enabled = false;
        if (chargeBarRoot != null) chargeBarRoot.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
        {
            if (isCharging) ResetBowState();
            return;
        }

        EnsureBowRig();

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        AimAtMouse();

        if (Input.GetMouseButtonDown(0) && cooldownTimer <= 0f)
        {
            isCharging = true;
            currentChargeTime = 0f;
            fullChargeNotified = false;
            AudioManager.Instance?.PlayBowDraw();
        }

        if (Input.GetMouseButton(0) && isCharging)
        {
            currentChargeTime = Mathf.Clamp(currentChargeTime + Time.deltaTime, 0f, maxChargeTime);
            if (!fullChargeNotified && ChargePercent >= 0.95f)
            {
                fullChargeNotified = true;
                AudioManager.Instance?.PlayFullChargeReady();
            }
        }

        if (Input.GetMouseButtonUp(0) && isCharging)
        {
            ShootArrow();
            isCharging = false;
            currentChargeTime = 0f;
            cooldownTimer = fireCooldown;
            fullChargeNotified = false;
        }

        UpdateBowVisuals();
    }

    private void AimAtMouse()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = -cam.transform.position.z;
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        Vector2 direction = (Vector2)(mouseWorld - transform.position);

        if (direction.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void UpdateBowVisuals()
    {
        float pct = ChargePercent;

        if (bowVisualPivot != null)
        {
            float pullBack = isCharging ? Mathf.Lerp(0.46f, 0.34f, pct) : 0.46f;
            bowVisualPivot.localPosition = new Vector3(pullBack, 0f, 0f);
            float scaleY = isCharging ? Mathf.Lerp(1f, 1.14f, pct) : 1f;
            bowVisualPivot.localScale = new Vector3(1f, scaleY, 1f);
        }

        if (drawnArrowRenderer != null)
        {
            drawnArrowRenderer.enabled = isCharging;
            if (isCharging)
            {
                drawnArrowRenderer.transform.localPosition = new Vector3(Mathf.Lerp(0.16f, -0.14f, pct), 0f, 0f);
                drawnArrowRenderer.color = pct >= 0.92f ? new Color(1f, 0.88f, 0.35f) : Color.white;
            }
        }

        if (chargeBarRoot != null)
        {
            chargeBarRoot.gameObject.SetActive(isCharging);
            if (isCharging)
            {
                // Keep bar upright below the player regardless of player aim rotation
                chargeBarRoot.rotation = Quaternion.identity;
                chargeBarRoot.position = transform.position + new Vector3(0f, -0.78f, 0f);

                chargeBarFill.transform.localScale = new Vector3(Mathf.Max(0.02f, pct * 0.92f), 0.72f, 1f);
                chargeBarFill.color = pct >= 0.92f
                    ? new Color(1f, 0.85f, 0.2f)
                    : Color.Lerp(new Color(0.85f, 0.35f, 0.2f), new Color(1f, 0.68f, 0.15f), pct);
            }
        }
    }

    private void ShootArrow()
    {
        float pct = ChargePercent;
        bool isFullCharge = pct >= 0.88f;
        float finalSpeed = Mathf.Lerp(minSpeed, maxSpeed, pct);
        int damage = Mathf.RoundToInt(Mathf.Lerp(minDamage, maxDamage, pct));
        float knockback = Mathf.Lerp(3.2f, 8.5f, pct);

        GameObject arrowObj;
        if (arrowPrefab != null)
        {
            arrowObj = Instantiate(arrowPrefab, shootPoint.position, shootPoint.rotation);
        }
        else
        {
            arrowObj = new GameObject("Arrow");
            arrowObj.transform.SetPositionAndRotation(shootPoint.position, shootPoint.rotation);
        }

        ArrowProjectile projectile = arrowObj.GetComponent<ArrowProjectile>();
        if (projectile == null)
        {
            projectile = arrowObj.AddComponent<ArrowProjectile>();
        }

        projectile.Launch(shootPoint.right, finalSpeed, damage, knockback, isFullCharge);

        AudioManager.Instance?.PlayBowRelease(pct);
        if (isFullCharge)
        {
            GameManager.Instance?.CameraController?.Shake(0.08f, 0.08f);
        }
    }
}
