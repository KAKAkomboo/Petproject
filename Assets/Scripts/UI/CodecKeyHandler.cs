using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CodecKeyHandler : MonoBehaviour
{
    [Header("Панелі та HUD")]
    public GameObject codecPanel;
    public GameObject menuPanel;
    public List<GameObject> hudElements = new List<GameObject>();

    [Header("UI Елементи Кодека")]
    public TMP_Text frequencyText;
    public TMP_Text speakerText;
    public TMP_Text bodyText;

    [Header("Імпортовані DialogueData асети")]
    public List<DialogueData> act1Calls = new List<DialogueData>();
    public List<DialogueData> act2Calls = new List<DialogueData>();
    public List<DialogueData> act3Calls = new List<DialogueData>();
    public DialogueData secret14048;

    private DialogueData activeDialogue;
    private int currentLineIndex = 0;

    private int act1Index = 0;
    private int act2Index = 0;
    private int act3Index = 0;
    private bool isSecretFreq = false;
    private bool lastOverlayState = false;

    void Update()
    {
        bool menuOpen = menuPanel != null && menuPanel.activeSelf;
        bool codecOpen = codecPanel != null && codecPanel.activeSelf;

        // Відкриття / закриття Кодека на C (якщо не відкрите Меню)
        if (Input.GetKeyDown(KeyCode.C) && codecPanel != null && !menuOpen)
        {
            if (!codecOpen) OpenCodec();
            else CloseCodec();
            codecOpen = codecPanel.activeSelf;
        }

        // Якщо відкрите Меню АБО Кодек — ставимо гру на повну паузу і ховаємо ігровий HUD!
        bool anyOverlayOpen = menuOpen || codecOpen;
        if (anyOverlayOpen != lastOverlayState)
        {
            lastOverlayState = anyOverlayOpen;
            Time.timeScale = anyOverlayOpen ? 0f : 1f;

            for (int i = 0; i < hudElements.Count; i++)
            {
                if (hudElements[i] != null)
                    hudElements[i].SetActive(!anyOverlayOpen);
            }

            Cursor.lockState = anyOverlayOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = anyOverlayOpen;
        }

        if (!codecOpen) return;

        // Перемикання частоти 140.85 <-> 140.48 стрілками вліво/вправо
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            isSecretFreq = !isSecretFreq;
            if (frequencyText != null)
                frequencyText.text = isSecretFreq ? "140.48" : "140.85";

            if (isSecretFreq && secret14048 != null)
                StartDialogueAsset(secret14048);
            else
                LoadNextCallForCurrentScene();
        }

        // Гортання реплік на Space, Enter або ЛКМ
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            NextLine();
        }
    }

    public void OpenCodec()
    {
        codecPanel.SetActive(true);
        isSecretFreq = false;
        if (frequencyText != null) frequencyText.text = "140.85";
        LoadNextCallForCurrentScene();
    }

    public void CloseCodec()
    {
        codecPanel.SetActive(false);
        activeDialogue = null;
    }

    public void TriggerIncomingCall(DialogueData incoming)
    {
        if (incoming == null || codecPanel == null) return;
        codecPanel.SetActive(true);
        isSecretFreq = false;
        if (frequencyText != null) frequencyText.text = "140.85";
        StartDialogueAsset(incoming);
    }

    void LoadNextCallForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name.ToLower();

        if (sceneName.Contains("station2"))
        {
            if (act2Calls.Count > 0)
            {
                StartDialogueAsset(act2Calls[act2Index % act2Calls.Count]);
                act2Index++;
            }
        }
        else if (sceneName.Contains("station3"))
        {
            if (act3Calls.Count > 0)
            {
                StartDialogueAsset(act3Calls[act3Index % act3Calls.Count]);
                act3Index++;
            }
        }
        else
        {
            if (act1Calls.Count > 0)
            {
                StartDialogueAsset(act1Calls[act1Index % act1Calls.Count]);
                act1Index++;
            }
        }
    }

    void StartDialogueAsset(DialogueData data)
    {
        if (data == null || data.lines == null || data.lines.Length == 0) return;
        activeDialogue = data;
        currentLineIndex = 0;
        ShowCurrentLine();
    }

    void NextLine()
    {
        if (activeDialogue == null || activeDialogue.lines == null) return;
        currentLineIndex++;
        if (currentLineIndex >= activeDialogue.lines.Length)
        {
            CloseCodec();
            return;
        }
        ShowCurrentLine();
    }

    void ShowCurrentLine()
    {
        DialogueLine line = activeDialogue.lines[currentLineIndex];
        if (speakerText != null)
        {
            string freq = isSecretFreq ? "140.48" : "140.85";
            speakerText.text = line.speakerName + " [" + freq + "]";
        }
        if (bodyText != null)
        {
            bodyText.text = line.text + "\n\n<size=15><color=#5EE087>[Space / ЛКМ — далі | ← → змінити частоту | C — закрити]</color></size>";
        }
    }
}