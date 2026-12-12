using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public DeathScreenManager deathScreenManager;
    public int maxHealth;
    public int currentHealth;
    public Slider healthBar;
    public GameObject healthObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthObj.SetActive(true);
        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        currentHealth = maxHealth;
    }
    void Update()
    {
        healthBar.value = currentHealth;
    }
    // Update is called once per frame
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            deathScreenManager.enemiesInLevel -= 1;
            healthObj.SetActive(false);
        }
    }
}
