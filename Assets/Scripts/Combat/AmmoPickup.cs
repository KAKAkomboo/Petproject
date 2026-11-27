using UnityEngine;

public class AmmoPickup : MonoBehaviour, IInteractable
{
    public int ammoAmount = 2;
    public FlareGun gun;

    public string GetPrompt()
    {
        return "Підняти патрони (" + ammoAmount + ")";
    }

    public void Interact()
    {
        if (gun != null && gun.AddAmmo(ammoAmount))
        {
            Destroy(gameObject);
        }
    }
}