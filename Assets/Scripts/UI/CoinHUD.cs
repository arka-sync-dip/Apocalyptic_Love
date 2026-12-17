using TMPro;
using UnityEngine;

public class CoinHUD : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text coinText;

    private void Start()
    {
        inventory.OnCoinsChanged += Refresh;
        Refresh(inventory.Coins);
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.OnCoinsChanged -= Refresh;
    }

    private void Refresh(int coins)
    {
        coinText.text = $"Coins: {coins}";
    }
}
