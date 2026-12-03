using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour, IInteractable
{
    public DialogueWindow window;
    public DialogueData dialogue;
    public string prompt = "Поговорити";
    public bool onlyOnce = false;

    [Header("Після розмови")]
    public UnityEvent onFinished;

    private bool used;
    private bool waiting;

    public string GetPrompt()
    {
        return prompt;
    }

    public void Interact()
    {
        if (window.IsOpen || (onlyOnce && used))
        {
            return;
        }

        used = true;
        waiting = true;
        window.StartDialogue(dialogue);
    }

    void Update()
    {
        if (waiting && !window.IsOpen)
        {
            waiting = false;
            onFinished.Invoke();
        }
    }
}