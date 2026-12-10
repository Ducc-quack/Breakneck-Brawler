using UnityEngine;

public class Spear : MonoBehaviour
{
    public EnemySpears enemySpears;
    public GameObject hitEffect;
    public float activeTime = 3f;
    public int attackDamage = 2;
    void Update()
    {
        activeTime -= Time.deltaTime;

        if (activeTime <= 0) Destroy(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) return;
        if (collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            playerHealthManager health = collision.gameObject.GetComponentInParent<playerHealthManager>();
            if (health != null)
            {
                health.playerTakeDamage(attackDamage);    
            }            
        }

        if(hitEffect != null)
        {
            GameObject effect  = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(effect, 5f);
        }

        Destroy(gameObject);

    }

}
