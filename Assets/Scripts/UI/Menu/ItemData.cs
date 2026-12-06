using UnityEngine;

public enum ItemType { Resource, Consumable, Equipment, QuestItem }

[CreateAssetMenu(fileName = "NewItem", menuName = "SpaceGame/Item")]
public class ItemData : ScriptableObject
{
    public string itemId;
    public string itemName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;
    public ItemType itemType;
    public int maxStack = 99;
}