
using UnityEngine;

public class Sword_BB : MonoBehaviour
{
    public float lifetime;
    public float damageAmount;
    private Transform playerTransform;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health enemyHealth = collision.GetComponentInParent<Health>();

        if (enemyHealth != null)
        {
            // Remember the enemy's health before the hit.
            float healthBefore = enemyHealth.currentHealth;

            // Deal damage.
            enemyHealth.TakeDamage(damageAmount);

            // Calculate how much health the enemy actually lost.
            float actualDamage = Mathf.Min(
                damageAmount,
                healthBefore
            );

            // Find the player that spawned this blade.
            Health playerHealth = null;

            // The blade ignores the player, but we need a reference
            // to the player to heal them.
            if (playerTransform != null)
            {
                playerHealth =
                    playerTransform.GetComponentInParent<Health>();
            }

            // Heal the player by the damage dealt.
            if (playerHealth != null && actualDamage > 0f)
            {
                playerHealth.Heal(actualDamage);
            }

            return;
        }

        Death death = collision.GetComponentInParent<Death>();

        if (death != null)
        {
            death.Die();
        }
    }

    private Collider2D projectileCollider;

    public void IgnorePlayer(GameObject player)
    {
        if (player == null)
            return;

        playerTransform = player.transform;

        projectileCollider = GetComponent<Collider2D>();

        Collider2D[] playerColliders =
            player.GetComponentsInChildren<Collider2D>(true);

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