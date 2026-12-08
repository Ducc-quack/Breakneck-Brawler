using UnityEngine;
using TMPro;
using System.Threading.Tasks;

public class SwingShow : MonoBehaviour
{
    public GameObject Swing;
    public playerMelee playerMelee;
    public bool isSwinging;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Swing.SetActive(false);
        isSwinging = false;
        Debug.Log("Started");
    }



    public async void ShowSwing()
    {
        Debug.Log("Async");
        Swing.SetActive(true);
        isSwinging = true;
        await Awaitable.WaitForSecondsAsync(0.25f, destroyCancellationToken);
        Swing.SetActive(false);
        isSwinging = false;
    }
}
