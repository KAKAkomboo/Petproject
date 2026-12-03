using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class DialogueWindow : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public TMP_Text speakerText;
    public TMP_Text bodyText;
    public Image portraitImage;
    public Transform choicesContainer;
    public ChoiceButton choiceButtonPrefab;

    [Header("Налаштування")]
    public PlayerController player;
    public float charDelay = 0.03f;
    public int blipEveryNChars = 2;
    public KeyCode advanceKey = KeyCode.Space;

    [Header("Звук")]
    public AudioSource audioSource;
    public AudioClip blipClip;

    [Header("Події")]
    public UnityEvent onDialogueEnded;

    public bool IsOpen { get; private set; }

    private DialogueData current;
    private int lineIndex;
    private bool isTyping;
    private bool waitingForChoice;
    private string fullText;
    private Coroutine typingRoutine;

    void Start()
    {
        panel.SetActive(false);
    }

    public void StartDialogue(DialogueData data)
    {
        if (data == null || data.lines.Length == 0 || IsOpen)
        {
            return;
        }

        current = data;
        IsOpen = true;
        panel.SetActive(true);

        if (player != null)
        {
            player.SetInputEnabled(false);
        }

        ShowLine(0);
    }

    void Update()
    {
        if (!IsOpen || waitingForChoice)
        {
            return;
        }

        if (Input.GetKeyDown(advanceKey) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                FinishTyping();
            }
            else
            {
                ShowLine(lineIndex + 1);
            }
        }
    }

    void ShowLine(int index)
    {
        if (index < 0 || index >= current.lines.Length)
        {
            EndDialogue();
            return;
        }

        lineIndex = index;
        DialogueLine line = current.lines[index];

        speakerText.text = line.speakerName;
        portraitImage.sprite = line.portrait;
        portraitImage.enabled = (line.portrait != null);

        ClearChoices();
        fullText = line.text;

        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
        }
        typingRoutine = StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        isTyping = true;
        bodyText.text = "";

        for (int i = 0; i < fullText.Length; i++)
        {
            bodyText.text += fullText[i];

            if (i % blipEveryNChars == 0 && fullText[i] != ' ')
            {
                PlayBlip();
            }

            yield return new WaitForSecondsRealtime(charDelay);
        }

        FinishTyping();
    }

    void FinishTyping()
    {
        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
        }

        isTyping = false;
        bodyText.text = fullText;

        DialogueLine line = current.lines[lineIndex];
        if (line.choices != null && line.choices.Length > 0)
        {
            ShowChoices(line.choices);
        }
    }

    void ShowChoices(DialogueChoice[] choices)
    {
        waitingForChoice = true;

        for (int i = 0; i < choices.Length; i++)
        {
            ChoiceButton button = Instantiate(choiceButtonPrefab, choicesContainer);
            button.Setup(this, i, choices[i].text);
        }
    }

    public void OnChoiceSelected(int choiceIndex)
    {
        DialogueChoice choice = current.lines[lineIndex].choices[choiceIndex];
        waitingForChoice = false;
        ClearChoices();
        ShowLine(choice.nextLineIndex);
    }

    void ClearChoices()
    {
        for (int i = choicesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(choicesContainer.GetChild(i).gameObject);
        }
    }

    void EndDialogue()
    {
        IsOpen = false;
        waitingForChoice = false;
        panel.SetActive(false);

        if (player != null)
        {
            player.SetInputEnabled(true);
        }

        onDialogueEnded.Invoke();
    }

    void PlayBlip()
    {
        if (audioSource != null && blipClip != null)
        {
            audioSource.PlayOneShot(blipClip);
        }
    }
}