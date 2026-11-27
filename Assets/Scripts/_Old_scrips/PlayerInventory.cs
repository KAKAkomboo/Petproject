// using System.Collections.Generic;
// using UnityEngine;

// public class PlayerInventory : MonoBehaviour
// {
//     public PlayerController player;
//     public float pickupRange = 2.5f;
//     public KeyCode pickupKey = KeyCode.E;
//     public KeyCode dropKey = KeyCode.G;
//     public KeyCode inventoryKey = KeyCode.Tab;

//     public float uiScale = 1.5f;

//     private readonly List<PickupItem> items = new List<PickupItem>();
//     private bool showInventory;
//     private PickupItem nearestItem;

//     void Reset()
//     {
//         player = GetComponent<PlayerController>();
//     }

//     void Start()
//     {
//         if (player == null) player = GetComponent<PlayerController>();
//     }

//     void Update()
//     {
//         nearestItem = FindNearestItem();

//         if (Input.GetKeyDown(pickupKey)) TryPickup();
//         if (Input.GetKeyDown(dropKey)) DropLast();
//         if (Input.GetKeyDown(inventoryKey)) showInventory = !showInventory;
//     }

//     PickupItem FindNearestItem()
//     {
//         Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange, ~0, QueryTriggerInteraction.Collide);
//         PickupItem best = null;
//         float bestDist = float.MaxValue;

//         foreach (Collider c in hits)
//         {
//             PickupItem item = c.GetComponentInParent<PickupItem>();
//             if (item == null) continue;

//             float d = Vector3.Distance(transform.position, item.transform.position);
//             if (d < bestDist)
//             {
//                 bestDist = d;
//                 best = item;
//             }
//         }
//         return best;
//     }

//     void TryPickup()
//     {
//         if (nearestItem == null) return;

//         if (!player.CanCarry(nearestItem.weight))
//         {
//             Debug.Log("Занадто важко: " + nearestItem.itemName);
//             return;
//         }

//         player.AddWeight(nearestItem.weight);
//         items.Add(nearestItem);
//         nearestItem.gameObject.SetActive(false);
//         nearestItem = null;
//     }

//     void DropLast()
//     {
//         if (items.Count == 0) return;

//         PickupItem item = items[items.Count - 1];
//         items.RemoveAt(items.Count - 1);

//         item.transform.position = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;
//         item.gameObject.SetActive(true);
//         player.RemoveWeight(item.weight);
//     }

//     void OnGUI()
//     {
//         // Масштаб відносно екрана: на 1080p = 1, на QHD трохи більше
//         float s = (Screen.height / 1080f) * uiScale;
//         GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));

//         float screenW = Screen.width / s;
//         float screenH = Screen.height / s;

//         GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = 22 };
//         label.normal.textColor = Color.white;

//         GUIStyle title = new GUIStyle(GUI.skin.box)
//         {
//             fontSize = 26,
//             fontStyle = FontStyle.Bold,
//             alignment = TextAnchor.UpperCenter
//         };

//         if (nearestItem != null)
//         {
//             GUIStyle hint = new GUIStyle(GUI.skin.box)
//             {
//                 fontSize = 26,
//                 fontStyle = FontStyle.Bold,
//                 alignment = TextAnchor.MiddleCenter
//             };
//             hint.normal.textColor = Color.yellow;

//             float w = 520, h = 50;
//             GUI.Box(new Rect(screenW / 2f - w / 2f, screenH * 0.65f, w, h),
//                 $"[{pickupKey}] Підняти", hint);
//         }

//         label.fontSize = 24;
//         label.normal.textColor = player.IsOverweight ? Color.red : Color.white;
//         GUI.Label(new Rect(20, 70, 400, 34),
//             $"Вага: {player.currentWeight:0} / {player.maxWeight:0}", label);

//         if (!showInventory) return;

//         label.fontSize = 22;
//         label.normal.textColor = Color.white;

//         float rowH = 32;
//         float boxW = 420;
//         float boxH = 70 + Mathf.Max(items.Count, 1) * rowH;

//         GUI.Box(new Rect(20, 120, boxW, boxH), "Інвентар", title);

//         if (items.Count == 0)
//         {
//             GUI.Label(new Rect(35, 170, boxW - 30, rowH), "Порожньо", label);
//             return;
//         }

//         for (int i = 0; i < items.Count; i++)
//         {
//             GUI.Label(new Rect(35, 170 + i * rowH, boxW - 30, rowH),
//                 $"{i + 1}. {items[i].itemName} - {items[i].weight}", label);
//         }
//     }
// }