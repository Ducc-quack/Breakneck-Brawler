using UnityEngine;
using UnityEngine.UI;

public class DeathScreenManager : MonoBehaviour
{
    public GameObject deathScreen;
    public GameObject deathButtons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deathScreen.SetActive(false);
        deathButtons.SetActive(false);
    }

    // Update is called once per frame
    public void ShowDeathScreen()
    {
        deathScreen.SetActive(true);
        deathButtons.SetActive(true);
    }
}
