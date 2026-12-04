using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class InventoryEntry
{
    public string id;
    public string itemName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;
    public int count = 1;
    public bool isConsumable; // Наприклад, аптечка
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

// Живе на PersistentRoot і зберігає весь прогрес між сценами Train_Hub, Station1, Station2, Station3.
public class WhiteStillGameData : MonoBehaviour
{
    public static WhiteStillGameData Instance { get; private set; }

    [Header("Здоров'я гравця (для лікування аптечкою)")]
    public float maxHP = 100f;
    public float currentHP = 100f;

    [Header("Поточне завдання та прогрес")]
    public string currentQuestId = "q_act1_fuel";
    public string currentQuestTitle = "ПОТОЧНЕ ЗАВДАННЯ";
    public string currentQuestDesc = "Знайти 2 каністри дизельного палива на станції «Залізне Депо» (0/2).";
    public int fuelCanistersCollected = 0;
    public int switchesActivated = 0;
    public int totalSwitchesNeeded = 2;

    [Header("Звук виконання завдання")]
    public AudioSource sfxSource;
    public AudioClip questCompleteClip;
    public AudioClip itemPickupClip;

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
        // Початкові записи в Щоденнику Ліри (вже записані до старту гри!)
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

        // Стартовий предмет у сумці — Блокнот Ліри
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

    // --- ДОДАВАННЯ ЗАПИСУ В ЩОДЕННИК ---
    public void UnlockNotebookPage(string id, string stationHeader, string title, string text)
    {
        for (int i = 0; i < notebookPages.Count; i++)
        {
            if (notebookPages[i].id == id) return; // Вже відкрито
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

    // --- ІНВЕНТАР ТА АПТЕЧКА ---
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
                currentHP = Mathf.Min(maxHP, currentHP + items[i].healAmount);

                // Пробуємо оновити твій існуючий скрипт здоров'я на гравцеві, якщо він є
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    player.SendMessage("Heal", items[i].healAmount, SendMessageOptions.DontRequireReceiver);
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

    // --- КАСЕТИ ---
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

    // --- СИСТЕМА ЗАВДАНЬ + ЗВУК ВИКОНАННЯ ---
    public void SetQuest(string questId, string newDescription)
    {
        currentQuestId = questId;
        currentQuestDesc = newDescription;
        OnDataChanged?.Invoke();
    }

    public void CompleteCurrentQuestAndSetNext(string nextQuestId, string nextDescription)
    {
        currentQuestId = nextQuestId;
        currentQuestDesc = nextDescription;
        PlayQuestCompleteSound();
        OnDataChanged?.Invoke();
    }

    public void RegisterFuelCanisterPickedUp()
    {
        fuelCanistersCollected++;
        if (fuelCanistersCollected < 2)
        {
            SetQuest("q_act1_fuel", "Знайти 2 каністри дизельного палива (" + fuelCanistersCollected + "/2).");
        }
        else
        {
            UnlockNotebookPage("note_station1", "ЗАПИС #02 // СТАНЦІЯ «ЗАЛІЗНЕ ДЕПО»", "Сліди зачистки",
                "Обхідник Гнат каже, що «Архів» викачував спогади з усіх на станції. Його врятував лише власний склероз — туману просто не було за що зачепитися. Ми знайшли паливо, час повертатися у поїзд.");
            CompleteCurrentQuestAndSetNext("q_act1_return", "ЗАВДАННЯ ВИКОНАНО! Повернутися у поїзд «Кайрос-7» і вирушити далі.");
        }
    }

    public void RegisterRailwaySwitchActivated()
    {
        switchesActivated++;
        if (switchesActivated < totalSwitchesNeeded)
        {
            SetQuest("q_act2_switches", "Перевести стрілочні важелі колії (" + switchesActivated + "/" + totalSwitchesNeeded + ").");
        }
        else
        {
            UnlockNotebookPage("note_station2", "ЗАПИС #03 // СТАНЦІЯ «РОЗВИЛКА»", "Пастка на рейках",
                "Охоронці Куратора зняли важелі, щоб загнати нас у тупик. Поранений дезертир Марк попередив: Куратор хоче використати мій мозок як ретранслятор на вершині. Але колія на перевал тепер відкрита.");
            CompleteCurrentQuestAndSetNext("q_act2_return", "КОЛІЮ ПЕРЕВЕДЕНО! Повернутися у поїзд і рушити на підйом.");
        }
    }

    public void PlayQuestCompleteSound()
    {
        if (sfxSource == null) return;
        if (questCompleteClip != null)
        {
            sfxSource.PlayOneShot(questCompleteClip, 0.9f);
        }
        else
        {
            // Процедурний приємний двотоновий сигнал (як у MGS/Silent Hill), якщо аудіофайл ще не підключений!
            AudioClip generated = CreateToneChime();
            sfxSource.PlayOneShot(generated, 0.65f);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip, 0.8f);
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
            float freq = t < 0.16f ? 523.25f : 659.25f; // Ноти C5 -> E5
            float env = Mathf.Exp(-t * 6.5f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.4f;
        }
        AudioClip clip = AudioClip.Create("QuestCompleteChime", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
