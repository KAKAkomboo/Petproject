using UnityEngine;

public class HealthPickup : MonoBehaviour, IInteractable
{
    public string itemName = "Армійська аптечка";
    [TextArea(2, 4)] public string description = "Бинти, антисептик та стимулятор. Відновлює здоров'я при використанні в інвентарі.";
    public float healAmount = 40f;
    public Sprite icon;

    public string GetPrompt()
    {
        return itemName + " (+" + Mathf.RoundToInt(healAmount) + " HP)";
    }

    public void Interact()
    {
        if (WhiteStillGameData.Instance != null)
        {
            WhiteStillGameData.Instance.AddItem("medkit", itemName, description, icon, true, healAmount);
        }
        Destroy(gameObject);
    }
}
