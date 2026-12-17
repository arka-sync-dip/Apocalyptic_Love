using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private readonly HashSet<string> keys = new HashSet<string>();

    public int Coins { get; private set; }

    public event Action OnKeysChanged;
    public event Action<int> OnCoinsChanged;

    public IReadOnlyCollection<string> Keys => keys;

    public bool HasKey(string keyId) => keys.Contains(keyId);

    public void AddKey(string keyId)
    {
        if (keys.Add(keyId)) OnKeysChanged?.Invoke();
    }

    public bool UseKey(string keyId)
    {
        bool removed = keys.Remove(keyId);
        if (removed) OnKeysChanged?.Invoke();
        return removed;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        OnCoinsChanged?.Invoke(Coins);
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount) return false;
        Coins -= amount;
        OnCoinsChanged?.Invoke(Coins);
        return true;
    }
}
