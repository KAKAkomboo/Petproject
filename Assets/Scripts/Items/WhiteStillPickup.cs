using UnityEngine;

// Універсальний компонент для підбирання предметів на сцені (натисканням E або кліком).
// Повісь на 3D-модель аптечки, касети, каністри чи записки.
public class WhiteStillPickup : MonoBehaviour
{
    public enum PickupKind
    {
        Medkit,         // Аптечка (додається в інвентар і лікує)
        FuelCanister,   // Каністра палива (оновлює завдання Станції 1)
        Cassette,       // Аудіокасета (додається у вкладку КАСЕТИ)
        NotebookNote,   // Запис у щоденник Ліри
        GenericItem     // Будь-який інший предмет у інвентар
    }

    [Header("Тип та параметри предмета")]
    public PickupKind kind = PickupKind.Medkit;
    public string itemId = "medkit_01";
    public string title = "Армійська аптечка";
    [TextArea(2, 5)] public string descriptionOrText = "Бинти, антисептик та стимулятор. Відновлює +40 HP.";
    public Sprite icon;
    public float healValue = 40f;
    public AudioClip voiceAudio;

    [Header("Взаємодія")]
    public float interactDistance = 3.0f;
    public KeyCode interactKey = KeyCode.E;

    private Transform playerCam;

    void Start()
    {
        if (Camera.main != null) playerCam = Camera.main.transform;
    }

    void Update()
    {
        if (playerCam == null || WhiteStillGameData.Instance == null) return;
        if (Time.timeScale == 0f) return;

        float dist = Vector3.Distance(playerCam.position, transform.position);
        if (dist <= interactDistance && Input.GetKeyDown(interactKey))
        {
            Collect();
        }
    }

    public void Collect()
    {
        var db = WhiteStillGameData.Instance;
        if (db == null) return;

        switch (kind)
        {
            case PickupKind.Medkit:
                db.AddItem("medkit", title, descriptionOrText, icon, true, healValue);
                break;

            case PickupKind.FuelCanister:
                db.AddItem("fuel_canister", "Каністра дизеля", "Повна металева каністра солярки для маневрового тепловоза.", icon, false, 0f);
                db.RegisterFuelCanisterPickedUp();
                break;

            case PickupKind.Cassette:
                db.AddCassette(itemId, title, descriptionOrText, voiceAudio);
                break;

            case PickupKind.NotebookNote:
                db.UnlockNotebookPage(itemId, "ЗНАЙДЕНИЙ ДОКУМЕНТ", title, descriptionOrText);
                break;

            case PickupKind.GenericItem:
                db.AddItem(itemId, title, descriptionOrText, icon, false, 0f);
                break;
        }

        Destroy(gameObject);
    }
}
