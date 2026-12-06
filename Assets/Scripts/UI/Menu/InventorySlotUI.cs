using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI countText;
    public Button slotButton;

    private ItemData currentItem;
    private int currentCount;
    private System.Action<ItemData> onSlotClicked;

    public void Setup(ItemData item, int count, System.Action<ItemData> clickCallback)
    {
        currentItem = item;
        currentCount = count;
        onSlotClicked = clickCallback;

        if (item != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = item.icon;
            countText.text = count > 1 ? count.ToString() : "";
        }
        else
        {
            iconImage.enabled = false;
            countText.text = "";
        }

        slotButton.onClick.RemoveAllListeners();
        slotButton.onClick.AddListener(() => onSlotClicked?.Invoke(currentItem));
    }
}