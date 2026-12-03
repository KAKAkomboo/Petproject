using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();

    public bool notebookUnlocked = false;

    public void UnlockNotebook()
    {
        notebookUnlocked = true;
    }

    public void AddItem(ItemData item)
    {
        if (item != null)
        {
            items.Add(item);
        }
    }

    public bool HasItem(ItemData item)
    {
        return items.Contains(item);
    }

    public bool RemoveItem(ItemData item)
    {
        return items.Remove(item);
    }

    public List<ItemData> GetItemsOfType(ItemType type)
    {
        List<ItemData> result = new List<ItemData>();
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].type == type)
            {
                result.Add(items[i]);
            }
        }
        return result;
    }
}