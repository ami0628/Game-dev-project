
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// detects when player is near repair panels, checks items and updates dialogue box
public class RepairPanel : MonoBehaviour
{
    public static RepairPanel ActivePanel { get; private set; }
    private static readonly List<RepairPanel> AllPanels = new List<RepairPanel>();

    [Header("System Repair")]
    public string panelName = "Ship System";
    public ItemData[] requiredItems;
    public string objectiveId;

    [Header("References")]
    public ResourceCollector playerResources;
    public Renderer panelRenderer;
    public TextMeshProUGUI interactionText;
    public GameObject winPanel;

    [Header("Legacy Fallback")]
    public int resourcesRequired = 3;

    public Color brokenColor = Color.red;
    public Color repairedColor = Color.green;

    private bool playerNearby = false;
    private bool isRepaired = false;
    private bool attemptedRepair = false;
    private readonly HashSet<ItemData> installedItems = new HashSet<ItemData>();

    public bool IsRepaired => isRepaired;
    public bool UsesSpecificItems
    {
        get
        {
            if (requiredItems == null) return false;
            for (int i = 0; i < requiredItems.Length; i++)
                if (requiredItems[i] != null) return true;
            return false;
        }
    }

    string DialogueSourceId => "panel_" + GetInstanceID();

    void Awake()
    {
        if (!AllPanels.Contains(this))
            AllPanels.Add(this);
    }

    void OnDestroy()
    {
        AllPanels.Remove(this);
        if (ActivePanel == this)
            ActivePanel = null;
    }

    void OnDisable()
    {
        if (ActivePanel == this)
        {
            ActivePanel = null;
            playerNearby = false;
            SetMessage("");
        }
    }

    void Start()
    {

        FindSceneReferences();
        FindPlayerResources();

        // Hide win screen at the beginning
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        SetMessage("");
    }

