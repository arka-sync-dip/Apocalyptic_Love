using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    [SerializeField] private string keyId = "Red";
    [SerializeField] private bool tintByKeyColor = true;   // untick if your key sprite is already coloured

    private void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && tintByKeyColor) sr.color = KeyPalette.Get(keyId);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory == null) return;

        inventory.AddKey(keyId);
        HintUI.Show($"Picked up the {KeyPalette.Colored(keyId)} key");
        Destroy(gameObject);
    }
}
