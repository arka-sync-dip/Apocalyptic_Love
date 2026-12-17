using System.Collections;
using UnityEngine;

// Put this on an object with a Box Collider 2D (Is Trigger ticked). Add the collider FIRST, then this script.
public class ZombieZone : MonoBehaviour
{
    [Header("Zone contents")]
    [SerializeField] private Transform zombieRoot;          // parent object holding spawn points (and/or hand-placed zombies)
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
            spawnPoints = new ZombieSpawnPoint[0];
            placedZombies = new ZombieChase[0];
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

    // Draws yellow lines to the zone's spawn points / zombies while you edit
    private void OnDrawGizmosSelected()
    {
        if (zombieRoot == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform child in zombieRoot)
            Gizmos.DrawLine(transform.position, child.position);
    }
}
