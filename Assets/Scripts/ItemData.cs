using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public string itemType;
    [TextArea] public string description;
    public GameObject worldPrefab;
}