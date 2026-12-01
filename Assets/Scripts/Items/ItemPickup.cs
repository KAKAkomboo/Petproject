using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    public ItemData item;
    public string customThought;

    public string GetPrompt()
    {
        return "Підняти: " + item.itemName;
    }

    public void Interact()
    {
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        if (inventory == null)
        {
            Debug.LogWarning("InventoryManager не знайдено");
            return;
        }

        inventory.AddItem(item);

        MonologueUI monologue = FindFirstObjectByType<MonologueUI>();
        if (monologue != null)
        {
            string thought = string.IsNullOrEmpty(customThought) ? item.pickupThought : customThought;
            monologue.Show(thought);
        }

        Destroy(gameObject);
    }
}