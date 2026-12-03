using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public DialogueLine[] lines;
}

[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    public Sprite portrait;
    [TextArea(2, 5)] public string text;
    public DialogueChoice[] choices;
}

[System.Serializable]
public class DialogueChoice
{
    public string text;
    public int nextLineIndex;
}