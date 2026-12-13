using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieChase : MonoBehaviour
{
    [Header("Chase")]
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float repathInterval = 0.2f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 0.9f;
    [SerializeField] private float attackWindup = 0.35f;
    [SerializeField] private float attackCooldown = 1.2f;

    private NavMeshAgent agent;
    private Transform player;
    private Health playerHealth;
    private float nextRepathTime;
    private float nextAttackTime;
    private bool isAttacking;
    private Color baseColor = Color.white;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.avoidancePriority = Random.Range(30, 70);
        agent.stoppingDistance = attackRange * 0.8f;

        if (spriteRenderer != null) baseColor = spriteRenderer.color;
    }

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        else
        {
            Debug.LogWarning("Zombie could not find an object tagged Player");
        }
    }

    private void Update()
    {
        if (player == null || playerHealth == null || playerHealth.CurrentHealth <= 0)
        {
            agent.ResetPath();
            UpdateAnimation(Vector2.zero);
            return;
        }

        Vector2 toPlayer = player.position - transform.position;
        float dist = toPlayer.magnitude;

        if (isAttacking || dist > detectionRange)
        {
            agent.ResetPath();
        }
        else if (dist <= attackRange)
        {
            agent.ResetPath();
            if (Time.time >= nextAttackTime) StartCoroutine(Attack());
        }
        else if (Time.time >= nextRepathTime)
        {
            nextRepathTime = Time.time + repathInterval;
            agent.SetDestination(player.position);
        }

        UpdateAnimation(toPlayer);
    }

    private IEnumerator Attack()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        // Wind-up: the zombie flashes red so the player can see the hit coming
        if (spriteRenderer != null) spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(attackWindup);
        if (spriteRenderer != null) spriteRenderer.color = baseColor;

        // The hit only lands if the player is still close enough
        if (player != null && playerHealth != null && playerHealth.CurrentHealth > 0)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist <= attackRange + 0.2f) playerHealth.TakeDamage(damage);
        }

        isAttacking = false;
    }

    private void UpdateAnimation(Vector2 facing)
    {
        bool moving = agent.velocity.sqrMagnitude > 0.01f;
        animator.SetBool("IsMoving", moving);

        Vector2 dir = moving ? (Vector2)agent.velocity : facing;
        if (dir.sqrMagnitude > 0.001f)
        {
            dir.Normalize();
            animator.SetFloat("MoveX", dir.x);
            animator.SetFloat("MoveY", dir.y);
        }
    }

    public void SetDetectionRange(float range)
    {
        detectionRange = range;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}