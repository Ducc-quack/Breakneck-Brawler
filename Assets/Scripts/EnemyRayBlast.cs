using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class EnemyRayBlast : MonoBehaviour
{
    public Animator animator;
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
    public LineRenderer coreLineRenderer;
    [Range(0.1f, 0.9f)]
    public float coreWitdthRatio = 0.4f;
    public LineRenderer lineRenderer;
    public float currentCooldown;
    public bool isAttacking = false;
    public float damageTickTimer;
    public float ticksPerSecond = 5f;
    public float blastTurnSpeed = 25;
    private Vector3 lockedDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        coreLineRenderer.positionCount = 2;
        coreLineRenderer.enabled = false;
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
        animator.SetBool("isCharging", true);
        SetBeamsEnabled(true);

        SetBeamWidth(warningWidth);
        float timer  = chargeTime;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            lockedDirection = (player.position + aimOffset - beamOrigin.position).normalized;
            UpdateBeamVisuals(lockedDirection);
            yield return null;
        }

        SetBeamWidth(blastWidth);
        timer = blastDuration;
        damageTickTimer = 0f;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            damageTickTimer -= Time.deltaTime;

            float pulse = blastWidth + Mathf.Sin(Time.time * 40f) * (blastWidth * 0.12f);
            SetBeamWidth(pulse);
            Vector3 targetDir = (player.position + aimOffset - beamOrigin.position).normalized;
            lockedDirection = Vector3.RotateTowards(lockedDirection, targetDir, blastTurnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0f).normalized;

            if (damageTickTimer <= 0f)
            {
                FireBeamFrame(lockedDirection);
                damageTickTimer = 1f / ticksPerSecond;
            }
            else
            {
                UpdateBeamVisuals(lockedDirection);
            }
            yield return null;
        }

        SetBeamsEnabled(false);
        animator.SetBool("isCharging", false);
        currentCooldown = cooldown;
        isAttacking = false;
    }


     void SetBeamsEnabled(bool state)
    {
        lineRenderer.enabled = state;
        if (coreLineRenderer != null) coreLineRenderer.enabled = state;
    }

    void UpdateBeamVisuals(Vector3 direction)
    {
        Vector3 startPos = beamOrigin.position;
        Vector3 endPos = startPos + direction * maxRange;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
        coreLineRenderer.SetPosition(0, startPos);
        coreLineRenderer.SetPosition(1, endPos);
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
        float coreWidth = width * coreWitdthRatio;
        coreLineRenderer.startWidth = coreWidth;
        coreLineRenderer.endWidth = coreWidth;
    }
}
