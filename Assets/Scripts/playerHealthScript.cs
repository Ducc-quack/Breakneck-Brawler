using UnityEngine;

public class playerHealthManager : MonoBehaviour
{
    public bool isHit;
    private Color[] originalColor;
    public float hitPeriod;
    public float hitTimer; 
    private Renderer[] renderers;
    public DeathScreenManager deathScreenManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
    public void playerTakeDamage()
    {
        if (isHit == true)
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
