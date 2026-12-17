
using System.Collections;
using UnityEngine;

public class BitterBlade : Weapon
{
    public GameObject BladePrefab;
    public Transform bladeSpawnPoint;
    public AudioSource audioSource;
    public float attackDelay;
    private bool canShoot = true;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Shoot();
    }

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

        GameObject blade = Instantiate(
            BladePrefab,
            bladeSpawnPoint.position,
            bladeSpawnPoint.rotation
        );

        Sword_BB sword = blade.GetComponent<Sword_BB>();

        if (sword != null)
        {
            sword.IgnorePlayer(transform.root.gameObject);
        }

        bool facingLeft = transform.root.localScale.x < 0;

        Vector3 bladeScale = blade.transform.localScale;
        bladeScale.x = Mathf.Abs(bladeScale.x) *
                       (facingLeft ? -1 : 1);
        blade.transform.localScale = bladeScale;

        yield return new WaitForSeconds(attackDelay);

        canShoot = true;
    }
}
