using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawnPoint : MonoBehaviour
{
    [Header("Spawning")]
    [SerializeField] private ZombieChase zombiePrefab;          // must be the prefab from Assets/Prefabs
    [SerializeField] private bool activateOnStart = false;      // true = always on, false = waits for a ZombieZone
    [SerializeField] private float chaseRangeOnSpawn = 25f;

    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 20f;
    [SerializeField] private int maxRespawns = -1;              // -1 = endless, 0 = never respawn
    [SerializeField] private float minPlayerDistance = 4f;      // will not respawn this close to the player

    private Transform player;
    private bool active;
    private int respawnsDone;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        if (activateOnStart) Activate();
    }

    public void Activate()
    {
        if (active) return;
        active = true;
        Spawn();
    }

    private void Spawn()
    {
        if (zombiePrefab == null)
        {
            Debug.LogWarning($"{name}: no Zombie Prefab assigned");
            return;
        }

        // Snap to the NavMesh so the agent can always start on it
        Vector3 pos = transform.position;
        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            pos = new Vector3(hit.position.x, hit.position.y, 0f);

        ZombieChase zombie = Instantiate(zombiePrefab, pos, Quaternion.identity);
        zombie.SetDetectionRange(chaseRangeOnSpawn);

        Health health = zombie.GetComponent<Health>();
        if (health != null) health.OnDied += OnZombieDied;
    }

    private void OnZombieDied()
    {
        if (maxRespawns >= 0 && respawnsDone >= maxRespawns) return;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        // Wait until the player has moved away from this spot
        while (player != null && Vector2.Distance(player.position, transform.position) < minPlayerDistance)
            yield return new WaitForSeconds(1f);

        respawnsDone++;
        Spawn();
    }

    // Empty objects are invisible, so draw a marker you can see in the Scene view
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.4f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, minPlayerDistance);
    }
}
