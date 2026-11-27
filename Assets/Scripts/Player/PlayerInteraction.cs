using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public PlayerController player;
    public Camera playerCamera;
    public float interactDistance = 2.5f;
    public LayerMask interactMask = ~0;
    public KeyCode interactKey = KeyCode.E;
    public TMP_Text promptText;

    private IInteractable current;

    void Update()
    {
        if (!player.inputEnabled)
        {
            SetPrompt("");
            return;
        }

        current = FindInteractable();

        if (current == null)
        {
            SetPrompt("");
            return;
        }

        SetPrompt("[" + interactKey + "] " + current.GetPrompt());

        if (Input.GetKeyDown(interactKey))
        {
            current.Interact();
        }
    }

    IInteractable FindInteractable()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactMask, QueryTriggerInteraction.Collide))
        {
            return hit.collider.GetComponentInParent<IInteractable>();
        }
        return null;
    }

    void SetPrompt(string text)
    {
        if (promptText != null && promptText.text != text)
        {
            promptText.text = text;
        }
    }
}