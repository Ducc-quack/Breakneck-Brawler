using UnityEngine;
using UnityEngine.UI;

public class playerHealthManager : MonoBehaviour
{
    public Slider healthBar;
    public int maxHealth = 20;
    public int currentHealth;
    public bool isHit;
    private Color[] originalColor;
    public float hitPeriod;
    public float hitTimer; 
    private Renderer[] renderers;
    public DeathScreenManager deathScreenManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBar.maxValue = maxHealth;
        healthBar.minValue = 0;
        currentHealth = maxHealth;
        healthBar.value = currentHealth;
        isHit = false;

        renderers = GetComponentsInChildren<Renderer>();
        originalColor = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalColor[i] = renderers[i].material.color;
        } 
    }
    void Update()
    {
        healthBar.value = currentHealth;
        hitTimer -= Time.deltaTime;
        if (isHit == true)
        {
            if (hitTimer <= 0f)
            {
                isHit = false;
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].material.color = originalColor[i];
                }
            }
        }
    }
    // Update is called once per frame
    public void playerTakeDamage(int DamageTaken)
    {
        currentHealth -= DamageTaken;
        if (currentHealth <= 0)
        {
            deathScreenManager.ShowDeathScreen();
        }
        else
        {
            isHit = true;
            hitTimer = hitPeriod;

            foreach (Renderer r in renderers)
            {
                r.material.color = Color.red;
            }            
        }
    }
}
