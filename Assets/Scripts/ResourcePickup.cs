
using UnityEngine;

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
                    if (InventoryManager.Instance != null)
                    {
                        InventoryManager.Instance.AddItem(itemData, Mathf.Max(1, amount));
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
}
