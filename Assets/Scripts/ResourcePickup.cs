
using UnityEngine;


// Attached to collectible resources. Adds the item to InventoryManager on trigger,
// advances the matching collection objective, and displays a memory/story log in the dialogue box.
public class ResourcePickup : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        Debug.Log("Something entered the resource: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected!");

            ResourceCollector collector =
                other.GetComponent<ResourceCollector>();

            if (collector != null)
            {
                collected = true;
                collector.CollectResource();

                if (itemData != null)
                {
                    int qty = Mathf.Max(1, amount);
                    if (InventoryManager.Instance != null)
                    {
                        InventoryManager.Instance.AddItem(itemData, qty);
                        UpdateObjectiveAndStory(itemData, qty);
                    }
                    else
                    {
                        Debug.LogWarning("InventoryManager.Instance not found; could not add " + itemData.name + " to inventory.");
                    }
                }

                Destroy(gameObject);
            }
            else
            {
                Debug.LogError(
                    "ResourceCollector not found on the Player!"
                );
            }
        }
    }

    // Maps the picked-up ItemData asset to its objective subtask ID and a story/memory dialogue line
    static void UpdateObjectiveAndStory(ItemData item, int qty)
    {
        string key = item.name.ToLowerInvariant();
        string displayName = string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName;
        string msg;

        if (key.Contains("generator"))
        {
            InventoryManager.Instance.AddProgress("collect_gen", qty);
            msg = "Recovered " + displayName + ". Restore the ship's power by heading back to the fix the generator.";
        }
        else if (key.Contains("conductor"))
        {
            InventoryManager.Instance.AddProgress("collect_nav_conductor", qty);
            msg = "Recovered " + displayName + ". Return to the Navigation panel inside the ship to install it.";
        }
        else if (key.Contains("screen"))
        {
            InventoryManager.Instance.AddProgress("collect_nav_screen", qty);
            msg = "Recovered " + displayName + ". Bring it back to the Navigation panel inside the ship to restore navigation.";
        }
        else if (key.Contains("cog"))
        {
            InventoryManager.Instance.AddProgress("collect_engine_cog", qty);
            msg = "Recovered " + displayName + ". Return to the Engine panel inside the ship to fit it into place.";
        }
        else if (key.Contains("motor"))
        {
            InventoryManager.Instance.AddProgress("collect_engine_motor", qty);
            msg = "Recovered " + displayName + ". Bring it back to the Engine panel inside the ship to restore thrust.";
        }
        else if (key.Contains("med"))
        {
            msg = "Found a first-aid kit. Keep it in your inventory in case the creatures outside injure you.";
        }
        else
        {
            msg = "Recovered " + displayName + ".";
        }

        InventoryManager.ShowDialogue("MEMORY LOG", msg, 5f, "pickup_" + item.name);
    }
}
