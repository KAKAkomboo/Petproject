using UnityEngine;

public class AmmoPickup : MonoBehaviour, IInteractable
{
    public int ammoAmount = 6;

    public string GetPrompt()
    {
        return "Підняти патрони (" + ammoAmount + ")";
    }

    public void Interact()
    {
        Debug.Log("Патрони підібрані: " + ammoAmount);
        Destroy(gameObject);
    }
}