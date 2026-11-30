using UnityEngine;

public class FuelPort : MonoBehaviour, IInteractable
{
    public PlayerCarry carry;
    public TrainTravelController travel;
    public int requiredCanisters = 2;

    private int filled;

    public string GetPrompt()
    {
        if (carry == null)
        {
            return "Бак (не заповнено поле Carry)";
        }
        if (filled >= requiredCanisters)
        {
            return "Бак повний";
        }
        if (carry.fuelCanisters <= 0)
        {
            return "Бак (потрібні каністри " + filled + "/" + requiredCanisters + ")";
        }
        return "Залити паливо (" + filled + "/" + requiredCanisters + ")";
    }

    public void Interact()
    {
        if (carry.fuelCanisters <= 0 || filled >= requiredCanisters)
        {
            return;
        }

        carry.fuelCanisters--;
        filled++;

        if (filled >= requiredCanisters && travel != null)
        {
            travel.SetConditionMet();
        }
    }
}