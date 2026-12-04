using System.Collections;
using UnityEngine;

public class Station1_BridgeController : MonoBehaviour
{
    [Header("Зв'язок з поїздом")]
    public TrainTravelController travelLever;
    public int requiredCanisters = 2;

    [Header("Візуал розгалуження колії")]
    public Transform switchRailBlades;
    public Vector3 switchedBladeEuler = new Vector3(0f, 14f, 0f);

    [Header("Туман")]
    public Color fogColor = new Color(0.48f, 0.49f, 0.52f);
    public float fogDensity = 0.016f;

    private int filledCanisters = 0;
    private bool switchDone = false;

    void Start()
    {
        SetupSceneReferences();
        StartCoroutine(IntroRadioSequence());
    }

    void SetupSceneReferences()
    {
        ScreenFader fader = FindAnyObjectByType<ScreenFader>();
        PlayerController player = FindAnyObjectByType<PlayerController>();
        PlayerCarry carry = FindAnyObjectByType<PlayerCarry>();
        DialogueWindow window = FindAnyObjectByType<DialogueWindow>();

        TrainTravelController[] travels = FindObjectsByType<TrainTravelController>(FindObjectsSortMode.None);
        for (int i = 0; i < travels.Length; i++)
        {
            if (travels[i].fader == null) travels[i].fader = fader;
            if (travels[i].player == null) travels[i].player = player;
            if (travelLever == null) travelLever = travels[i];
        }

        FuelPort[] ports = FindObjectsByType<FuelPort>(FindObjectsSortMode.None);
        for (int i = 0; i < ports.Length; i++)
        {
            if (ports[i].carry == null) ports[i].carry = carry;
        }

        DialogueTrigger[] triggers = FindObjectsByType<DialogueTrigger>(FindObjectsSortMode.None);
        for (int i = 0; i < triggers.Length; i++)
        {
            if (triggers[i].window == null) triggers[i].window = window;
        }

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        if (player != null)
        {
            Camera cam = player.GetComponentInChildren<Camera>();
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = fogColor;
            }
        }
    }

    IEnumerator IntroRadioSequence()
    {
        yield return new WaitForSeconds(1.1f);

        MonologueUI m = FindAnyObjectByType<MonologueUI>();
        if (m != null)
        {
            m.Show("Ліра (по рації): Артуре, чуєш мене? Ми зупинилися перед Мостом над Морем Попелу. Стрілка попереду заклинила і веде прямо в обвал!", 6.2f);
        }

        UpdateCombinedQuest(false);

        yield return new WaitForSeconds(6.5f);

        if (m != null)
        {
            m.Show("Ліра (по рації): Потрібно перемкнути колію на північну гілку й дозаправити тепловоз. Я чекаю тебе всередині вагона — двері відчинені, заходь, якщо знадобиться перепочити.", 6.5f);
        }

        yield return new WaitForSeconds(6.8f);

        if (m != null)
        {
            m.Show("Ліра (по рації): Будь дуже обережний у цих коридорах... У тумані блукають тіні. Удачі, Артуре.", 5.2f);
        }
    }

    public void OnSwitchActivated()
    {
        if (switchDone) return;
        switchDone = true;

        if (switchRailBlades != null)
            switchRailBlades.localRotation = Quaternion.Euler(switchedBladeEuler);

        if (WhiteStillGameData.Instance != null)
        {
            WhiteStillGameData.Instance.station1SwitchActivated = true;
            WhiteStillGameData.Instance.PlayRailwaySwitchSound();
            WhiteStillGameData.Instance.UnlockNotebookPage(
                "note_station1_bridge",
                "ЗАПИС #03 // МІСТ НАД МОРЕМ ПОПЕЛУ",
                "Стрілку переведено",
                "Механізм заскреготів, але старі рейки піддалися — шлях на північний перевал вільний. Залишилося переконатися, що в баку вистачить дизеля до «Нульового Меридіана»."
            );
        }

        StartCoroutine(SwitchSuccessRadio());
        UpdateCombinedQuest(true);
        CheckAllConditions();
    }

    IEnumerator SwitchSuccessRadio()
    {
        yield return new WaitForSeconds(1.4f);
        MonologueUI m = FindAnyObjectByType<MonologueUI>();
        if (m != null)
        {
            if (filledCanisters < requiredCanisters)
                m.Show("Ліра (по рації): Я чула цей гуркіт! Семафор засвітився зеленим, колію перемкнуто! Тепер залишилося знайти паливо для поїзда.", 5.8f);
            else
                m.Show("Ліра (по рації): Колію перемкнуто і бак повний! Повертайся до мене у вагон, вирушаємо на вершину!", 5.5f);
        }
    }

    public void RegisterCanisterDelivered()
    {
        filledCanisters++;
        if (WhiteStillGameData.Instance != null && filledCanisters >= requiredCanisters)
        {
            WhiteStillGameData.Instance.station1FuelFilled = true;
        }
        UpdateCombinedQuest(true);
        CheckAllConditions();
    }

    void UpdateCombinedQuest(bool playSound)
    {
        string switchLine = switchDone ? "[✓] Перемкнути колію на іншу гілку" : "[ ] Знайти важіль і перемкнути колію на 2-му поверсі";
        string fuelLine = (filledCanisters >= requiredCanisters)
            ? "[✓] Заправити тепловоз (" + filledCanisters + "/" + requiredCanisters + ")"
            : "[ ] Знайти та залити паливо (" + filledCanisters + "/" + requiredCanisters + ")";

        string title = (switchDone && filledCanisters >= requiredCanisters)
            ? "КОЛІЯ ВІЛЬНА — ДО ПОЇЗДА"
            : "МІСТ НАД МОРЕМ ПОПЕЛУ";

        string desc = (switchDone && filledCanisters >= requiredCanisters)
            ? "Колію перемкнуто, бак повний! Зайди у вагон до Ліри і потягни важіль відправлення."
            : switchLine + "\n" + fuelLine;

        if (WhiteStillGameData.Instance != null)
        {
            if (playSound)
                WhiteStillGameData.Instance.CompleteCurrentQuestAndSetNext("q_station1_tasks", title, desc);
            else
                WhiteStillGameData.Instance.SetQuest("q_station1_tasks", title, desc);
        }
        else
        {
            QuestTrackerUI q = FindAnyObjectByType<QuestTrackerUI>();
            if (q != null) q.SetQuest(title, desc);
        }
    }

    void CheckAllConditions()
    {
        if (switchDone && filledCanisters >= requiredCanisters && travelLever != null)
        {
            travelLever.SetConditionMet();
        }
    }
}
