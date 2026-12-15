using System.Collections;
using UnityEngine;

public class ThroatChop : Weapon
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

        blade.GetComponent<Chop>()?.IgnorePlayer(transform.root.gameObject);

        // Determine the player's facing direction.
        bool facingLeft = transform.root.localScale.x < 0;

        // Set the projectile's launch direction.
        Chop projectile = blade.GetComponent<Chop>();

        if (projectile != null)
        {
            projectile.direction = facingLeft ? -1f : 1f;
        }

        // Flip the projectile's appearance when facing left.
        Vector3 scale = blade.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (facingLeft ? -1f : 1f);
        blade.transform.localScale = scale;

        if (projectile != null)
        {
            projectile.direction = facingLeft ? -1f : 1f;
        }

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
