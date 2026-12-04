using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class DialogueImporter
{
    struct TempChoice
    {
        public string text;
        public string nextId;
        public TempChoice(string t, string n) { text = t; nextId = n; }
    }

    struct TempNode
    {
        public string id;
        public string speaker;
        public string text;
        public List<TempChoice> choices;
        public TempNode(string id, string speaker, string text, params TempChoice[] ch)
        {
            this.id = id;
            this.speaker = speaker;
            this.text = text;
            this.choices = new List<TempChoice>(ch);
        }
    }

    public static void ImportAll()
    {
        EnsureFolder("Assets", "Dialogues");

        SaveDialogue("Lira_Train_Station1", "Ліра (у вагоні)", new List<TempNode>
        {
            new TempNode("start", "Ліра",
                "Артуре... ти повернувся. Я дивилася у щілину між віконницями — цей міст ніби висить у порожнечі. Коли вітер стихає, знизу чути, як шарудить попіл.",
                new TempChoice("Як ти почуваєшся? Головний біль не повернувся?", "feelings"),
                new TempChoice("Що нам робити зі стрілкою попереду?", "switch_hint"),
                new TempChoice("Тримайся тепла. Я скоро повернуся.", "end")
            ),
            new TempNode("feelings", "Ліра",
                "Поки гуде двигун — я пам'ятаю все. Пам'ятаю, як ми вчилися читати старі залізничні карти при свічці, і як ти віддав мені свій шарф на перегоні... Але кожна зупинка стирає краї спогадів, ніби мокрий папір. Будь ласка, не затримуйся там надовго.",
                new TempChoice("Я обіцяю. Ми доїдемо до вершини разом.", "promise"),
                new TempChoice("Нагадай, де шукати механізм стрілки.", "switch_hint")
            ),
            new TempNode("promise", "Ліра",
                "Я вірю тобі, Артуре. Навіть якщо світ за вікном перетвориться на суцільний білий шум — я триматимуся за твій голос.",
                new TempChoice("Я йду перемкнути колію і знайти паливо.", "end")
            ),
            new TempNode("switch_hint", "Ліра",
                "Південна колія обірвана над прірвою. Тобі потрібно пройти коридорами на схід, піднятися сходами на другий ярус диспетчерської й перевести стрілку на північ. Якщо пульт без ручки — пошукай важіль у західних коморах унизу. І не забудь про каністри з дизелем!",
                new TempChoice("Зрозумів. Зачини двері зсередини, поки мене не буде.", "end")
            ),
            new TempNode("end", "Ліра",
                "Бережи себе, Артуре. Я на зв'язку по рації."
            )
        });

        SaveDialogue("Mark", "Марк (старий обхідник)", new List<TempNode>
        {
            new TempNode("start", "Марк",
                "Жива душа... Я вже думав, що крім шепоту туману тут ніхто не ходить. Сховай ліхтар трохи нижче, хлопче — Скульптори реагують на рух, а Шептуни чують кожен твій подих.",
                new TempChoice("Хто ти? Чому залишився на цьому мосту?", "story"),
                new TempChoice("Мені потрібно перемкнути колію на північ. Де важіль?", "lever"),
                new TempChoice("Що чекає нас на станції «Нульовий Меридіан»?", "meridian")
            ),
            new TempNode("story", "Марк",
                "Я тридцять років змащував тут стрілки. Коли прийшов Білий Штиль, усі побігли на останній ешелон, а моя дружина вже не могла йти... Вона забула моє ім'я за два дні до того, як туман накрив перон. Тепер я просто стежу, щоб семафор не згас. Може, хоч хтось доїде до чистого неба.",
                new TempChoice("Мені шкода... Я везу дівчину, з якою відбувається те саме.", "empathy"),
                new TempChoice("Підкажи, де знайти важіль від пульта.", "lever")
            ),
            new TempNode("empathy", "Марк",
                "Тоді не зволікай ані хвилини, синку. Поки вона пам'ятає тепло твоїх рук — її ще можна врятувати. На «Меридіані» повітря розріджене, туман туди не піднімається. Тільки стережися Куратора.",
                new TempChoice("Хто такий Куратор?", "meridian"),
                new TempChoice("Де лежить важіль від стрілки?", "lever")
            ),
            new TempNode("lever", "Марк",
                "Я зняв ручку з пульта, щоб люди Куратора не пустили сюди бронедрезину. Вона лежить у дальній західній коморі, за перегородкою тут унизу. Бери її, піднімайся сходами в кінці коридору на другий поверх і тягни до упору. Паливо шукай у південному коридорі та нагорі біля пульта.",
                new TempChoice("Дякую, Марку. Бережи себе.", "end")
            ),
            new TempNode("meridian", "Марк",
                "Колишній начальник метеостанції. Він вирішив, що забуття — це порятунок від болю, і збирає нагорі тих, хто втратив пам'ять. Не вір його тихому голосу. Він забирає у людей минуле, щоб зробити їх слухняними.",
                new TempChoice("Я не дозволю йому торкнутися Ліри.", "end")
            ),
            new TempNode("end", "Марк",
                "Хай колеса твого потяга не знають збою, інженере. Йди."
            )
        });

        SaveDialogue("Act3_Final", "Куратор", new List<TempNode>
        {
            new TempNode("start", "Куратор",
                "Ти все-таки дійшов, Артуре. Навіть після того, як колія зірвалася в ущелину... Подивися на неї. Вона спить спокійно. Без страху, без спогадів про попіл і смерть. Навіщо ти тягнеш її назад у біль?",
                new TempChoice("Ліро! Прокинься, це я! Відійди від неї, Кураторе!", "lira_wakes"),
                new TempChoice("Ти підірвав колію! Ти ледь не вбив нас обох!", "truth")
            ),
            new TempNode("truth", "Куратор",
                "Я зупинив ваш потяг, щоб урятувати її від тебе. Ти чіпляєшся за її минуле, а воно спалює її зсередини. Тут, під ретранслятором, Білий Штиль дарує вічний спокій.",
                new TempChoice("Спокій без пам'яті — це смерть. Я забираю її!", "lira_wakes")
            ),
            new TempNode("lira_wakes", "Ліра",
                "Артуре?.. Голос... я знаю цей голос! Ти прийшов за мною... Куратор казав, що ти загинув під уламками, але я не повірила!",
                new TempChoice("Я поруч, Ліро. Ми виходимо звідси разом!", "finale_choice")
            ),
            new TempNode("finale_choice", "Куратор",
                "Якщо ви вийдете за двері станції без захисту ретранслятора — спогади повернуться разом із холодом. Вибір за тобою, інженере.",
                new TempChoice("[Фінал] Взяти Ліру за руку і вивести на чисте гірське повітря", "good_end"),
                new TempChoice("[Фінал] Знищити пульт ретранслятора і назавжди зупинити Білий Штиль", "sacrifice_end")
            ),
            new TempNode("good_end", "Ліра",
                "Дивись, Артуре... Сонце. Справжнє сонце над хмарами. Я пам'ятаю твоє ім'я. Я пам'ятаю все."
            ),
            new TempNode("sacrifice_end", "Ліра",
                "Сигнал згас... Туман унизу розсіюється! Ми вільні, Артуре. Ми справді вільні."
            )
        });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static void SaveDialogue(string fileName, string speakerTitle, List<TempNode> srcNodes)
    {
        string path = "Assets/Dialogues/" + fileName + ".asset";
        DialogueData d = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (d == null)
        {
            d = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(d, path);
        }

        Type dataType = d.GetType();
        SetFirstStringField(d, dataType, new[] { "npcName", "characterName", "speakerName", "title" }, speakerTitle);

        // Шукаємо поле списку вузлів/реплік у DialogueData
        FieldInfo listField = null;
        foreach (FieldInfo f in dataType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
        {
            if (typeof(IList).IsAssignableFrom(f.FieldType) && f.FieldType.IsGenericType)
            {
                listField = f;
                break;
            }
        }

        if (listField != null)
        {
            Type elemType = listField.FieldType.GetGenericArguments()[0];
            IList targetList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elemType));

            for (int i = 0; i < srcNodes.Count; i++)
            {
                TempNode sn = srcNodes[i];
                object nodeObj = Activator.CreateInstance(elemType);

                SetFirstStringField(nodeObj, elemType, new[] { "id", "nodeId", "key" }, sn.id);
                SetFirstStringField(nodeObj, elemType, new[] { "speaker", "speakerName", "name", "npcName" }, sn.speaker);
                SetFirstStringField(nodeObj, elemType, new[] { "text", "line", "dialogueText", "content" }, sn.text);

                // Шукаємо список виборів усередині вузла
                FieldInfo choicesField = null;
                foreach (FieldInfo nf in elemType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (typeof(IList).IsAssignableFrom(nf.FieldType) && nf.FieldType.IsGenericType)
                    {
                        choicesField = nf;
                        break;
                    }
                }

                if (choicesField != null)
                {
                    Type choiceType = choicesField.FieldType.GetGenericArguments()[0];
                    IList choiceList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(choiceType));

                    for (int c = 0; c < sn.choices.Count; c++)
                    {
                        TempChoice sc = sn.choices[c];
                        object chObj = Activator.CreateInstance(choiceType);

                        SetFirstStringField(chObj, choiceType, new[] { "text", "choiceText", "label", "optionText" }, sc.text);
                        SetFirstStringField(chObj, choiceType, new[] { "nextId", "nextNodeId", "targetId", "nextNode", "next" }, sc.nextId);

                        // Якщо nextNode задається індексом int, а не рядком
                        int targetIdx = srcNodes.FindIndex(x => x.id == sc.nextId);
                        if (targetIdx >= 0)
                        {
                            SetFirstIntField(chObj, choiceType, new[] { "nextIndex", "nextNodeIndex", "targetIndex", "next" }, targetIdx);
                        }

                        choiceList.Add(chObj);
                    }

                    choicesField.SetValue(nodeObj, choiceList);
                }

                targetList.Add(nodeObj);
            }

            listField.SetValue(d, targetList);
        }

        EditorUtility.SetDirty(d);
    }

    static void SetFirstStringField(object obj, Type t, string[] candidates, string value)
    {
        for (int i = 0; i < candidates.Length; i++)
        {
            FieldInfo f = t.GetField(candidates[i], BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null && f.FieldType == typeof(string))
            {
                f.SetValue(obj, value);
                return;
            }
        }
    }

    static void SetFirstIntField(object obj, Type t, string[] candidates, int value)
    {
        for (int i = 0; i < candidates.Length; i++)
        {
            FieldInfo f = t.GetField(candidates[i], BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null && f.FieldType == typeof(int))
            {
                f.SetValue(obj, value);
                return;
            }
        }
    }

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
