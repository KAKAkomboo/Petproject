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
        PlayerAmmo ammo = FindFirstObjectByType<PlayerAmmo>();
        if (ammo != null && ammo.AddAmmo(ammoAmount))
        {
            Destroy(gameObject);
        }
    }
}