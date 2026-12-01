using UnityEngine;

public class FuelCanister : MonoBehaviour, IInteractable
{
    public PlayerCarry carry;

    public string GetPrompt()
    {
        return "Взяти каністру з паливом";
    }

    public void Interact()
    {
        if (carry == null)
        {
            carry = FindFirstObjectByType<PlayerCarry>();
        }

        if (carry == null)
        {
            return;
        }

        carry.fuelCanisters++;
        Destroy(gameObject);
    }
}