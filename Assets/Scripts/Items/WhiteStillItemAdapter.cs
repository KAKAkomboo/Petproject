using UnityEngine;

public class WhiteStillItemAdapter : MonoBehaviour, IInteractable
{
    public enum AdapterType
    {
        Cassette,
        SwitchLever,
        HallKey,
        GiftForLira
    }

    public AdapterType itemType = AdapterType.Cassette;
    public string itemId = "cassette_depot";
    public string itemTitle = "Касета з рейок";
    [TextArea(2, 6)] public string descriptionOrTranscript = "Стара магнітна стрічка.";
    public Sprite icon;
    public AudioClip voiceClip;

    public string GetPrompt()
    {
        return "Підібрати: " + itemTitle;
    }

    public void Interact()
    {
        var db = WhiteStillGameData.Instance;
        if (db != null)
        {
            if (itemType == AdapterType.Cassette)
            {
                db.AddCassette(itemId, itemTitle, descriptionOrTranscript, voiceClip);
                db.UnlockNotebookPage(
                    "note_cassette_" + itemId,
                    "РОЗШИФРОВКА КАСЕТИ // " + itemTitle.ToUpper(),
                    itemTitle,
                    descriptionOrTranscript
                );
            }
            else if (itemType == AdapterType.SwitchLever)
            {
                db.AddItem("lever_switch", itemTitle, descriptionOrTranscript, icon, false, 0f);
            }
            else if (itemType == AdapterType.HallKey)
            {
                db.station2HallKeyFound = true;
                db.AddItem("curator_hall_key", itemTitle, descriptionOrTranscript, icon, false, 0f);
                db.CompleteCurrentQuestAndSetNext(
                    "q_final_open_hall",
                    "ЗНАЙТИ ЛІРУ (КЛЮЧ ОТРИМАНО)",
                    "Ключ від головного залу знайдено! Відімкни масивні двері в залу з апсидою."
                );
            }
            else if (itemType == AdapterType.GiftForLira)
            {
                db.AddItem("gift_lira", itemTitle, descriptionOrTranscript, icon, false, 0f);
            }
        }

        MonologueUI m = FindAnyObjectByType<MonologueUI>();
        if (m != null)
        {
            if (itemType == AdapterType.Cassette) m.Show("Касету збережено. Можна прослухати в меню [Tab -> Аудіокасети].");
            else if (itemType == AdapterType.SwitchLever) m.Show("Важіль стрілочного переводу! Тепер треба піднятися на другий поверх до пульта.");
            else if (itemType == AdapterType.HallKey) m.Show("Ключ із биркою «Головний зал / Апсида»! Тепер можна відчинити двері до Ліри.");
            else m.Show("Це для Ліри... Я обов'язково віддам їй це.");
        }

        Destroy(gameObject);
    }
}
