using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class playerMelee : MonoBehaviour
{
    public Transform attackOrigin;
    public float attackRadius = 1f;
    public LayerMask enemyMask;
    public int attackDamage = 20;
    public float attackCooldown=.5f;
    public float currentCooldown;
    public int energyCost;
    public energyManager energyManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && currentCooldown <= 0 && energyManager.currentEnergy > energyCost)
        {
            Collider[] enemiesInRange = Physics.OverlapSphere(attackOrigin.position, attackRadius, enemyMask);
            foreach (var enemy in enemiesInRange)
            {
                enemy.GetComponentInParent<HealthManager>().TakeDamage(attackDamage);
            }
            currentCooldown = attackCooldown;
            energyManager.LoseEnergy(energyCost);
        }
        currentCooldown -= Time.deltaTime;
    }
}
