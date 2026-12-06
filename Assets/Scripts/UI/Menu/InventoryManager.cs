using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class InventoryEntry
{
    public ItemData item;
    public int count;
    public InventoryEntry(ItemData item, int count) { this.item = item; this.count = count; }
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<InventoryEntry> items = new List<InventoryEntry>();
    public Transform slotGridParent;
    public GameObject slotPrefab;

    [Header("Details Panel UI")]
    public Image detailIcon;
    public TextMeshProUGUI detailTitle;
    public TextMeshProUGUI detailType;
    public TextMeshProUGUI detailDescription;

    [Header("Starting Demo Items")]
    public List<ItemData> startingItems = new List<ItemData>();

    void Awake() => Instance = this;

    void Start()
    {
        // Populate starting demo items if list is empty
        if (items.Count == 0 && startingItems.Count > 0)
        {
            foreach (var item in startingItems)
            {
                if (item != null) items.Add(new InventoryEntry(item, 1));
            }
        }

        ClearDetails();
        RefreshUI();
    }

    void OnEnable()
    {
        RefreshUI();
    }

    public void ClearDetails()
    {
        if (detailIcon != null) detailIcon.enabled = false;
        if (detailTitle != null) detailTitle.text = "INVENTORY";
        if (detailType != null) detailType.text = "Select an item to inspect";
        if (detailDescription != null) detailDescription.text = "Resource and equipment cargo stored aboard vessel.";
    }

    public void AddItem(ItemData item, int amount = 1)
    {
        InventoryEntry existing = items.Find(x => x.item == item);
        if (existing != null)
        {
            existing.count += amount;
        }
        else
        {
            items.Add(new InventoryEntry(item, amount));
        }
        RefreshUI();
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        InventoryEntry existing = items.Find(x => x.item == item);
        return existing != null && existing.count >= amount;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        InventoryEntry existing = items.Find(x => x.item == item);
        if (existing != null && existing.count >= amount)
        {
            existing.count -= amount;
            if (existing.count <= 0) items.Remove(existing);
            RefreshUI();
            return true;
        }
        return false;
    }

    public void RefreshUI()
    {
        // Clear previous slot visuals
        foreach (Transform child in slotGridParent)
            Destroy(child.gameObject);

        // Populate slots
        foreach (var entry in items)
        {
            GameObject slotGO = Instantiate(slotPrefab, slotGridParent);
            var slotUI = slotGO.GetComponent<InventorySlotUI>();
            slotUI.Setup(entry.item, entry.count, ShowDetails);
        }
    }

    void ShowDetails(ItemData item)
    {
        if (item == null) return;
        if (detailIcon != null)
        {
            detailIcon.enabled = true;
            detailIcon.sprite = item.icon;
        }
        if (detailTitle != null) detailTitle.text = item.itemName;
        if (detailType != null) detailType.text = $"[{item.itemType.ToString().ToUpper()}]";
        if (detailDescription != null) detailDescription.text = item.description;
    }
}