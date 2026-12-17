using UnityEngine;
using UnityEngine.UI;

// OPTIONAL: use this instead of KeyHUD if you want key icons (your key sprite) on screen.
// Do not put KeyHUD and KeyIconHUD on the same object.
public class KeyIconHUD : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Image keyIconPrefab;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private bool tintByKeyColor = true;

    private void Start()
    {
        inventory.OnKeysChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.OnKeysChanged -= Refresh;
    }

    private void Refresh()
    {
        foreach (Transform child in iconContainer)
            Destroy(child.gameObject);

        foreach (string keyId in inventory.Keys)
        {
            Image icon = Instantiate(keyIconPrefab, iconContainer);
            icon.color = tintByKeyColor ? KeyPalette.Get(keyId) : Color.white;
        }
    }
}
