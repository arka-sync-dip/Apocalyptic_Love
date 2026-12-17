using UnityEngine;

// Put this on a parent object whose children are the chests of one room.
// It guarantees that exactly one of them holds the key.
public class ChestGroup : MonoBehaviour
{
    [SerializeField] private string keyId = "Red";       // must match the Required Key Id of the gate
    [SerializeField] private bool debugLogKeyChest = false;

    private void Start()
    {
        Chest[] chests = GetComponentsInChildren<Chest>(true);

        if (chests.Length == 0)
        {
            Debug.LogWarning($"{name}: no chests found under this object");
            return;
        }

        if (chests.Length == 1)
            Debug.LogWarning($"{name}: only one chest, so it will always hold the key. Use 3 or more for a mystery.");

        int keyIndex = Random.Range(0, chests.Length);

        for (int i = 0; i < chests.Length; i++)
        {
            if (i == keyIndex)
            {
                chests[i].SetContents(ChestContents.Key, keyId);
                if (debugLogKeyChest) Debug.Log($"{name}: the {keyId} key is in {chests[i].name}");
            }
            else
            {
                chests[i].SetContents(ChestContents.Random);   // coins, or a trap by Trap Chance
            }
        }
    }
}