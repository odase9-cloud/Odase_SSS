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

        // Spawn the blade at the spawn point.
        GameObject blade = Instantiate(
            BladePrefab,
            bladeSpawnPoint.position,
            bladeSpawnPoint.rotation
        );

        blade.GetComponent<Sword_BB>()?.IgnorePlayer(transform.root.gameObject);

        // Check which direction the player is facing.
        bool facingLeft = transform.root.localScale.x < 0;

        // Mirror the blade horizontally when the player faces left.
        Vector3 bladeScale = blade.transform.localScale;
        bladeScale.x = Mathf.Abs(bladeScale.x) * (facingLeft ? -1 : 1);
        blade.transform.localScale = bladeScale;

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