    void FindSceneReferences()
    {
        if (interactionText == null)
        {
            foreach (var t in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            {
                if (t.gameObject.scene.IsValid() && t.gameObject.name == "interaction text")
                {
                    interactionText = t;
                    break;
                }
            }
        }

        if (winPanel == null)
        {
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go.scene.IsValid() && go.name == "WinScreen")
                {
                    winPanel = go;
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (playerResources == null)
        {
            FindPlayerResources();
        }

        if (!playerNearby || isRepaired)
            return;

        if (InventoryManager.IsOpen)
            return;

        if (UsesSpecificItems)
        {
            RefreshPrompt();
            return;
        }

        if (playerResources == null)
            return;

        RefreshPrompt();

        if (InventoryManager.Pressed("Interact"))
        {
            Repair();
        }
    }

    // Returns true if this panel still needs the given item to complete its repair.
    public bool NeedsItem(ItemData item)
    {
        if (isRepaired || !UsesSpecificItems || item == null)
            return false;

        if (installedItems.Contains(item))
            return false;

        for (int i = 0; i < requiredItems.Length; i++)
        {
            if (requiredItems[i] == item)
                return true;
        }
        return false;
    }

    // Returns the list of required ItemData assets not yet installed in this panel.
    public List<ItemData> GetMissingItems()
    {
        var missing = new List<ItemData>();
        if (requiredItems == null) return missing;

        for (int i = 0; i < requiredItems.Length; i++)
        {
            var item = requiredItems[i];
            if (item != null && !installedItems.Contains(item))
                missing.Add(item);
        }
        return missing;
    }

    // Installs a required item into this panel and completes the repair when all items are installed.
    public bool TryUseItem(ItemData item)
    {
        if (!NeedsItem(item))
            return false;

        installedItems.Add(item);

        if (playerResources != null && playerResources.resourceCount > 0)
            playerResources.UseResource();

        var missing = GetMissingItems();
        if (missing.Count == 0)
        {
            CompleteRepair();
        }
        else
        {
            if (panelRenderer != null)
            {
                int totalValid = 0;
                for (int i = 0; i < requiredItems.Length; i++)
                    if (requiredItems[i] != null) totalValid++;
                float progress = totalValid > 0 ? (float)installedItems.Count / totalValid : 0f;
                panelRenderer.material.color = Color.Lerp(brokenColor, repairedColor, progress);
            }
            RefreshPrompt();
        }

        return true;
    }

    public static RepairPanel FindPanelNeedingItem(ItemData item)
    {
        if (item == null) return null;
        for (int i = 0; i < AllPanels.Count; i++)
        {
            var p = AllPanels[i];
            if (p != null && p.NeedsItem(item))
                return p;
        }
        return null;
    }

    static bool AllShipPanelsRepaired()
    {
        bool foundAny = false;
        for (int i = 0; i < AllPanels.Count; i++)
        {
            var p = AllPanels[i];
            if (p == null || !p.UsesSpecificItems) continue;
            foundAny = true;
            if (!p.isRepaired) return false;
        }
        return foundAny;
    }

    void CompleteRepair()
    {
        isRepaired = true;

        if (panelRenderer != null)
        {
            panelRenderer.material.color = repairedColor;
        }

        if (!string.IsNullOrEmpty(objectiveId) && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.CompleteSubtask(objectiveId);
        }

        FindSceneReferences();

        if (AllShipPanelsRepaired())
        {
            ShowDialogue("All ship systems are back online! Your memories return—the ship is ready for takeoff.", 7f, "panel_complete_" + GetInstanceID());
            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }
            Debug.Log("SUCCESS: All ship panels repaired! Player wins!");
        }
        else
        {
            ShowDialogue(panelName + " repaired! Power is returning to this section of the ship.", 4.5f, "panel_complete_" + GetInstanceID());
            Debug.Log("SUCCESS: " + panelName + " repaired!");
        }
    }

    // Updates the interaction message
    public void RefreshPrompt()
    {
        if (UsesSpecificItems)
        {
            if (isRepaired)
            {
                ShowDialogue(panelName + " repaired!", 3f, "panel_complete_" + GetInstanceID());
                return;
            }

            var missing = GetMissingItems();
            var readyNames = new List<string>();
            var neededNames = new List<string>();
            for (int i = 0; i < missing.Count; i++)
            {
                var item = missing[i];
                string itemLabel = string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName;
                if (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(item))
                    readyNames.Add(itemLabel);
                else
                    neededNames.Add(itemLabel);
            }

            string invKey = InventoryManager.Bound("Inventory");
            if (readyNames.Count > 0)
            {
                string msg = "The " + panelName + " panel can be repaired now—you have " +
                             string.Join(", ", readyNames) + ". Open your inventory (" + invKey + ") and use it here.";
                if (neededNames.Count > 0)
                    msg += " Still missing: " + string.Join(", ", neededNames) + ".";
                ShowDialogue(msg, 0f, DialogueSourceId);
            }
            else if (neededNames.Count > 0)
            {
                ShowDialogue("The " + panelName + " panel is damaged. Venture outside the ship to find " +
                             string.Join(", ", neededNames) + " to restore it.", 0f, DialogueSourceId);
            }
            return;
        }

        if (playerResources == null)
        {
            Debug.LogError("No ResourceCollector assigned!");
            return;
        }

        if (playerResources.resourceCount >= resourcesRequired)
        {
            ShowDialogue("The " + panelName + " can be repaired now. Interact (" +
                         InventoryManager.Bound("Interact") + ") with the panel to restore power.", 0f, DialogueSourceId);
        }
        else
        {
            ShowDialogue("The " + panelName + " needs " + resourcesRequired + " resources to repair (" +
                         playerResources.resourceCount + "/" + resourcesRequired + ").", 0f, DialogueSourceId);
        }
    }

    // Repairs the ship when Interact is pressed (legacy mode)
    void Repair()
    {
        // Check if the player has enough resources
        if (playerResources.resourceCount < resourcesRequired)
        {
            attemptedRepair = true;

            RefreshPrompt();

            Debug.Log("Repair failed: Not enough resources!");
            return;
        }

        // Spend the required resources
        for (int i = 0; i < resourcesRequired; i++)
        {
            if (!playerResources.UseResource())
            {
                Debug.LogError("Could not spend resources!");
                return;
            }
        }

        // Mark the panel as repaired
        isRepaired = true;

        // Change panel colour to green
        if (panelRenderer != null)
        {
            panelRenderer.material.color = repairedColor;
        }

        // Display victory message
        ShowDialogue("All ship systems are back online! Your memories return—the ship is ready for takeoff.", 7f, "panel_complete_" + GetInstanceID());

        // Activate the win screen
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        Debug.Log("SUCCESS: Ship repaired! Player wins!");
    }

    void ShowDialogue(string message, float duration, string sourceId)
    {
        ClearLegacyText();
        InventoryManager.ShowDialogue(panelName + " Panel", message, duration, sourceId);
    }

    void ClearLegacyText()
    {
        if (interactionText == null)
        {
            FindSceneReferences();
        }
        if (interactionText != null)
        {
            interactionText.text = "";
        }
    }

    // Displays interaction messages
    void SetMessage(string message)
    {
        ClearLegacyText();
        if (string.IsNullOrEmpty(message))
        {
            InventoryManager.ClearDialogue(DialogueSourceId);
        }
        else
        {
            InventoryManager.ShowDialogue(panelName + " Panel", message, 0f, DialogueSourceId);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        FindPlayerResources();

        Debug.Log("RepairPanel: Something entered trigger: "
            + other.name);

        // Check the player and its parent object
        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            Debug.Log("RepairPanel: PLAYER DETECTED!");

            playerNearby = true;
            attemptedRepair = false;
            ActivePanel = this;

            RefreshPrompt();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (playerNearby) return;

        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            playerNearby = true;
            ActivePanel = this;
            RefreshPrompt();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            Debug.Log("RepairPanel: PLAYER LEFT!");

            playerNearby = false;
            if (ActivePanel == this)
                ActivePanel = null;

            SetMessage("");
            attemptedRepair = false;
        }
    }

    void FindPlayerResources()
    {
        if (playerResources == null)
        {
            playerResources = FindAnyObjectByType<ResourceCollector>();

            if (playerResources != null)
            {
                Debug.Log("RepairPanel connected to Player!");

                Debug.Log("Current resources: "
                    + playerResources.resourceCount);
            }
        }
    }
}