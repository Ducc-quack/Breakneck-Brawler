using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    public void PlayBoss1()
    {
        SceneManager.LoadScene(1);
    }
    public void PlayBoss2()
    {
        SceneManager.LoadScene(2);
    }
    public void PlayBoss3()
    {
        SceneManager.LoadScene(3);
    }

    public void DeathRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
