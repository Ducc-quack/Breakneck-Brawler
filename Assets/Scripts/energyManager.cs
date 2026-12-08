using UnityEngine;
using UnityEngine.UI;

public class energyManager : MonoBehaviour
{
    public Slider energyMeter;
    public int maxEnergy = 100;
    public float currentEnergy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentEnergy = maxEnergy;
        energyMeter.minValue = 0;
        energyMeter.maxValue = maxEnergy;
        energyMeter.value = currentEnergy;
    }
    void Update()
    {
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
        currentEnergy += Time.deltaTime * 10;
        energyMeter.value = currentEnergy;
    }
    // Update is called once per frame
    public void LoseEnergy(int energyLoss)
    {
        currentEnergy -= energyLoss;
    }
}
