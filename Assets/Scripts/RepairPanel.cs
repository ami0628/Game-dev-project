
using UnityEngine;
using TMPro;

public class RepairPanel : MonoBehaviour
{
    public ResourceCollector playerResources;
    public Renderer panelRenderer;
    public TextMeshProUGUI interactionText;
    public GameObject winPanel;

    public int resourcesRequired = 3;

    public Color brokenColor = Color.red;
    public Color repairedColor = Color.green;

    private bool playerNearby = false;
    private bool isRepaired = false;
    private bool attemptedRepair = false;

    void Start()
    {
        // Set the panel's initial appearance
        if (panelRenderer != null)
        {
            panelRenderer.material.color = brokenColor;
        }
        else
        {
            Debug.LogError("RepairPanel: Panel Renderer is not assigned!");
        }

        // Check resource reference
        if (playerResources == null)
        {
            playerResources = FindAnyObjectByType<ResourceCollector>();
        }

        FindPlayerResources();

        if (playerResources == null)
        {
            Debug.LogError("RepairPanel: No ResourceCollector found in the scene!");
        }
        else
        {
            Debug.Log("RepairPanel connected to: "
                + playerResources.gameObject.name);

            Debug.Log("Initial resources: "
                + playerResources.resourceCount);
        }

                // Hide win screen at the beginning
                if (winPanel != null)
                {
                    winPanel.SetActive(false);
                }

                SetMessage("");
    }

    void Update()
{
    if (playerResources == null)
    {
        FindPlayerResources();
    }

    if (!playerNearby || isRepaired || playerResources == null)
        return;

    RefreshPrompt();

    if (Input.GetKeyDown(KeyCode.E))
    {
        Repair();
    }
}

    // Updates the interaction message
    void RefreshPrompt()
{
    if (playerResources == null)
    {
        Debug.LogError("No ResourceCollector assigned!");
        return;
    }

    Debug.Log("REPAIR PANEL CHECK");
    Debug.Log("Resources detected: " + playerResources.resourceCount);
    Debug.Log("Collector ID: " + playerResources.GetInstanceID());

    if (playerResources.resourceCount >= resourcesRequired)
    {
        SetMessage("Press E to repair the ship!");
    }
    else
    {
        SetMessage("You need 3 resources to repair the ship ("
            + playerResources.resourceCount + "/3)");
    }
}

    // Repairs the ship when E is pressed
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
        SetMessage("SHIP REPAIRED! YOU WIN!");

        // Activate the win screen
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        Debug.Log("SUCCESS: Ship repaired! Player wins!");
    }

    // Displays interaction messages
    void SetMessage(string message)
    {
        if (interactionText != null)
        {
            interactionText.text = message;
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

        if (!isRepaired)
        {
            RefreshPrompt();
        }
    }
}

private void OnTriggerExit(Collider other)
{
    if (other.CompareTag("Player") ||
        other.transform.root.CompareTag("Player"))
    {
        Debug.Log("RepairPanel: PLAYER LEFT!");

        playerNearby = false;

        if (!isRepaired)
        {
            SetMessage("");
            attemptedRepair = false;
        }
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