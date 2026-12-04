using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class DialogueImporter
{
    public static void ImportAll()
    {
        EnsureFolder("Assets", "Dialogues");

        CreateLiraTrainStation1();
        CreateMarkStation1();
        CreateAct3Final();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static void CreateLiraTrainStation1()
    {
        DialogueData d = GetOrCreate("Lira_Train_Station1");
        d.npcName = "Ліра (у вагоні)";
        d.nodes = new List<DialogueNode>
        {
            new DialogueNode
            {
                id = "start",
                speaker = "Ліра",
                text = "Артуре... ти повернувся. Я дивилася у щілину між віконницями — цей міст ніби висить у порожнечі. Коли вітер стихає, знизу чути, як шарудить попіл.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Як ти почуваєшся? Головний біль не повернувся?", nextId = "feelings" },
                    new DialogueChoice { text = "Що нам робити зі стрілкою попереду?", nextId = "switch_hint" },
                    new DialogueChoice { text = "Тримайся тепла. Я скоро повернуся.", nextId = "end" }
                }
            },
            new DialogueNode
            {
                id = "feelings",
                speaker = "Ліра",
                text = "Поки гуде двигун — я пам'ятаю все. Пам'ятаю, як ми вчилися читати старі залізничні карти при свічці, і як ти віддав мені свій шарф на перегоні... Але кожна зупинка стирає краї спогадів, ніби мокрий папір. Будь ласка, не затримуйся там надовго.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Я обіцяю. Ми доїдемо до вершини разом.", nextId = "promise" },
                    new DialogueChoice { text = "Нагадай, де шукати механізм стрілки.", nextId = "switch_hint" }
                }
            },
            new DialogueNode
            {
                id = "promise",
                speaker = "Ліра",
                text = "Я вірю тобі, Артуре. Навіть якщо світ за вікном перетвориться на суцільний білий шум — я триматимуся за твій голос.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Я йду перемкнути колію і знайти паливо.", nextId = "end" }
                }
            },
            new DialogueNode
            {
                id = "switch_hint",
                speaker = "Ліра",
                text = "Південна колія обірвана над прірвою. Тобі потрібно пройти коридорами на схід, піднятися сходами на другий ярус диспетчерської й перевести стрілку на північ. Якщо пульт без ручки — пошукай важіль у західних коморах унизу. І не забудь про каністри з дизелем!",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Зрозумів. Зачини двері зсередини, поки мене не буде.", nextId = "end" }
                }
            },
            new DialogueNode
            {
                id = "end",
                speaker = "Ліра",
                text = "Бережи себе, Артуре. Я на зв'язку по рації.",
                choices = new List<DialogueChoice>()
            }
        };
        EditorUtility.SetDirty(d);
    }

    static void CreateMarkStation1()
    {
        DialogueData d = GetOrCreate("Mark");
        d.npcName = "Марк (старий обхідник)";
        d.nodes = new List<DialogueNode>
        {
            new DialogueNode
            {
                id = "start",
                speaker = "Марк",
                text = "Жива душа... Я вже думав, що крім шепоту туману тут ніхто не ходить. Сховай ліхтар трохи нижче, хлопче — Скульптори реагують на рух, а Шептуни чують кожен твій подих.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Хто ти? Чому залишився на цьому мосту?", nextId = "story" },
                    new DialogueChoice { text = "Мені потрібно перемкнути колію на північ. Де важіль?", nextId = "lever" },
                    new DialogueChoice { text = "Що чекає нас на станції «Нульовий Меридіан»?", nextId = "meridian" }
                }
            },
            new DialogueNode
            {
                id = "story",
                speaker = "Марк",
                text = "Я тридцять років змащував тут стрілки. Коли прийшов Білий Штиль, усі побігли на останній ешелон, а моя дружина вже не могла йти... Вона забула моє ім'я за два дні до того, як туман накрив перон. Тепер я просто стежу, щоб семафор не згас. Може, хоч хтось доїде до чистого неба.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Мені шкода... Я везу дівчину, з якою відбувається те саме.", nextId = "empathy" },
                    new DialogueChoice { text = "Підкажи, де знайти важіль від пульта.", nextId = "lever" }
                }
            },
            new DialogueNode
            {
                id = "empathy",
                speaker = "Марк",
                text = "Тоді не зволікай ані хвилини, синку. Поки вона пам'ятає тепло твоїх рук — її ще можна врятувати. На «Меридіані» повітря розріджене, туман туди не піднімається. Тільки стережися Куратора.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Хто такий Куратор?", nextId = "meridian" },
                    new DialogueChoice { text = "Де лежить важіль від стрілки?", nextId = "lever" }
                }
            },
            new DialogueNode
            {
                id = "lever",
                speaker = "Марк",
                text = "Я зняв ручку з пульта, щоб люди Куратора не пустили сюди бронедрезину. Вона лежить у дальній західній коморі, за перегородкою тут унизу. Бери її, піднімайся сходами в кінці коридору на другий поверх і тягни до упору. Паливо шукай у південному коридорі та нагорі біля пульта.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Дякую, Марку. Бережи себе.", nextId = "end" }
                }
            },
            new DialogueNode
            {
                id = "meridian",
                speaker = "Марк",
                text = "Колишній начальник метеостанції. Він вирішив, що забуття — це порятунок від болю, і збирає нагорі тих, хто втратив пам'ять. Не вір його тихому голосу. Він забирає у людей минуле, щоб зробити їх слухняними.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Я не дозволю йому торкнутися Ліри.", nextId = "end" }
                }
            },
            new DialogueNode
            {
                id = "end",
                speaker = "Марк",
                text = "Хай колеса твого потяга не знають збою, інженере. Йди.",
                choices = new List<DialogueChoice>()
            }
        };
        EditorUtility.SetDirty(d);
    }

    static void CreateAct3Final()
    {
        DialogueData d = GetOrCreate("Act3_Final");
        d.npcName = "Куратор";
        d.nodes = new List<DialogueNode>
        {
            new DialogueNode
            {
                id = "start",
                speaker = "Куратор",
                text = "Ти все-таки дійшов, Артуре. Навіть після того, як колія зірвалася в ущелину... Подивися на неї. Вона спить спокійно. Без страху, без спогадів про попіл і смерть. Навіщо ти тягнеш її назад у біль?",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Ліро! Прокинься, це я! Відійди від неї, Кураторе!", nextId = "lira_wakes" },
                    new DialogueChoice { text = "Ти підірвав колію! Ти ледь не вбив нас обох!", nextId = "truth" }
                }
            },
            new DialogueNode
            {
                id = "truth",
                speaker = "Куратор",
                text = "Я зупинив ваш потяг, щоб урятувати її від тебе. Ти чіпляєшся за її минуле, а воно спалює її зсередини. Тут, під ретранслятором, Білий Штиль дарує вічний спокій.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Спокій без пам'яті — це смерть. Я забираю її!", nextId = "lira_wakes" }
                }
            },
            new DialogueNode
            {
                id = "lira_wakes",
                speaker = "Ліра",
                text = "Артуре?.. Голос... я знаю цей голос! Ти прийшов за мною... Куратор казав, що ти загинув під уламками, але я не повірила!",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "Я поруч, Ліро. Ми виходимо звідси разом!", nextId = "finale_choice" }
                }
            },
            new DialogueNode
            {
                id = "finale_choice",
                speaker = "Куратор",
                text = "Якщо ви вийдете за двері станції без захисту ретранслятора — спогади повернуться разом із холодом. Вибір за тобою, інженере.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice { text = "[Фінал] Взяти Ліру за руку і вивести на чисте гірське повітря", nextId = "good_end" },
                    new DialogueChoice { text = "[Фінал] Знищити пульт ретранслятора і назавжди зупинити Білий Штиль", nextId = "sacrifice_end" }
                }
            },
            new DialogueNode
            {
                id = "good_end",
                speaker = "Ліра",
                text = "Дивись, Артуре... Сонце. Справжнє сонце над хмарами. Я пам'ятаю твоє ім'я. Я пам'ятаю все.",
                choices = new List<DialogueChoice>()
            },
            new DialogueNode
            {
                id = "sacrifice_end",
                speaker = "Ліра",
                text = "Сигнал згас... Туман унизу розсіюється! Ми вільні, Артуре. Ми справді вільні.",
                choices = new List<DialogueChoice>()
            }
        };
        EditorUtility.SetDirty(d);
    }

    static DialogueData GetOrCreate(string fileName)
    {
        string path = "Assets/Dialogues/" + fileName + ".asset";
        DialogueData d = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (d == null)
        {
            d = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(d, path);
        }
        return d;
    }

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
