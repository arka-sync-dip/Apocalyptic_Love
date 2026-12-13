using UnityEngine;

public enum ChestContents { Random, Coins, Key, Fireball }

public class Chest : MonoBehaviour
{
    [Header("Contents")]
    [SerializeField] private ChestContents contents = ChestContents.Random;
    [SerializeField] private string keyId = "Red";            // used when Contents = Key

    [Header("Coins")]
    [SerializeField] private int coinsMin = 5;
    [SerializeField] private int coinsMax = 25;

    [Header("Trap")]
    [SerializeField, Range(0f, 1f)] private float trapChance = 0.35f;  // used when Contents = Random
    [SerializeField] private Fireball fireballPrefab;
    [SerializeField] private int fireballCount = 3;
    [SerializeField] private float fireballSpread = 25f;               // degrees between fireballs

    [Header("Look")]
    [SerializeField] private SpriteRenderer chestSprite;
    [SerializeField] private Sprite openedSprite;                      // optional

    private bool isOpened;

    private void Awake()
    {
        if (chestSprite == null) chestSprite = GetComponent<SpriteRenderer>();
    }

    public void Open(GameObject opener)
    {
        if (isOpened) return;
        isOpened = true;

        ChestContents result = contents;
        if (result == ChestContents.Random)
            result = Random.value < trapChance ? ChestContents.Fireball : ChestContents.Coins;

        PlayerInventory inventory = opener.GetComponent<PlayerInventory>();

        switch (result)
        {
            case ChestContents.Coins:
                int amount = Random.Range(coinsMin, coinsMax + 1);
                if (inventory != null) inventory.AddCoins(amount);
                HintUI.Show($"+{amount} coins!");
                break;

            case ChestContents.Key:
                if (inventory != null) inventory.AddKey(keyId);
                HintUI.Show($"You found the {KeyPalette.Colored(keyId)} key!");
                break;

            case ChestContents.Fireball:
                HintUI.Show("It's a trap!");
                ShootFireballs(opener.transform.position);
                break;
        }

        if (openedSprite != null) chestSprite.sprite = openedSprite;
        else chestSprite.color = new Color(0.5f, 0.5f, 0.5f);   // greyed out when there's no opened sprite
    }

    private void ShootFireballs(Vector3 target)
    {
        if (fireballPrefab == null)
        {
            Debug.LogWarning("Chest has no Fireball Prefab assigned");
            return;
        }

        Vector2 toTarget = (target - transform.position).normalized;
        float baseAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - fireballSpread * (fireballCount - 1) * 0.5f;

        for (int i = 0; i < fireballCount; i++)
        {
            float angle = (startAngle + fireballSpread * i) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            Fireball fireball = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
            fireball.Launch(dir);
        }
    }
}