using UnityEngine;
using TMPro;

public class QuestTrackerUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text descText;

    void Start()
    {
        if (panel != null && string.IsNullOrEmpty(titleText.text))
        {
            panel.SetActive(false);
        }
    }

    public void SetQuest(string title, string desc)
    {
        panel.SetActive(true);
        titleText.text = title;
        descText.text = desc;
    }


    public void SetProgress(string title, string desc, int current, int total)
    {
        SetQuest(title, desc + " (" + current + "/" + total + ")");
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}