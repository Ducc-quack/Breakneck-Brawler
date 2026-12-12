using UnityEngine;

public class DeathScreenManager : MonoBehaviour
{
    public GameObject winScreen;
    public GameObject winButtons;
    public GameObject deathScreen;
    public GameObject deathButtons;
    public int enemiesInLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deathScreen.SetActive(false);
        deathButtons.SetActive(false);
        winScreen.SetActive(false);
        winButtons.SetActive(false);
    }

    // Update is called once per frame
    public void ShowDeathScreen()
    {
        deathScreen.SetActive(true);
        deathButtons.SetActive(true);
    }

    void Update()
    {
        if (enemiesInLevel == 0)
        {
            winScreen.SetActive(true);
            winButtons.SetActive(true);
        }
    }
}
