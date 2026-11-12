using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public PlayerController player;
    public Camera cam;
    public float pickupRange = 3f;
    public KeyCode pickupKey = KeyCode.E;
    public KeyCode dropKey = KeyCode.G;

    private readonly List<PickupItem> items = new List<PickupItem>();

    void Reset()
    {
        player = GetComponent<PlayerController>();
    }

    void Start()
    {
        if (player == null) player = GetComponent<PlayerController>();
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(pickupKey)) TryPickup();
        if (Input.GetKeyDown(dropKey)) DropLast();
    }

    void TryPickup()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange)) return;

        PickupItem item = hit.collider.GetComponentInParent<PickupItem>();
        if (item == null) return;

        if (!player.CanCarry(item.weight))
        {
            Debug.Log("Занадто важко, не підняти: " + item.itemName);
            return;
        }

        player.AddWeight(item.weight);
        items.Add(item);
        item.gameObject.SetActive(false);
        Debug.Log($"Підняв {item.itemName} (+{item.weight}). Вага: {player.currentWeight}");
    }

    void DropLast()
    {
        if (items.Count == 0) return;

        PickupItem item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);

        item.transform.position = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;
        item.gameObject.SetActive(true);
        player.RemoveWeight(item.weight);
        Debug.Log($"Викинув {item.itemName} (-{item.weight}). Вага: {player.currentWeight}");
    }
}