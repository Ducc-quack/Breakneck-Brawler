using UnityEngine;

public class Spear : MonoBehaviour
{
    private EnemySpears enemySpears;
    public GameObject hitEffect;
    public float activeTime = 3f;
    public int attackDamage = 2;
    public bool isLaunched;
    void Update()
    {
        if (!isLaunched) return;
        activeTime -= Time.deltaTime;

        if (activeTime <= 0) Destroy(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"spear hit: {collision.gameObject.name} | Root: {collision.transform.root.name} | tag: {collision.gameObject.tag} | isLaunched: {isLaunched}");
        if (!isLaunched) return;
        if (collision.gameObject.CompareTag("Enemy") || collision.transform.root.CompareTag("Enemy")) return;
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
