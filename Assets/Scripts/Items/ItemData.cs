using UnityEngine;

public enum ItemType { Gift, Cassette, Photo, Note, Key }

[CreateAssetMenu(menuName = "Items/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName = "Предмет";
    public ItemType type = ItemType.Gift;
    public Sprite icon;
    [TextArea(2, 4)] public string description;

    [Header("Монолог при підборі")]
    [TextArea(1, 3)] public string pickupThought = "Це б їй сподобалося...";

    [Header("Касета / спогад")]
    public AudioClip cassetteAudio;
    [TextArea(3, 8)] public string memoryText;
}