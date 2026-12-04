using UnityEngine;

public class StationController : MonoBehaviour
{
    [Header("Завдання на старті")]
    public string questTitle;
    [TextArea] public string questDesc;

    [Header("Завдання після розмови з NPC")]
    public string afterTalkTitle;
    [TextArea] public string afterTalkDesc;

    [Header("Монолог на старті")]
    [TextArea] public string startThought;
    public float thoughtDuration = 6f;

    [Header("Туман")]
    public bool applyFog = true;
    public Color fogColor = new Color(0.45f, 0.47f, 0.5f);
    public float fogDensity = 0.02f;

    private QuestTrackerUI quest;

    void Start()
    {
        ScreenFader fader = FindFirstObjectByType<ScreenFader>();
        PlayerController player = FindFirstObjectByType<PlayerController>();
        PlayerCarry carry = FindFirstObjectByType<PlayerCarry>();
        DialogueWindow window = FindFirstObjectByType<DialogueWindow>();
        MonologueUI monologue = FindFirstObjectByType<MonologueUI>();
        quest = FindFirstObjectByType<QuestTrackerUI>();

        TrainTravelController[] travels = FindObjectsByType<TrainTravelController>(FindObjectsSortMode.None);
        for (int i = 0; i < travels.Length; i++)
        {
            if (travels[i].fader == null) travels[i].fader = fader;
            if (travels[i].player == null) travels[i].player = player;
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

        if (applyFog)
        {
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

        if (!string.IsNullOrEmpty(questTitle))
        {
            if (quest != null) quest.SetQuest(questTitle, questDesc);
            if (WhiteStillGameData.Instance != null)
            {
                WhiteStillGameData.Instance.currentQuestTitle = questTitle.ToUpper();
                WhiteStillGameData.Instance.SetQuest("station_start", questDesc);
            }
        }

        if (monologue != null && !string.IsNullOrEmpty(startThought))
        {
            monologue.Show(startThought, thoughtDuration);
        }
    }

    public void OnNpcTalked()
    {
        if (!string.IsNullOrEmpty(afterTalkTitle))
        {
            if (quest != null) quest.SetQuest(afterTalkTitle, afterTalkDesc);
            if (WhiteStillGameData.Instance != null)
            {
                WhiteStillGameData.Instance.currentQuestTitle = afterTalkTitle.ToUpper();
                WhiteStillGameData.Instance.CompleteCurrentQuestAndSetNext("npc_talked", afterTalkDesc);
            }
        }
    }
}
