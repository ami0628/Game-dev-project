
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ObjectiveChecklistUI : MonoBehaviour
{
    public static ObjectiveChecklistUI Instance;

    [Header("Checklist Settings")]
    public Transform checklistParent;
    public GameObject objectiveRowPrefab;

    [Header("Checkbox Sprites")]
    public Sprite checkEmpty;
    public Sprite checkFinished;

    private Dictionary<string, Objective> objectives =
        new Dictionary<string, Objective>();

    [System.Serializable]
    public class Objective
    {
        public string id;
        public string title;
        public string description;
        public int currentProgress;
        public int targetProgress;
        public bool completed;
        public ObjectiveRowUI rowUI;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Duplicate ObjectiveChecklistUI found!");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Debug.Log("ObjectiveChecklistUI: Awake successful.");
    }

    private void Start()
    {
        Debug.Log("ObjectiveChecklistUI: Start has executed.");

        if (checklistParent == null)
        {
            Debug.LogError("Checklist Parent is NOT assigned!");
            return;
        }

        if (objectiveRowPrefab == null)
        {
            Debug.LogError("Objective Row Prefab is NOT assigned!");
            return;
        }

        Debug.Log("Checklist Parent: " + checklistParent.name);
        Debug.Log("Objective Prefab: " + objectiveRowPrefab.name);

        AddObjective(
            "scrap",
            "Collect Scrap",
            "Collect 3 pieces of scrap.",
            3
        );

        AddObjective(
            "repair",
            "Repair Ship Systems",
            "Repair all damaged ship systems.",
            3
        );

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            checklistParent as RectTransform
        );

        Debug.Log("ObjectiveChecklistUI: Finished creating objectives.");
    }

    public void AddObjective(
        string id,
        string title,
        string description,
        int targetProgress)
    {
        if (objectives.ContainsKey(id))
        {
            Debug.LogWarning("Objective already exists: " + id);
            return;
        }

        GameObject newRow = Instantiate(
            objectiveRowPrefab,
            checklistParent,
            false
        );

        newRow.name = "ObjectiveRow_" + id;
        newRow.SetActive(true);

        RectTransform rowRect =
            newRow.GetComponent<RectTransform>();

        if (rowRect != null)
        {
            rowRect.localScale = Vector3.one;
        }

        Debug.Log("Created objective row: " + newRow.name);

        ObjectiveRowUI rowUI =
            newRow.GetComponent<ObjectiveRowUI>();

        if (rowUI == null)
        {
            Debug.LogError(
                "ObjectiveRow prefab has no ObjectiveRowUI component!"
            );

            Destroy(newRow);
            return;
        }

        if (rowUI.checkbox == null ||
            rowUI.titleText == null ||
            rowUI.descriptionText == null)
        {
            Debug.LogError(
                "ObjectiveRowUI has missing Inspector references. " +
                "Check Checkbox, Title Text and Description Text."
            );

            Destroy(newRow);
            return;
        }

        Objective objective = new Objective
        {
            id = id,
            title = title,
            description = description,
            currentProgress = 0,
            targetProgress = targetProgress,
            completed = false,
            rowUI = rowUI
        };

        objectives.Add(id, objective);

        UpdateObjectiveDisplay(objective);

        Debug.Log("Successfully configured: " + title);
    }

    public void SetProgress(string id, int current, int target)
    {
        if (!objectives.ContainsKey(id))
        {
            Debug.LogWarning("Objective not found: " + id);
            return;
        }

        if (target <= 0)
            return;

        Objective objective = objectives[id];

        objective.currentProgress = Mathf.Clamp(current, 0, target);
        objective.targetProgress = target;

        if (current >= target)
            objective.completed = true;

        UpdateObjectiveDisplay(objective);
    }

    public void CompleteObjective(string id)
    {
        if (!objectives.ContainsKey(id))
        {
            Debug.LogWarning("Objective not found: " + id);
            return;
        }

        Objective objective = objectives[id];

        objective.completed = true;
        objective.currentProgress = objective.targetProgress;

        UpdateObjectiveDisplay(objective);
    }

    private void UpdateObjectiveDisplay(Objective objective)
    {
        if (objective.rowUI == null)
            return;

        objective.rowUI.UpdateRow(
            objective.title,
            objective.description,
            objective.currentProgress,
            objective.targetProgress,
            objective.completed,
            checkEmpty,
            checkFinished
        );
    }
}
