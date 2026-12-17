using System.Collections;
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
    [SerializeField] private float trapWarningTime = 1f;               // seconds between opening and firing

    [Header("Reveal icons")]
    [SerializeField] private Sprite coinIcon;
    [SerializeField] private Sprite keyIcon;
    [SerializeField] private Sprite fireballIcon;
    [SerializeField] private bool tintKeyIcon = true;                  // untick if your key sprite is already coloured
    [SerializeField] private float iconHeight = 0.9f;                  // how far above the chest the icon appears
    [SerializeField] private float iconScale = 1f;
    [SerializeField] private float revealTime = 1.5f;                  // how long coin/key icons stay

    [Header("Look")]
    [SerializeField] private SpriteRenderer chestSprite;
    [SerializeField] private Sprite openedSprite;                      // optional
    [SerializeField] private bool vanishAfterOpen = true;              // chest disappears once its contents are used
    [SerializeField] private float vanishFadeTime = 0.4f;

    private bool isOpened;
    private Color openedColor = Color.white;
    private Collider2D chestCollider;

    private void Awake()
    {
        if (chestSprite == null) chestSprite = GetComponent<SpriteRenderer>();
        chestCollider = GetComponent<Collider2D>();
    }

    // Called by ChestGroup to decide what this chest holds
    public void SetContents(ChestContents newContents, string newKeyId = "")
    {
        if (isOpened) return;
        contents = newContents;
        if (!string.IsNullOrEmpty(newKeyId)) keyId = newKeyId;
    }

    public void Open(GameObject opener)
    {
        if (isOpened) return;
        isOpened = true;

        ChestContents result = contents;
        if (result == ChestContents.Random)
            result = Random.value < trapChance ? ChestContents.Fireball : ChestContents.Coins;

        if (openedSprite != null) chestSprite.sprite = openedSprite;
        else chestSprite.color = new Color(0.5f, 0.5f, 0.5f);   // greyed out when there is no opened sprite
        openedColor = chestSprite.color;

        // Stop blocking the player straight away
        if (vanishAfterOpen && chestCollider != null) chestCollider.enabled = false;

        StartCoroutine(RevealRoutine(result, opener));
    }

    private IEnumerator RevealRoutine(ChestContents result, GameObject opener)
    {
        PlayerInventory inventory = opener.GetComponent<PlayerInventory>();
        Vector3 lockedTarget = opener.transform.position;   // where the player stood when opening

        switch (result)
        {
            case ChestContents.Coins:
            {
                int amount = Random.Range(coinsMin, coinsMax + 1);
                if (inventory != null) inventory.AddCoins(amount);
                HintUI.Show($"+{amount} coins!");
                yield return StartCoroutine(ShowIcon(coinIcon, Color.white, revealTime));
                break;
            }

            case ChestContents.Key:
            {
                if (inventory != null) inventory.AddKey(keyId);
                HintUI.Show($"You found the {KeyPalette.Colored(keyId)} key!");
                Color tint = tintKeyIcon ? KeyPalette.Get(keyId) : Color.white;
                yield return StartCoroutine(ShowIcon(keyIcon, tint, revealTime));
                break;
            }

            case ChestContents.Fireball:
            {
                HintUI.Show("It's a trap!");
                yield return StartCoroutine(TrapWarning(trapWarningTime));
                ShootFireballs(lockedTarget);
                break;
            }
        }

        if (vanishAfterOpen) yield return StartCoroutine(Vanish());
    }

    private GameObject CreateIcon(Sprite sprite, Color color)
    {
        if (sprite == null) return null;

        GameObject go = new GameObject("ChestIcon");
        go.transform.position = transform.position + Vector3.up * iconHeight;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = 30;
        return go;
    }

    // Coin / key reveal: the icon pops up, floats and fades out
    private IEnumerator ShowIcon(Sprite sprite, Color color, float duration)
    {
        GameObject icon = CreateIcon(sprite, color);
        if (icon == null) yield break;

        SpriteRenderer sr = icon.GetComponent<SpriteRenderer>();
        Vector3 start = icon.transform.position;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;

            icon.transform.localScale = Vector3.one * iconScale * Mathf.Clamp01(t / 0.2f);
            icon.transform.position = start + Vector3.up * (0.4f * p);

            Color c = sr.color;
            c.a = p > 0.8f ? 1f - (p - 0.8f) / 0.2f : 1f;
            sr.color = c;

            yield return null;
        }

        Destroy(icon);
    }

    // Trap warning: the fireball icon pulses and the chest flashes red before it fires
    private IEnumerator TrapWarning(float duration)
    {
        GameObject icon = CreateIcon(fireballIcon, Color.white);
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;

            if (icon != null)
            {
                float pulse = 1f + 0.25f * Mathf.Sin(t * 20f);
                icon.transform.localScale = Vector3.one * iconScale * pulse;
            }

            chestSprite.color = Color.Lerp(openedColor, Color.red, Mathf.PingPong(t * 4f, 1f));
            yield return null;
        }

        chestSprite.color = openedColor;
        if (icon != null) Destroy(icon);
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

            // Spawn slightly away from the chest so the fireball doesn't start inside it
            Vector3 spawnPos = transform.position + (Vector3)(dir * 0.6f);
            Fireball fireball = Instantiate(fireballPrefab, spawnPos, Quaternion.identity);
            fireball.Launch(dir);
        }
    }

    // Fades the empty chest out and removes it
    private IEnumerator Vanish()
    {
        Color start = chestSprite.color;
        float t = 0f;

        while (t < vanishFadeTime)
        {
            t += Time.deltaTime;
            Color c = start;
            c.a = Mathf.Lerp(start.a, 0f, t / vanishFadeTime);
            chestSprite.color = c;
            yield return null;
        }

        Destroy(gameObject);
    }
}