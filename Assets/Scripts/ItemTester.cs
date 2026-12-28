using UnityEngine;

public class ItemTester : MonoBehaviour
{
    public ItemData[] testItems;

    void Start()
    {
        foreach (var item in testItems)
            if (item != null) InventoryManager.Instance.AddItem(item, 1);
    }
}