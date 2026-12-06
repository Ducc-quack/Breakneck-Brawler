using UnityEngine;

public class BulletFire : MonoBehaviour
{
    public Rigidbody projectile;
    public KeyCode fireKey1 = KeyCode.Alpha1;
    public float bulletSpeed;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(fireKey1))
        {
            Debug.Log("Fire key pressed");
            Rigidbody clone;
            clone = Instantiate(projectile, transform.position, transform.rotation);

            clone.linearVelocity = transform.TransformDirection(Vector3.forward * bulletSpeed);
        }
    }
}
