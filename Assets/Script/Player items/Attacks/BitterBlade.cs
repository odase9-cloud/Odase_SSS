using System.Collections;
using UnityEngine;

public class BitterBlade : Weapon
{
    public GameObject BladePrefab;
    public Transform bladeSpawnPoint;
    public AudioSource audioSource;
    public float attackDelay;
    private bool canShoot = true;
    public override void Shoot()
    {
        if (canShoot)
        {
            StartCoroutine(ShootWithDelay());
        }
    }

    IEnumerator ShootWithDelay()
    {
        canShoot = false;

        if (audioSource != null)
        {
            audioSource.Play();
        }

        Instantiate(
            BladePrefab,
            bladeSpawnPoint.position,
            bladeSpawnPoint.rotation
        );

        yield return new WaitForSeconds(attackDelay);

        canShoot = true;
    }

    // Start is called once before the first execution of Update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        Shoot();
    }
}
