using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventoryEntry
{
    public string id;
    public string itemName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;
    public int count = 1;
    public bool isConsumable;
    public float healAmount = 40f;
}

[Serializable]
public class CassetteEntry
{
    public string id;
    public string title;
    [TextArea(3, 8)] public string transcript;
    public AudioClip voiceClip;
}

[Serializable]
public class NotebookPage
{
    public string id;
    public string dateAndStation;
    public string title;
    [TextArea(4, 10)] public string content;
}

public class WhiteStillGameData : MonoBehaviour
{
    public static WhiteStillGameData Instance { get; private set; }

    [Header("Здоров'я гравця")]
    public float maxHP = 100f;
    public float currentHP = 100f;

    [Header("Поточне завдання та прогрес")]
    public string currentQuestId = "q_act1_fuel";
    public string currentQuestTitle = "ПОТОЧНЕ ЗАВДАННЯ";
    public string currentQuestDesc = "Знайти 2 каністри дизельного палива (0/2).";
    public int fuelCanistersCollected = 0;

    [Header("Стани сюжету")]
    public bool station1SwitchActivated = false;
    public bool station1FuelFilled = false;
    public bool station2HallKeyFound = false;

    [Header("Звуки")]
    public AudioSource sfxSource;
    public AudioClip questCompleteClip;
    public AudioClip itemPickupClip;
    public AudioClip switchMechanismClip;
    public AudioClip trainCrashClip;

    [Header("Інвентар, Касети, Щоденник Ліри")]
    public List<InventoryEntry> items = new List<InventoryEntry>();
    public List<CassetteEntry> cassettes = new List<CassetteEntry>();
    public List<NotebookPage> notebookPages = new List<NotebookPage>();

