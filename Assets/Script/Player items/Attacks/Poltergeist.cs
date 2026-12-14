
using System.Collections;
using UnityEngine;

public class Poltergeist : Weapon
{
    public GameObject TeaPrefab;
    public Transform[] teaSpawnPoints;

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

        // Choose a random spawn point from the array
        if (teaSpawnPoints.Length > 0)
        {
            int randomIndex = Random.Range(0, teaSpawnPoints.Length);

            Transform spawnPoint = teaSpawnPoints[randomIndex];

            if (spawnPoint != null)
            {
                Instantiate(
                    TeaPrefab,
                    spawnPoint.position,
                    spawnPoint.rotation
                );

                TeaPrefab.GetComponent<Tea>()?.IgnorePlayer(transform.root.gameObject);
            }
        }

        yield return new WaitForSeconds(attackDelay);

        canShoot = true;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Shoot();
    }
}
