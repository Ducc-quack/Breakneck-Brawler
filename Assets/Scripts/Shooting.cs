using UnityEngine;

public class Shooting : MonoBehaviour
{
    public bool isCharging;
    private GameObject activeEffect;
    public Transform bulletOrigin;
    public GameObject bulletPrefab;
    public GameObject bigBullet;
    public KeyCode Fire1 = KeyCode.Alpha1;
    public int timesPressed;
    public float doubleShotTime;
    public float currentShotTime;
    public float bulletForce = 20f;
    public float bigBulletForce;
    public float bulletCooldown = 0.5f;
    public float currentCooldown = 0f;
    public int energyCost;
    public energyManager energyManager;
    public GameObject chargeEffect;
    public float chargeTime;
    public float bigChargeTime;
    public float currentChargeTime;

    // Update is called once per frame
    void Update()
    {
        currentChargeTime -= Time.deltaTime;
        currentShotTime -= Time.deltaTime;
        currentCooldown -= Time.deltaTime;
        if (Input.GetKeyDown(Fire1) && currentCooldown <= 0 && energyManager.currentEnergy > energyCost)
        {
            energyManager.LoseEnergy(energyCost);
            if (!isCharging)
            {
                isCharging = true;
                currentChargeTime = chargeTime;
                currentShotTime = doubleShotTime;
                timesPressed = 1;
                activeEffect = Instantiate(chargeEffect, bulletOrigin.position, bulletOrigin.rotation, bulletOrigin);
                Shooted();
            }
            else if (currentShotTime > 0)
            {
                timesPressed += 1;
                if (timesPressed == 2)
                {
                    currentChargeTime = bigChargeTime;
                }
            }
        }
        if (currentChargeTime <= 0 && isCharging)
        {
            isCharging = false;
            currentCooldown = bulletCooldown;
            Destroy(activeEffect);
            if (timesPressed >= 2)
            {
                BigBulletShoot();
            }
            else
            {
                Shoot();
            }
        }   
    }

    void Shooted()
    {
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.position, bulletOrigin.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(bulletOrigin.forward * bulletForce, ForceMode.Impulse);
        timesPressed = 0;
    }

    void BigBulletShoot()
    {
        GameObject bullet = Instantiate(bigBullet, bulletOrigin.position, bulletOrigin.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(bulletOrigin.forward * bigBulletForce, ForceMode.Impulse);
        timesPressed = 0;
    }
}
