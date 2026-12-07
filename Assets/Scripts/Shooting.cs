using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Transform bulletOrigin;
    public GameObject bulletPrefab;
    public KeyCode Fire1 = KeyCode.Alpha1;

    public float bulletForce = 20f;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(Fire1))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.position, bulletOrigin.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(bulletOrigin.forward * bulletForce, ForceMode.Impulse);
    }
}
