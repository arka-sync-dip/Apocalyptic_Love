using System.Collections;
using UnityEngine;

public class ZombieZone : MonoBehaviour
{
    [Header("Zone contents")]
    [SerializeField] private Transform zombieRoot;          // parent object holding spawn points (and/or placed zombies)
    [SerializeField] private float delayBetweenZombies = 0.3f;
    [SerializeField] private float chaseRangeOnWake = 25f;  // for hand-placed zombies

    private ZombieSpawnPoint[] spawnPoints;
    private ZombieChase[] placedZombies;
    private bool triggered;

    private void Awake()
    {
        if (zombieRoot == null)
        {
            Debug.LogWarning($"{name}: no Zombie Root assigned");
            return;
        }

        spawnPoints = zombieRoot.GetComponentsInChildren<ZombieSpawnPoint>(true);
        placedZombies = zombieRoot.GetComponentsInChildren<ZombieChase>(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;
        StartCoroutine(WakeZone());
    }

    private IEnumerator WakeZone()
    {
        foreach (ZombieSpawnPoint point in spawnPoints)
        {
            if (point == null) continue;
            point.Activate();
            yield return new WaitForSeconds(delayBetweenZombies);
        }

        foreach (ZombieChase zombie in placedZombies)
        {
            if (zombie == null) continue;
            zombie.gameObject.SetActive(true);
            zombie.SetDetectionRange(chaseRangeOnWake);
            yield return new WaitForSeconds(delayBetweenZombies);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (zombieRoot == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform child in zombieRoot)
            Gizmos.DrawLine(transform.position, child.position);
    }
}