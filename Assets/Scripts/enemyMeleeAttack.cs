using UnityEngine;

public class enemyMeleeAttack : MonoBehaviour
{
    public playerHealthManager playerHealthManager;
    public enemyNavMesh enemyNavMesh;
    public enemyThrow enemyThrow;
    public Transform attackOrigin;
    public bool isAttacking;
    public float attackRadius = 1f;
    public LayerMask playerMask;
    public int attackDamage = 20;
    public float attackCooldown = 1.5f;
    public float currentCooldown;
   public SwingShow swingShow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
    }

    // Update is called once per frame
    void Update()
    {
        if (!enemyNavMesh.playerTooClose && enemyNavMesh.playerTooFar && currentCooldown <= 0 && !enemyThrow.isThrowing && enemyNavMesh.currentDashTimer > 0)
        {
            Attack();
        }
        currentCooldown -= Time.deltaTime;
    }

    public void Attack()
    {
        if (enemyThrow.isThrowing) return;
        isAttacking = true;
        Collider[] enemiesInRange = Physics.OverlapSphere(attackOrigin.position, attackRadius, playerMask);
        foreach (var enemy in enemiesInRange)
        {
            enemy.GetComponentInParent<playerHealthManager>().playerTakeDamage();
        }
        currentCooldown = attackCooldown;
        swingShow.ShowSwing();
        isAttacking = false;
    }
}
