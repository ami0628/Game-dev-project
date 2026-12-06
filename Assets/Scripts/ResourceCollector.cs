// Measures resource collection
using UnityEngine;
using TMPro;

public class ResourceCollector : MonoBehaviour
{
    public int resourceCount = 0;
    public TextMeshProUGUI resourceText;

    void Start()
    {
        UpdateResourceUI();
    }

    public void CollectResource()
{
    resourceCount++;

    UpdateResourceUI();

    Debug.Log("RESOURCE COLLECTED!");
    Debug.Log("Resource count: " + resourceCount);
    Debug.Log("Collector ID: " + GetInstanceID());
}
    
    public bool UseResource()
    {
        if (resourceCount > 0)
        {
            // Decrease resources if used and update text
            resourceCount--;
            UpdateResourceUI();
            Debug.Log("Resource used! Remaining: " + resourceCount);
            return true;
        }

        Debug.Log("Not enough resources!");
        return false;
    }

    void UpdateResourceUI()
    {
        if (resourceText != null)
        {
            resourceText.text = "Resources: " + resourceCount;
        }
    }


}