    public event Action OnDataChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        InitStartingContent();
    }

    void InitStartingContent()
    {
        if (notebookPages.Count == 0)
        {
            notebookPages.Add(new NotebookPage
            {
                id = "note_00",
                dateAndStation = "ЗАПИС #00 // ПЕРЕД ВІДПРАВЛЕННЯМ",
                title = "Пам'ятка самій собі",
                content = "Якщо ти читаєш це і не впізнаєш почерк — не панікуй. Мене звати Ліра. Поруч зі мною Артур — колійний інженер. Ми їдемо на північ, на високогірну станцію «Нульовий Меридіан», де туман не дістає до хмар.\n\nНе виходь із світла прожектора. Білий Штиль забирає імена першими."
            });
            notebookPages.Add(new NotebookPage
            {
                id = "note_01",
                dateAndStation = "ЗАПИС #01 // 47-Й КІЛОМЕТР",
                title = "Властивості Білого Штилю",
                content = "Помітила дивну річ: поки старий дизель «Кайрос-7» гуде і колеса б'ють по стиках рейок, туман розступається. Вібрація руйнує його структуру. Але варто нам зупинитися — стіни вагонів починають пітніти сірим попелом."
            });
        }

        if (items.Count == 0)
        {
            items.Add(new InventoryEntry
            {
                id = "lira_notebook",
                itemName = "Блокнот пам'яті Ліри",
                description = "Пошарпаний польовий журнал у темно-синій обкладинці. Заповнюється новими нотатками на кожній станції.",
                count = 1,
                isConsumable = false
            });
        }
    }

    public void RegisterFuelCanisterPickedUp()
    {
        fuelCanistersCollected++;
        PlaySound(itemPickupClip);

        if (currentQuestId == "q_act1_fuel")
        {
            int shown = Mathf.Min(fuelCanistersCollected, 2);
            if (fuelCanistersCollected < 2)
            {
                SetQuest("q_act1_fuel", "Знайти 2 каністри дизельного палива (" + shown + "/2).");
            }
            else
            {
                CompleteCurrentQuestAndSetNext("q_act1_refuel", "Заправити тепловоз «Кайрос-7» та вирушити в дорогу.");
            }
        }
        else
        {
            Station1_BridgeController bridge = FindAnyObjectByType<Station1_BridgeController>();
            if (bridge != null)
            {
                MonologueUI m = FindAnyObjectByType<MonologueUI>();
                if (m != null) m.Show("Каністра дизеля! Віднесу її до бака тепловоза.");
            }
        }

        OnDataChanged?.Invoke();
    }

    public void UnlockNotebookPage(string id, string stationHeader, string title, string text)
    {
        for (int i = 0; i < notebookPages.Count; i++)
        {
            if (notebookPages[i].id == id) return;
        }
        notebookPages.Add(new NotebookPage
        {
            id = id,
            dateAndStation = stationHeader,
            title = title,
            content = text
        });
        PlaySound(itemPickupClip);
        OnDataChanged?.Invoke();
    }

    public bool HasItem(string id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].id == id && items[i].count > 0) return true;
        }
        return false;
    }

    public void ConsumeItemById(string id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].id == id)
            {
                items[i].count--;
                if (items[i].count <= 0) items.RemoveAt(i);
                OnDataChanged?.Invoke();
                return;
            }
        }
    }

    public void AddItem(string id, string itemName, string desc, Sprite icon, bool consumable = false, float heal = 0f)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].id == id)
            {
                items[i].count++;
                if (icon != null) items[i].icon = icon;
                PlaySound(itemPickupClip);
                OnDataChanged?.Invoke();
                return;
            }
        }

        items.Add(new InventoryEntry
        {
            id = id,
            itemName = itemName,
            description = desc,
            icon = icon,
            count = 1,
            isConsumable = consumable,
            healAmount = heal
        });
        PlaySound(itemPickupClip);
        OnDataChanged?.Invoke();
    }

    public bool UseItem(string id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].id == id && items[i].isConsumable)
            {
                PlayerHealth ph = FindAnyObjectByType<PlayerHealth>();
                if (ph != null)
                {
                    if (ph.IsDead || ph.currentHealth >= ph.maxHealth) return false;
                    ph.Heal(items[i].healAmount);
                    currentHP = ph.currentHealth;
                }
                else
                {
                    currentHP = Mathf.Min(maxHP, currentHP + items[i].healAmount);
                }

                items[i].count--;
                if (items[i].count <= 0) items.RemoveAt(i);
                PlaySound(itemPickupClip);
                OnDataChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    public void AddCassette(string id, string title, string transcript, AudioClip clip = null)
    {
        for (int i = 0; i < cassettes.Count; i++)
        {
            if (cassettes[i].id == id) return;
        }
        cassettes.Add(new CassetteEntry
        {
            id = id,
            title = title,
            transcript = transcript,
            voiceClip = clip
        });
        PlaySound(itemPickupClip);
        OnDataChanged?.Invoke();
    }

    public void SetQuest(string questId, string title, string newDescription)
    {
        currentQuestId = questId;
        currentQuestTitle = title.ToUpper();
        currentQuestDesc = newDescription;

        QuestTrackerUI ui = FindAnyObjectByType<QuestTrackerUI>();
        if (ui != null) ui.SetQuest(title, newDescription);

        OnDataChanged?.Invoke();
    }

    public void SetQuest(string questId, string newDescription)
    {
        SetQuest(questId, currentQuestTitle, newDescription);
    }

    public void CompleteCurrentQuestAndSetNext(string nextQuestId, string nextTitle, string nextDescription)
    {
        currentQuestId = nextQuestId;
        currentQuestTitle = nextTitle.ToUpper();
        currentQuestDesc = nextDescription;
        PlayQuestCompleteSound();

        QuestTrackerUI ui = FindAnyObjectByType<QuestTrackerUI>();
        if (ui != null) ui.SetQuest(nextTitle, nextDescription);

        OnDataChanged?.Invoke();
    }

    public void CompleteCurrentQuestAndSetNext(string nextQuestId, string nextDescription)
    {
        CompleteCurrentQuestAndSetNext(nextQuestId, currentQuestTitle, nextDescription);
    }

    public void PlayQuestCompleteSound()
    {
        if (sfxSource == null) return;
        if (questCompleteClip != null) sfxSource.PlayOneShot(questCompleteClip, 0.9f);
        else sfxSource.PlayOneShot(CreateToneChime(), 0.65f);
    }

    public void PlayRailwaySwitchSound()
    {
        if (sfxSource == null) return;
        if (switchMechanismClip != null) sfxSource.PlayOneShot(switchMechanismClip, 1.0f);
        else sfxSource.PlayOneShot(CreateRailwaySwitchClank(), 0.85f);
    }

    public void PlayTrainCrashSound()
    {
        if (sfxSource == null) return;
        if (trainCrashClip != null) sfxSource.PlayOneShot(trainCrashClip, 1.0f);
        else sfxSource.PlayOneShot(CreateTrainDerailCrash(), 0.9f);
    }

    void PlaySound(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip, 0.85f);
    }

    static AudioClip CreateToneChime()
    {
        int sampleRate = 44100;
        float duration = 0.45f;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float freq = t < 0.16f ? 523.25f : 659.25f;
            float env = Mathf.Exp(-t * 6.5f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.4f;
        }
        AudioClip clip = AudioClip.Create("QuestCompleteChime", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip CreateRailwaySwitchClank()
    {
        int sampleRate = 44100;
        float duration = 1.15f;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        System.Random rnd = new System.Random(42);
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float gear = Mathf.Sin(2f * Mathf.PI * (95f + t * 40f) * t) * Mathf.Sin(2f * Mathf.PI * 14f * t) * 0.25f;
            float clank1 = t > 0.15f ? Mathf.Exp(-(t - 0.15f) * 18f) * Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.7f : 0f;
            float clank2 = t > 0.72f ? Mathf.Exp(-(t - 0.72f) * 12f) * (Mathf.Sin(2f * Mathf.PI * 140f * t) * 0.6f + ((float)rnd.NextDouble() * 2f - 1f) * 0.45f) : 0f;
            data[i] = Mathf.Clamp(gear + clank1 + clank2, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create("RailwaySwitchClank", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip CreateTrainDerailCrash()
    {
        int sampleRate = 44100;
        float duration = 2.6f;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        System.Random rnd = new System.Random(108);
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float screech = Mathf.Sin(2f * Mathf.PI * (840f - t * 210f) * t) * Mathf.Exp(-t * 1.4f) * 0.35f;
            float impact = t > 0.45f ? Mathf.Exp(-(t - 0.45f) * 2.2f) * (((float)rnd.NextDouble() * 2f - 1f) * 0.75f + Mathf.Sin(2f * Mathf.PI * 58f * t) * 0.65f) : 0f;
            float rumble = Mathf.Sin(2f * Mathf.PI * 42f * t) * Mathf.Exp(-t * 1.1f) * 0.45f;
            data[i] = Mathf.Clamp(screech + impact + rumble, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create("TrainDerailCrash", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
