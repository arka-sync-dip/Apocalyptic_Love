using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private int damage = 25;
    [SerializeField] private float attackRange = 1.1f;
    [SerializeField] private float attackRadius = 0.7f;
    [SerializeField] private float attackCooldown = 0.4f;

    private float nextAttackTime;

    private void OnEnable()
    {
        attackAction.action.Enable();
        attackAction.action.performed += OnAttack;
    }

    private void OnDisable()
    {
        attackAction.action.performed -= OnAttack;
        attackAction.action.Disable();
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        Vector2 center = (Vector2)transform.position + movement.FacingDirection * attackRange;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, attackRadius);

        foreach (Collider2D hit in hits)
        {
            // Hitting a chest opens it
            Chest chest = hit.GetComponent<Chest>();
            if (chest != null)
            {
                chest.Open(gameObject);
                continue;
            }

            if (!hit.CompareTag("Enemy")) continue;

            Health health = hit.GetComponent<Health>();
            if (health != null) health.TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 dir = movement != null ? movement.FacingDirection : Vector2.down;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere((Vector2)transform.position + dir * attackRange, attackRadius);
    }
}
