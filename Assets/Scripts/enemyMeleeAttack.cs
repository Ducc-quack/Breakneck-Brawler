using UnityEngine;

public class enemyMeleeAttack : MonoBehaviour
{
    public playerHealthManager playerHealthManager;
    public GameObject enemy;
    public enemyNavMesh enemyNavMesh;
    public enemyThrow enemyThrow;
    public Transform attackOrigin;
    public bool isAttacking;
    public float attackRadius = 1f;
    public bool isChargingExplode = false;
    public bool isExploding = false;
    public float explosionRadius = 5f;
    public float explosionChargeTimer = 3f;
    public float currentExplosionChargeTimer;
    public float explosionDuration = 0.5f;
    public float currentExplosionDuration;
    public GameObject explosionEffect;
    public int explosionDamage = 10;
    public LayerMask playerMask;
    public int attackDamage = 2;
    public float attackCooldown = 1.5f;
    public float currentCooldown;
   public SwingShow swingShow;
   public Renderer[] renderers;
   public Color[] originalColors;

   public void Start()
    {
        renderers = enemy.GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

    // Update is called once per frame
    void Update()
    {
        currentExplosionChargeTimer -= Time.deltaTime;
        if (enemyNavMesh.playerTooClose && !isChargingExplode && !isExploding)
        {        
            currentExplosionChargeTimer = explosionChargeTimer;
            ChargeExplode();
        }
        if (!enemyNavMesh.playerTooClose && enemyNavMesh.playerTooFar && currentCooldown <= 0 && !enemyThrow.isThrowing && enemyNavMesh.currentDashTimer > 0)
        {
            Attack();
        }
        if (!enemyNavMesh.playerTooClose)
        {
            ResetColor();
        }
        currentCooldown -= Time.deltaTime;
        if (isChargingExplode && explosionChargeTimer <= 0)
        {
            Explode();
        }

        if (isChargingExplode)
        {
            currentExplosionChargeTimer -= Time.deltaTime;

            float chargeProgress = 1f - (currentExplosionChargeTimer / explosionChargeTimer);

            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].material.color = Color.Lerp(originalColors[i], Color.red, chargeProgress);
            }

            if (currentExplosionChargeTimer <= 0f)
            {
                Explode();
            }
        }
    }

    public void Attack()
    {
        if (enemyThrow.isThrowing) return;
        isAttacking = true;
        Collider[] enemiesInRange = Physics.OverlapSphere(attackOrigin.position, attackRadius, playerMask);
        foreach (var enemy in enemiesInRange)
        {
            enemy.GetComponentInParent<playerHealthManager>().playerTakeDamage(attackDamage);
        }
        currentCooldown = attackCooldown;
        swingShow.ShowSwing();
        isAttacking = false;
    }

    public void ChargeExplode()
    {
        isChargingExplode = true;
        if (enemyThrow.isThrowing) return;
        enemyNavMesh.agent.isStopped = true;

            foreach (Renderer r in renderers)
            {
                r.material.color = Color.red;
            }            
    }

    public void Explode()
    {
        isChargingExplode = false;
        isExploding = true;
        Collider[] enemiesInRange = Physics.OverlapSphere(enemy.transform.position, explosionRadius, playerMask);
        foreach (var enemy in enemiesInRange)
        {
            enemy.GetComponentInParent<playerHealthManager>().playerTakeDamage(explosionDamage);
        }
        isExploding = false;
        GameObject effect = Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(effect, 1.5f);
    }
        public void ResetColor()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].material.color = originalColors[i];
            }
        }
    }
}

