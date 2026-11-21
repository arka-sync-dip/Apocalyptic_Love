using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ZombieChase : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float stopDistance = 0.6f;
    [SerializeField] private Animator animator;

    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 1f;

    private Rigidbody2D rb;
    private Transform player;
    private Vector2 moveDir;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        moveDir = Vector2.zero;

        if (player != null)
        {
            Vector2 toPlayer = player.position - transform.position;
            float dist = toPlayer.magnitude;

            if (dist <= detectionRange && dist > stopDistance)
                moveDir = toPlayer.normalized;
        }

        bool isMoving = moveDir.sqrMagnitude > 0.01f;
        animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            animator.SetFloat("MoveX", moveDir.x);
            animator.SetFloat("MoveY", moveDir.y);
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null) health.TakeDamage(damage);
    }

    // Draws the detection range in the Scene view when the zombie is selected
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}