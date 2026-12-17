using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Fireball : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private int damage = 15;
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private float spriteAngleOffset = 0f;   // 0 = sprite points right, -90 = up, 90 = down, 180 = left

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction)
    {
        direction.Normalize();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + spriteAngleOffset;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        rb.linearVelocity = direction * speed;   // use rb.velocity on older Unity versions
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore zombies, chests and other triggers (keys, coins, zone boxes)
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
