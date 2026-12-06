using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "SpaceGame/Quest")]
public class QuestData : ScriptableObject
{
    public string questId;
    public string questTitle;
    [TextArea(3, 5)] public string summary;
    public string objectiveDescription;
    public bool isCompleted;
}