using System.Linq;
using TMPro;
using UnityEngine;

public class KeyHUD : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text keyText;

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
        keyText.text = inventory.Keys.Count == 0
            ? "Keys: none"
            : "Keys: " + string.Join("  ", inventory.Keys.Select(KeyPalette.Colored));
    }
}
