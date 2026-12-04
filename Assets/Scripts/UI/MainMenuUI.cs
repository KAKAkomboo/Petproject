using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Назва стартової сцени")]
    public string firstLevelSceneName = "Train_Hub";

    private GameObject mainPanel;
    private GameObject settingsPanel;
    private GameObject creditsPanel;
    private Button continueButton;
    private Text continueSubLabel;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        WhiteStillSaveSystem.ApplyAllSettings();

        EnsureEventSystem();
        BuildMenuCanvas();
        RefreshContinueState();
    }

    void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    string GetStationReadableName(string sceneName)
    {
        if (sceneName == "Train_Hub") return "Акт I — Залізне Депо";
        if (sceneName == "Station1") return "Акт II — Міст над Морем Попелу";
        if (sceneName == "Station2") return "Акт III — Нульовий Меридіан";
        return sceneName;
    }

    void RefreshContinueState()
    {
        bool hasSave = WhiteStillSaveSystem.HasSave();
        if (continueButton != null)
        {
            continueButton.interactable = hasSave;
            Text t = continueButton.GetComponentInChildren<Text>();
            if (t != null) t.color = hasSave ? new Color(0.92f, 0.93f, 0.96f) : new Color(0.45f, 0.47f, 0.50f);
        }
        if (continueSubLabel != null)
        {
            continueSubLabel.text = hasSave
                ? "Збереження: " + GetStationReadableName(WhiteStillSaveSystem.GetSavedScene())
                : "Немає активного збереження";
        }
    }

    void BuildMenuCanvas()
    {
        GameObject canvasGo = new GameObject("MainMenuCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGo.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Consolas", 22);

        // Темний атмосферний фон
        GameObject bg = CreatePanel(canvasGo.transform, "Background", Vector2.zero, Vector2.one, new Color(0.05f, 0.06f, 0.07f, 1f));
        CreatePanel(bg.transform, "FogBandTop", new Vector2(0f, 0.72f), new Vector2(1f, 1f), new Color(0.11f, 0.13f, 0.16f, 0.55f));
        CreatePanel(bg.transform, "AccentLine", new Vector2(0.08f, 0.14f), new Vector2(0.083f, 0.86f), new Color(0.75f, 0.22f, 0.20f, 0.85f));

        // Лівий заголовок гри
        CreateText(bg.transform, "Title", "WHITE STILL", font, 74, TextAnchor.UpperLeft,
            new Vector2(0.11f, 0.72f), new Vector2(0.65f, 0.86f), new Color(0.94f, 0.95f, 0.98f));
        CreateText(bg.transform, "Subtitle", "БІЛИЙ ШТИЛЬ // СИГНАЛ ЗАЛІЗНОЇ ДОРОГИ", font, 22, TextAnchor.UpperLeft,
            new Vector2(0.112f, 0.67f), new Vector2(0.65f, 0.73f), new Color(0.62f, 0.66f, 0.72f));

        // Головна панель кнопок
        mainPanel = CreatePanel(bg.transform, "MainButtonsPanel", new Vector2(0.11f, 0.18f), new Vector2(0.46f, 0.62f), new Color(0f, 0f, 0f, 0f));

        CreateMenuButton(mainPanel.transform, "РОЗПОЧАТИ ГРУ", font, new Vector2(0f, 0.82f), new Vector2(1f, 0.96f), () =>
        {
            WhiteStillSaveSystem.ClearSaveForNewGame();
            SceneManager.LoadScene(firstLevelSceneName);
        });

        continueButton = CreateMenuButton(mainPanel.transform, "ПРОДОВЖИТИ", font, new Vector2(0f, 0.63f), new Vector2(1f, 0.77f), () =>
        {
            if (WhiteStillSaveSystem.HasSave())
            {
                SceneManager.LoadScene(WhiteStillSaveSystem.GetSavedScene());
            }
        });

        continueSubLabel = CreateText(mainPanel.transform, "ContinueSub", "", font, 16, TextAnchor.UpperLeft,
            new Vector2(0.02f, 0.56f), new Vector2(1f, 0.62f), new Color(0.55f, 0.68f, 0.82f));

        CreateMenuButton(mainPanel.transform, "НАЛАШТУВАННЯ", font, new Vector2(0f, 0.39f), new Vector2(1f, 0.53f), () =>
        {
            ShowSubPanel(settingsPanel);
        });

        CreateMenuButton(mainPanel.transform, "КРЕДИТИ ТА МОДЕЛІ", font, new Vector2(0f, 0.20f), new Vector2(1f, 0.34f), () =>
        {
            ShowSubPanel(creditsPanel);
        });

        CreateMenuButton(mainPanel.transform, "ВИЙТИ З ГРИ", font, new Vector2(0f, 0.01f), new Vector2(1f, 0.15f), () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });

        // Панель налаштувань
        settingsPanel = BuildSettingsPanel(bg.transform, font);
        settingsPanel.SetActive(false);

        // Панель кредитів
        creditsPanel = BuildCreditsPanel(bg.transform, font);
        creditsPanel.SetActive(false);
    }

    GameObject BuildSettingsPanel(Transform parent, Font font)
    {
        GameObject panel = CreatePanel(parent, "SettingsPanel", new Vector2(0.50f, 0.20f), new Vector2(0.90f, 0.82f), new Color(0.09f, 0.10f, 0.12f, 0.96f));
        CreateText(panel.transform, "Header", "НАЛАШТУВАННЯ", font, 34, TextAnchor.UpperLeft,
            new Vector2(0.07f, 0.85f), new Vector2(0.93f, 0.94f), new Color(0.94f, 0.95f, 0.98f));

        // Гучність
        Text volLabel = CreateText(panel.transform, "VolLabel", "Загальна гучність: " + Mathf.RoundToInt(WhiteStillSaveSystem.GetMasterVolume() * 100f) + "%",
            font, 22, TextAnchor.MiddleLeft, new Vector2(0.07f, 0.70f), new Vector2(0.93f, 0.78f), Color.white);
        Slider volSlider = CreateSlider(panel.transform, new Vector2(0.07f, 0.63f), new Vector2(0.93f, 0.69f), 0f, 1f, WhiteStillSaveSystem.GetMasterVolume());
        volSlider.onValueChanged.AddListener(v =>
        {
            WhiteStillSaveSystem.SetMasterVolume(v);
            volLabel.text = "Загальна гучність: " + Mathf.RoundToInt(v * 100f) + "%";
        });

        // Чутливість миші
        Text sensLabel = CreateText(panel.transform, "SensLabel", "Чутливість камери: " + WhiteStillSaveSystem.GetMouseSensitivity().ToString("0.0"),
            font, 22, TextAnchor.MiddleLeft, new Vector2(0.07f, 0.48f), new Vector2(0.93f, 0.56f), Color.white);
        Slider sensSlider = CreateSlider(panel.transform, new Vector2(0.07f, 0.41f), new Vector2(0.93f, 0.47f), 0.3f, 8.0f, WhiteStillSaveSystem.GetMouseSensitivity());
        sensSlider.onValueChanged.AddListener(v =>
        {
            WhiteStillSaveSystem.SetMouseSensitivity(v);
            sensLabel.text = "Чутливість камери: " + v.ToString("0.0");
        });

        // Повноекранний режим
        bool isFull = WhiteStillSaveSystem.GetFullscreen();
        Button fullBtn = CreateMenuButton(panel.transform, isFull ? "ЕКРАН: ПОВНОЕКРАННИЙ" : "ЕКРАН: У ВІКНІ",
            font, new Vector2(0.07f, 0.24f), new Vector2(0.93f, 0.34f), null);
        fullBtn.onClick.AddListener(() =>
        {
            bool next = !WhiteStillSaveSystem.GetFullscreen();
            WhiteStillSaveSystem.SetFullscreen(next);
            Text t = fullBtn.GetComponentInChildren<Text>();
            if (t != null) t.text = next ? "ЕКРАН: ПОВНОЕКРАННИЙ" : "ЕКРАН: У ВІКНІ";
        });

        CreateMenuButton(panel.transform, "ЗАКРИТИ", font, new Vector2(0.07f, 0.06f), new Vector2(0.45f, 0.16f), () =>
        {
            panel.SetActive(false);
        });

        return panel;
    }

    GameObject BuildCreditsPanel(Transform parent, Font font)
    {
        GameObject panel = CreatePanel(parent, "CreditsPanel", new Vector2(0.50f, 0.16f), new Vector2(0.92f, 0.85f), new Color(0.09f, 0.10f, 0.12f, 0.96f));
        CreateText(panel.transform, "Header", "КРЕДИТИ ТА ВИКОРИСТАНІ 3D-МОДЕЛІ", font, 30, TextAnchor.UpperLeft,
            new Vector2(0.06f, 0.86f), new Vector2(0.94f, 0.95f), new Color(0.94f, 0.95f, 0.98f));

        string creditsText =
            "РОЗРОБКА, СЮЖЕТ ТА ГЕЙМДИЗАЙН:\n" +
            "• Ангеліна Проценко (KATORGɐ) — концепція, сценарій, левел-дизайн та програмування\n\n" +
            "3D-МОДЕЛІ, ТЕКСТУРИ ТА ОТОЧЕННЯ (3RD-PARTY ASSETS):\n" +
            "• Low-Poly Railway & Train Props — модульні моделі вагонів, рейок та залізничних ліхтарів (Sketchfab / Unity Asset Store, CC-BY)\n" +
            "• PS1 Retro Industrial Pack — ящики, бочки палива, труби та індустріальний реквізит\n" +
            "• Character Base Meshes — базові низькополігональні моделі персонажів (Артур, Ліра, Марк, Куратор)\n\n" +
            "ЗВУК ТА АТМОСФЕРА:\n" +
            "• Процедурний синтез звуків колії, аварії поїзда та сигналів інтерфейсу (Unity AudioClip DSP)\n" +
            "• Ембієнт залізничних станцій та вітру (Freesound / CC0)\n\n" +
            "Дякуємо за гру!";

        CreateText(panel.transform, "CreditsBody", creditsText, font, 19, TextAnchor.UpperLeft,
            new Vector2(0.06f, 0.18f), new Vector2(0.94f, 0.84f), new Color(0.82f, 0.85f, 0.90f));

        CreateMenuButton(panel.transform, "ЗАКРИТИ", font, new Vector2(0.06f, 0.05f), new Vector2(0.42f, 0.14f), () =>
        {
            panel.SetActive(false);
        });

        return panel;
    }

    void ShowSubPanel(GameObject target)
    {
        if (settingsPanel != null) settingsPanel.SetActive(target == settingsPanel && !settingsPanel.activeSelf);
        if (creditsPanel != null) creditsPanel.SetActive(target == creditsPanel && !creditsPanel.activeSelf);
    }

    GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    Text CreateText(Transform parent, string name, string content, Font font, int size, TextAnchor align, Vector2 min, Vector2 max, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Text t = go.AddComponent<Text>();
        t.text = content;
        t.font = font;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        return t;
    }

    Button CreateMenuButton(Transform parent, string label, Font font, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = CreatePanel(parent, "Btn_" + label, min, max, new Color(0.14f, 0.16f, 0.19f, 0.95f));
        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.14f, 0.16f, 0.19f, 0.95f);
        cb.highlightedColor = new Color(0.75f, 0.22f, 0.20f, 0.95f);
        cb.pressedColor = new Color(0.50f, 0.14f, 0.14f, 1f);
        cb.disabledColor = new Color(0.10f, 0.11f, 0.12f, 0.65f);
        btn.colors = cb;

        CreateText(go.transform, "Label", label, font, 23, TextAnchor.MiddleLeft,
            new Vector2(0.05f, 0f), new Vector2(0.95f, 1f), new Color(0.92f, 0.93f, 0.96f));

        if (onClick != null) btn.onClick.AddListener(onClick);
        return btn;
    }

    Slider CreateSlider(Transform parent, Vector2 min, Vector2 max, float minVal, float maxVal, float current)
    {
        GameObject go = new GameObject("Slider");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Slider slider = go.AddComponent<Slider>();
        slider.minValue = minVal;
        slider.maxValue = maxVal;
        slider.value = current;

        CreatePanel(go.transform, "Bg", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), new Color(0.22f, 0.24f, 0.28f, 1f));
        GameObject fillArea = CreatePanel(go.transform, "FillArea", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Color.clear);
        GameObject fill = CreatePanel(fillArea.transform, "Fill", Vector2.zero, Vector2.one, new Color(0.78f, 0.24f, 0.22f, 1f));
        slider.fillRect = fill.GetComponent<RectTransform>();

        GameObject handleArea = CreatePanel(go.transform, "HandleArea", Vector2.zero, Vector2.one, Color.clear);
        GameObject handle = CreatePanel(handleArea.transform, "Handle", new Vector2(0f, 0.1f), new Vector2(0.04f, 0.9f), new Color(0.95f, 0.95f, 0.98f, 1f));
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();

        return slider;
    }
}
