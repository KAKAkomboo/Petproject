using System.Collections;
using UnityEngine;
using TMPro;

public class MonologueUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text thoughtText;
    public float defaultDuration = 4f;

    private Coroutine routine;

    void Start()
    {
        panel.SetActive(false);
    }

    public void Show(string text)
    {
        Show(text, defaultDuration);
    }

    public void Show(string text, float duration)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        if (routine != null)
        {
            StopCoroutine(routine);
        }
        routine = StartCoroutine(ShowRoutine(text, duration));
    }

    IEnumerator ShowRoutine(string text, float duration)
    {
        thoughtText.text = text;
        panel.SetActive(true);
        yield return new WaitForSecondsRealtime(duration);
        panel.SetActive(false);
        routine = null;
    }
}