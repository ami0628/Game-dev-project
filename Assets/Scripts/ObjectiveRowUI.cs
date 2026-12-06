
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectiveRowUI : MonoBehaviour
{
    [Header("Objective UI References")]
    public Image checkbox;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    public void UpdateRow(
        string title,
        string description,
        int current,
        int target,
        bool completed,
        Sprite emptySprite,
        Sprite finishedSprite)
    {
        // Update title
        titleText.text = completed ? "✓ " + title : title;

        // Update description and progress
        descriptionText.text =
            description + " (" + current + "/" + target + ")";

        // Update checkbox
        checkbox.sprite = completed ? finishedSprite : emptySprite;
    }
}
