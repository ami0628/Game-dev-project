using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class GameObjective
{
    public string id;
    public string title;
    [TextArea(2, 3)] public string description;
    public int currentProgress;
    public int targetProgress = 1;
    public bool isCompleted;
}

public class ObjectiveChecklistUI : MonoBehaviour
{
    public static ObjectiveChecklistUI Instance;

    [Header("UI References")]
    public Transform checklistParent;
    public GameObject objectiveRowPrefab;

    [Header("Sprite Checkmarks")]
    public Sprite checkEmpty;
    public Sprite checkFinished;

    [Header("Default Mission Objectives")]
    public List<GameObjective> objectives = new List<GameObjective>();

    void Awake()
    {
        Instance = this;
        InitializeDefaultObjectives();
    }

    void Start()
    {
        RefreshUI();
    }

    void OnEnable()
    {
        RefreshUI();
    }

    void InitializeDefaultObjectives()
    {
        if (objectives.Count == 0)
        {
            objectives.Add(new GameObjective
            {
                id = "o2",
                title = "EQUIP LIFE SUPPORT",
                description = "Locate and equip an Oxygen Tank before venturing outside the vessel.",
                currentProgress = 0,
                targetProgress = 1,
                isCompleted = false
            });

            objectives.Add(new GameObjective
            {
                id = "scrap",
                title = "SALVAGE TITANIUM SCRAP",
                description = "Gather 3 repair resources scattered across the foreign surface.",
                currentProgress = 0,
                targetProgress = 3,
                isCompleted = false
            });

            objectives.Add(new GameObjective
            {
                id = "repair",
                title = "RESTORE SHIP SYSTEMS",
                description = "Interact with the main Repair Panel [E] using collected resources to enable engine restart.",
                currentProgress = 0,
                targetProgress = 1,
                isCompleted = false
            });

            objectives.Add(new GameObjective
            {
                id = "photo",
                title = "BIO-SURVEY RESEARCH",
                description = "Observe and photograph the indigenous creature species in the outside world.",
                currentProgress = 0,
                targetProgress = 1,
                isCompleted = false
            });
        }
    }

    public void SetProgress(string id, int current, int target)
    {
        var obj = objectives.Find(x => x.id == id);
        if (obj != null)
        {
            obj.currentProgress = current;
            obj.targetProgress = target;
            if (obj.currentProgress >= obj.targetProgress)
            {
                obj.isCompleted = true;
            }
            RefreshUI();
        }
    }

    public void CompleteObjective(string id)
    {
        var obj = objectives.Find(x => x.id == id);
        if (obj != null)
        {
            obj.currentProgress = obj.targetProgress;
            obj.isCompleted = true;
            RefreshUI();
        }
    }

    public void RefreshUI()
    {
        if (checklistParent == null) return;

        // Clear previous rows
        foreach (Transform child in checklistParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var obj in objectives)
        {
            GameObject row = null;
            if (objectiveRowPrefab != null)
            {
                row = Instantiate(objectiveRowPrefab, checklistParent);
            }
            else
            {
                // Fallback procedural row if prefab not yet assigned
                row = CreateDefaultRow(obj);
                row.transform.SetParent(checklistParent, false);
                continue;
            }

            var texts = row.GetComponentsInChildren<TextMeshProUGUI>();
            var images = row.GetComponentsInChildren<Image>();

            // Setup checkmark image
            if (images.Length > 1 && checkFinished != null && checkEmpty != null)
            {
                // images[0] is often row background, images[1] check icon
                images[1].sprite = obj.isCompleted ? checkFinished : checkEmpty;
                images[1].color = obj.isCompleted ? new Color32(0, 245, 212, 255) : new Color32(157, 78, 221, 200);
            }

            // Setup title & progress
            if (texts.Length > 0)
            {
                string progressStr = obj.targetProgress > 1 ? $" ({obj.currentProgress}/{obj.targetProgress})" : "";
                if (obj.isCompleted)
                {
                    texts[0].text = $"<s><color=#00F5D4>{obj.title}{progressStr}</color></s>";
                }
                else
                {
                    texts[0].text = $"<color=#F8F9FA>{obj.title}{progressStr}</color>";
                }
            }

            // Setup description
            if (texts.Length > 1)
            {
                texts[1].text = obj.description;
                texts[1].color = obj.isCompleted ? new Color32(100, 180, 160, 200) : new Color32(199, 185, 230, 255);
            }
        }
    }

    GameObject CreateDefaultRow(GameObjective obj)
    {
        GameObject row = new GameObject("ObjectiveRow", typeof(RectTransform), typeof(Image));
        row.GetComponent<Image>().color = new Color32(20, 14, 42, 230);
        
        var layout = row.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(16, 16, 12, 12);
        layout.spacing = 6;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        GameObject titleGO = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
        titleGO.transform.SetParent(row.transform, false);
        var titleTMP = titleGO.GetComponent<TextMeshProUGUI>();
        titleTMP.fontSize = 18;
        titleTMP.fontStyle = FontStyles.Bold;

        string checkMark = obj.isCompleted ? "<color=#00F5D4>[✓]</color> " : "<color=#9D4EDD>[ ]</color> ";
        string progressStr = obj.targetProgress > 1 ? $" ({obj.currentProgress}/{obj.targetProgress})" : "";

        if (obj.isCompleted)
            titleTMP.text = $"{checkMark}<s><color=#00F5D4>{obj.title}{progressStr}</color></s>";
        else
            titleTMP.text = $"{checkMark}<color=#F8F9FA>{obj.title}{progressStr}</color>";

        GameObject descGO = new GameObject("Desc", typeof(RectTransform), typeof(TextMeshProUGUI));
        descGO.transform.SetParent(row.transform, false);
        var descTMP = descGO.GetComponent<TextMeshProUGUI>();
        descTMP.fontSize = 14;
        descTMP.text = obj.description;
        descTMP.color = new Color32(199, 185, 230, 255);

        return row;
    }
}
