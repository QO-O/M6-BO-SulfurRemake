using UnityEngine;

public class Pistol : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public float fireRate = 0.1f;
    private float nextFire = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            transform.Rotate(0, 1000f * Time.deltaTime, 0);

        }
        transform.Rotate(0, 50f * Time.deltaTime, 0);
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        //PlayNoise("PEW! BOOMMMM!!!")
    }
}