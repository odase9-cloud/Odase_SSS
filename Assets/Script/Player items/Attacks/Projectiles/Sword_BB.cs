using UnityEngine;

public class Sword_BB : MonoBehaviour
{
    public float lifetime;
    public float damageAmount;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damageAmount);
            Destroy(gameObject);
            return;
        }
        Death death = collision.GetComponent<Death>();

        if (death != null)
        {
            death.Die();
            Destroy(gameObject);
        }
    }
}