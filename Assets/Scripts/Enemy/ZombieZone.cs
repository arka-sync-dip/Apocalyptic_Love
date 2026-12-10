using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ZombieZone : MonoBehaviour
{
    [Header("Zombies")]
    [SerializeField] private Transform zombieRoot;          // parent object that holds the zone's zombies
    [SerializeField] private float delayBetweenZombies = 0.3f;
    [SerializeField] private float chaseRangeOnWake = 25f;  // how far they can chase once awake

    private ZombieChase[] zombies;
    private bool triggered;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        if (zombieRoot != null)
            zombies = zombieRoot.GetComponentsInChildren<ZombieChase>(true);
        else
            Debug.LogWarning($"{name}: no Zombie Root assigned");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;
        StartCoroutine(WakeZombies());
    }

    private IEnumerator WakeZombies()
    {
        foreach (ZombieChase zombie in zombies)
        {
            if (zombie == null) continue;

            zombie.gameObject.SetActive(true);
            yield return new WaitForSeconds(delayBetweenZombies);
        }
    }

    // Draws yellow lines to the zone's zombies while you edit
    private void OnDrawGizmosSelected()
    {
        if (zombieRoot == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform child in zombieRoot)
            Gizmos.DrawLine(transform.position, child.position);
    }
}