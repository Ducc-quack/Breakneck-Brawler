using UnityEngine;
using UnityEngine.UI;

public class DeathScreenManager : MonoBehaviour
{
    public GameObject deathScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deathScreen.SetActive(false);
    }

    // Update is called once per frame
    public void ShowDeathScreen()
    {
        deathScreen.SetActive(true);
    }
}
