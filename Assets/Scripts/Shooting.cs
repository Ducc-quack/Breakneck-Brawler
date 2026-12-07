using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Transform bulletOrigin;
    public GameObject bulletPrefab;
    public KeyCode Fire1 = KeyCode.Alpha1;

    public float bulletForce = 20f;
    public float bulletCooldown = 0.5f;
    public float currentCooldown = 0f;
    public int energyCost;
    public energyManager energyManager;

    // Update is called once per frame
    void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (Input.GetKeyDown(Fire1) && currentCooldown <= 0 && energyManager.currentEnergy > energyCost)
        {
            currentCooldown = bulletCooldown;
            Shoot();
            energyManager.LoseEnergy(energyCost); 
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.position, bulletOrigin.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(bulletOrigin.forward * bulletForce, ForceMode.Impulse);
    }
}
