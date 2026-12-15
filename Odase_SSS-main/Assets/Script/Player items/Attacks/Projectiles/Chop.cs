
using UnityEngine;

public class Chop : MonoBehaviour
{
    public float lifetime;
    public float forceAmount;
    public Rigidbody2D rb;
    public float damageAmount;

    public float direction = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.AddForce(
                transform.right * forceAmount * direction,
                ForceMode2D.Impulse
            );
        }

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damageAmount);
            
            return;
        }

        Death death = collision.GetComponent<Death>();

        if (death != null)
        {
            death.Die();
            
        }
    }
    private Collider2D projectileCollider;

    public void IgnorePlayer(GameObject player)
    {
        projectileCollider = GetComponent<Collider2D>();

        Collider2D[] playerColliders =
            player.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D playerCollider in playerColliders)
        {
            if (projectileCollider != null)
            {
                Physics2D.IgnoreCollision(
                    projectileCollider,
                    playerCollider
                );
            }
        }
    }
}