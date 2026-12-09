using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject bullet;
    public GameObject hitEffect;
    public float activeTime = 3f;
    public int attackDamage = 20;
    public LayerMask enemyLayer;
    void Update()
    {
        activeTime -= Time.deltaTime;

        if (activeTime <= 0) Destroy(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision)
    {
        GameObject effect = Instantiate(hitEffect, transform.position, Quaternion.identity);
        if (collision != null && collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.gameObject.TryGetComponent(out HealthManager healthManager))
            {
                healthManager.TakeDamage(attackDamage);    
            }
            
        }
        Destroy(effect, 5f);
        Debug.Log("Bullet hit" + collision.gameObject.name + "on layer" + LayerMask.LayerToName(collision.gameObject.layer));
        Destroy(gameObject);

    }

}
