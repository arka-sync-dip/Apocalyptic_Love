using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Gate : MonoBehaviour
{
    [SerializeField] private string requiredKeyId = "Red";
    [SerializeField] private bool consumeKey = true;
    [SerializeField] private bool tintByKeyColor = true;
    [SerializeField] private float openDuration = 0.5f;
    [SerializeField] private SpriteRenderer gateSprite;
    [SerializeField] private Collider2D gateCollider;
    [SerializeField] private NavMeshObstacle navObstacle;   // blocks zombie pathfinding while closed

    private bool isOpen;

    private void OnValidate()
    {
        // Shows the right colour in the Scene view while you edit
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (tintByKeyColor && sr != null) sr.color = KeyPalette.Get(requiredKeyId);
    }

    private void Awake()
    {
        if (gateSprite == null) gateSprite = GetComponent<SpriteRenderer>();
        if (gateCollider == null) gateCollider = GetComponent<Collider2D>();
        if (navObstacle == null) navObstacle = GetComponent<NavMeshObstacle>();
        if (tintByKeyColor) gateSprite.color = KeyPalette.Get(requiredKeyId);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isOpen || !collision.gameObject.CompareTag("Player")) return;

        PlayerInventory inventory = collision.gameObject.GetComponent<PlayerInventory>();

        if (inventory != null && inventory.HasKey(requiredKeyId))
        {
            if (consumeKey) inventory.UseKey(requiredKeyId);
            HintUI.Show("Gate unlocked");
            StartCoroutine(Open());
        }
        else
        {
            HintUI.Show($"This gate needs the {KeyPalette.Colored(requiredKeyId)} key");
        }
    }

    private IEnumerator Open()
    {
        isOpen = true;
        gateCollider.enabled = false;                          // the player can walk through
        if (navObstacle != null) navObstacle.enabled = false;  // zombies can path through too

        Color start = gateSprite.color;
        float t = 0f;
        while (t < openDuration)
        {
            t += Time.deltaTime;
            Color c = start;
            c.a = Mathf.Lerp(start.a, 0f, t / openDuration);
            gateSprite.color = c;
            yield return null;
        }

        gameObject.SetActive(false);
    }
}