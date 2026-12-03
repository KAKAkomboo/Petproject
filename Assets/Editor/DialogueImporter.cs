using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Меню: Tools -> Import Dialogues
// Читає всі .txt з Assets/Dialogues/Text і створює/оновлює Dialogue Data в Assets/Dialogues
public class DialogueImporter
{
    const string SourceFolder = "Assets/Dialogues/Text";
    const string OutputFolder = "Assets/Dialogues";

    [MenuItem("Tools/Import Dialogues")]
    public static void ImportAll()
    {
        if (!Directory.Exists(SourceFolder))
        {
            Debug.LogError("Не знайдено папку " + SourceFolder);
            return;
        }

        string[] files = Directory.GetFiles(SourceFolder, "*.txt");
        int count = 0;

        for (int f = 0; f < files.Length; f++)
        {
            string name = Path.GetFileNameWithoutExtension(files[f]);
            string[] rawLines = File.ReadAllLines(files[f], System.Text.Encoding.UTF8);
            DialogueLine[] lines = Parse(rawLines, name);

            string assetPath = OutputFolder + "/" + name + ".asset";
            DialogueData data = AssetDatabase.LoadAssetAtPath<DialogueData>(assetPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<DialogueData>();
                AssetDatabase.CreateAsset(data, assetPath);
            }

            data.lines = lines;
            EditorUtility.SetDirty(data);
            count++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Імпортовано діалогів: " + count);
    }

    static DialogueLine[] Parse(string[] rawLines, string fileName)
    {
        List<DialogueLine> result = new List<DialogueLine>();
        List<DialogueChoice> pendingChoices = new List<DialogueChoice>();

        for (int i = 0; i < rawLines.Length; i++)
        {
            string line = rawLines[i].Trim();

            if (line.Length == 0 || line.StartsWith("#"))
            {
                continue;
            }

            if (line.StartsWith(">"))
            {
                // > Текст відповіді => номер
                int arrow = line.LastIndexOf("=>");
                if (arrow < 0 || result.Count == 0)
                {
                    Debug.LogWarning(fileName + ": неправильний рядок вибору: " + line);
                    continue;
                }

                DialogueChoice choice = new DialogueChoice();
                choice.text = line.Substring(1, arrow - 1).Trim();
                int.TryParse(line.Substring(arrow + 2).Trim(), out choice.nextLineIndex);
                AddChoice(result[result.Count - 1], choice);
                continue;
            }

            if (line == "@end")
            {
                // Після цієї репліки діалог закінчується (кнопка "Далі")
                if (result.Count == 0)
                {
                    continue;
                }
                DialogueChoice end = new DialogueChoice();
                end.text = "[ Далі ]";
                end.nextLineIndex = -1;
                AddChoice(result[result.Count - 1], end);
                continue;
            }

            int colon = line.IndexOf(':');
            if (colon < 0)
            {
                Debug.LogWarning(fileName + ": пропущено рядок без імені: " + line);
                continue;
            }

            DialogueLine dl = new DialogueLine();
            dl.speakerName = line.Substring(0, colon).Trim();
            dl.text = line.Substring(colon + 1).Trim();
            dl.choices = new DialogueChoice[0];
            result.Add(dl);
        }

        return result.ToArray();
    }

    static void AddChoice(DialogueLine line, DialogueChoice choice)
    {
        List<DialogueChoice> list = new List<DialogueChoice>(line.choices);
        list.Add(choice);
        line.choices = list.ToArray();
    }
}
