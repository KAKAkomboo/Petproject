using System.Collections;
using UnityEngine;

public class Station1_BridgeController : MonoBehaviour
{
    [Header("Зв'язок з поїздом")]
    public TrainTravelController travelLever;
    public int requiredCanisters = 2;

    [Header("Візуал розгалуження колії")]
    public Transform switchRailBlades;
    public Vector3 switchedBladeEuler = new Vector3(0f, 12f, 0f);

    [Header("Туман")]
    public Color fogColor = new Color(0.48f, 0.49f, 0.52f);
    public float fogDensity = 0.02f;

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
        yield return new WaitForSeconds(1.2f);

        MonologueUI m = FindAnyObjectByType<MonologueUI>();
        if (m != null)
        {
            m.Show("Ліра (по рації): Артуре, чуєш мене? Стрілка попереду заклинила і веде в обвал! Потрібно вручну перемкнути колію на іншу гілку й дозаправити тепловоз.", 6.5f);
        }

        UpdateCombinedQuest(false);

        yield return new WaitForSeconds(6.8f);

        if (m != null)
        {
            m.Show("Ліра (по рації): Будь обережний у цих коридорах... У тумані хтось ходить. Удачі, я чекаю біля пульта в кабіні.", 5.5f);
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

        UpdateCombinedQuest(true);
        CheckAllConditions();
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
            ? "Колію перемкнуто, бак повний! Повернися до поїзда і потягни важіль відправлення."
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
