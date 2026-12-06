using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestLogUI : MonoBehaviour
{
    public List<QuestData> activeQuests = new List<QuestData>();
    public Transform questListParent;
    public GameObject questEntryButtonPrefab;

    [Header("Details View")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI summaryText;
    public TextMeshProUGUI objectiveText;

    void OnEnable()
    {
        RefreshQuestList();
    }

    public void RefreshQuestList()
    {
        foreach (Transform child in questListParent)
            Destroy(child.gameObject);

        foreach (var quest in activeQuests)
        {
            GameObject btn = Instantiate(questEntryButtonPrefab, questListParent);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = quest.questTitle;
            btn.GetComponent<Button>().onClick.AddListener(() => DisplayQuestDetails(quest));
        }

        if (activeQuests.Count > 0) DisplayQuestDetails(activeQuests[0]);
    }

    void DisplayQuestDetails(QuestData quest)
    {
        titleText.text = quest.questTitle;
        summaryText.text = quest.summary;
        objectiveText.text = quest.isCompleted ? "<color=#00F5D4>[COMPLETED]</color> " + quest.objectiveDescription
                                               : "<color=#FFAA00>[ACTIVE]</color> " + quest.objectiveDescription;
    }
}