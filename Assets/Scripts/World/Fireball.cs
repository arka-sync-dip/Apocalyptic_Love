using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Fireball : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private int damage = 15;
    [SerializeField] private float lifetime = 4f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore zombies, chests and other triggers (keys, zone boxes)
        if (other.CompareTag("Enemy") || other.GetComponent<Chest>() != null) return;
        if (other.isTrigger) return;

        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponent<Health>();
            if (health != null) health.TakeDamage(damage);
        }

        Destroy(gameObject);   // hits the player or any wall/gate
    }
}