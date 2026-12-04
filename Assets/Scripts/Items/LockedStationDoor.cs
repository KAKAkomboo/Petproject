using UnityEngine;

public class LockedStationDoor : MonoBehaviour, IInteractable
{
    public string requiredKeyId = "curator_hall_key";
    public string doorTitle = "Масивні двері головного залу";
    public Transform doorPivot;
    public Vector3 openRotationEuler = new Vector3(0f, 95f, 0f);
    public Collider blockingCollider;

    private bool isOpen = false;

    void Start()
    {
        if (doorPivot == null) doorPivot = transform;
        if (blockingCollider == null) blockingCollider = GetComponent<Collider>();
    }

    public string GetPrompt()
    {
        if (isOpen) return "Двері відчинено";
        if (WhiteStillGameData.Instance != null && WhiteStillGameData.Instance.HasItem(requiredKeyId))
            return "Відімкнути двері ключем диспетчера";
        return doorTitle + " (ЗАМКНЕНО — потрібен ключ)";
    }

    public void Interact()
    {
        if (isOpen) return;

        var db = WhiteStillGameData.Instance;
        if (db == null || !db.HasItem(requiredKeyId))
        {
            MonologueUI m = FindAnyObjectByType<MonologueUI>();
            if (m != null)
                m.Show("Замкнено зсередини на масивний замок. Через щілину чути голоси... Треба знайти ключ у бічних приміщеннях станції.");
            return;
        }

        db.ConsumeItemById(requiredKeyId);
        isOpen = true;

        if (doorPivot != null)
            doorPivot.localRotation = Quaternion.Euler(openRotationEuler);

        if (blockingCollider != null)
            blockingCollider.enabled = false;

        db.PlayRailwaySwitchSound();
        db.CompleteCurrentQuestAndSetNext(
            "q_final_confront",
            "ЗАЛ РЕТРАНСЛЯТОРА",
            "Двері відчинено. Поговори з Куратором і врятуй Ліру!"
        );

        MonologueUI monologue = FindAnyObjectByType<MonologueUI>();
        if (monologue != null)
            monologue.Show("Замок піддався. Ліра там, попереду!");
    }
}
