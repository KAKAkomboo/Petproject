using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChoiceButton : MonoBehaviour
{
    public Button button;
    public TMP_Text label;

    private DialogueWindow window;
    private int index;

    public void Setup(DialogueWindow owner, int choiceIndex, string text)
    {
        window = owner;
        index = choiceIndex;
        label.text = text;
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        window.OnChoiceSelected(index);
    }
}