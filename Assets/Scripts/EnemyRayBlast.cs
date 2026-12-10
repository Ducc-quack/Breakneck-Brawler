using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class EnemyRayBlast : MonoBehaviour
{
    public playerHealthManager playerHealthManager;
    public EnemySpears enemySpears;
    public Transform player;
    public Transform beamOrigin;
    public Vector3 aimOffset = new Vector3(0, 1f, 0);
    public LayerMask playerLayer;
    public float cooldown = 10f;
    public float chargeTime;
    public float lockOnTime;
    public float blastDuration;
    public float maxRange;
    public float beamRadius;
    public int damagePerSecond;
    public float warningWidth;
    public float blastWidth;
    public LineRenderer lineRenderer;
    public float currentCooldown;
    public bool isAttacking = false;
    public float damageTickTimer;
    private Vector3 lockedDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        currentCooldown = cooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (isAttacking || player == null) return;
        if (enemySpears != null && (enemySpears.isCharging || enemySpears.isFiring)) return;

        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0f)
        {
            StartCoroutine(RayBlastRoutine());
        }
    }

    IEnumerator RayBlastRoutine()
    { 
        isAttacking = true;
        lineRenderer.enabled = true;

        SetBeamWidth(warningWidth);
        float timer  = chargeTime;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            Vector3 targetPos = player.position + aimOffset;
            lockedDirection = (targetPos - beamOrigin.position).normalized;
            UpdateBeamVisuals(lockedDirection);
            yield return null;
        }

        yield return new WaitForSeconds(lockOnTime);

        SetBeamWidth(blastWidth);
        timer = blastDuration;
        damageTickTimer = 0f;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            damageTickTimer -= Time.deltaTime;

            if (damageTickTimer <= 0f)
            {
                FireBeamFrame(lockedDirection);
                damageTickTimer = 1f;
            }
            else
            {
                UpdateBeamVisuals(lockedDirection);
            }
            yield return null;
        }

        lineRenderer.enabled = false;
        currentCooldown = cooldown;
        isAttacking = false;
    }

    void UpdateBeamVisuals(Vector3 direction)
    {
        Vector3 startPos = beamOrigin.position;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, startPos + direction * maxRange);
    }
    
    void FireBeamFrame (Vector3 direction)
    {
        UpdateBeamVisuals(direction);
        RaycastHit[] hits = Physics.SphereCastAll(beamOrigin.position, beamRadius, direction, maxRange, playerLayer);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Player") || hit.transform.root.CompareTag("Player"))
            {
                playerHealthManager.playerTakeDamage(damagePerSecond);
                return;
            }
        }
    }

    void SetBeamWidth(float width)
    {
        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;
    }
}
