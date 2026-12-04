using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Назва стартової сцени")]
    public string firstLevelSceneName = "Train_Hub";

    [Header("Суцільний колір фону меню")]
    public Color solidBackgroundColor = new Color(0.18f, 0.19f, 0.16f, 1.0f);

    class MenuItemEntry
    {
        public string label;
        public bool hasDot;
        public bool interactable;
        public Button button;
        public Image bgImage;
        public Text labelText;
        public System.Action onClick;
    }

    private readonly List<MenuItemEntry> menuItems = new List<MenuItemEntry>();
    private readonly List<GameObject> hiddenGameplayCanvases = new List<GameObject>();
    private int selectedIndex = 0;

    private GameObject settingsOverlay;
    private GameObject creditsOverlay;
    private Canvas menuCanvas;

    static readonly Color ColTopBottomBar = new Color(0.86f, 0.86f, 0.81f, 1.0f);
    static readonly Color ColHeaderDark = new Color(0.20f, 0.21f, 0.18f, 1.0f);
    static readonly Color ColBtnIdle = new Color(0.34f, 0.35f, 0.30f, 1.0f);
    static readonly Color ColBtnSelected = new Color(0.95f, 0.94f, 0.86f, 1.0f);
    static readonly Color ColBtnDisabled = new Color(0.26f, 0.27f, 0.23f, 0.65f);
    static readonly Color ColTextIdle = new Color(0.90f, 0.90f, 0.85f, 1.0f);
    static readonly Color ColTextSelected = new Color(0.16f, 0.17f, 0.14f, 1.0f);
    static readonly Color ColTextDisabled = new Color(0.55f, 0.56f, 0.50f, 0.7f);
    static readonly Color ColTagGold = new Color(0.84f, 0.72f, 0.18f, 1.0f);

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        WhiteStillSaveSystem.ApplyAllSettings();

        EnsureEventSystem();
        BuildCleanMenu();
        HideGameplayHudWhileInMenu();
        SelectIndex(0);
    }

    void OnDestroy()
    {
        RestoreGameplayHud();
    }

    void HideGameplayHudWhileInMenu()
    {
        hiddenGameplayCanvases.Clear();
        Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < allCanvases.Length; i++)
        {
            if (menuCanvas != null && allCanvases[i] == menuCanvas) continue;
            if (allCanvases[i].gameObject.activeSelf)
            {
                allCanvases[i].gameObject.SetActive(false);
                hiddenGameplayCanvases.Add(allCanvases[i].gameObject);
            }
        }
    }

    void RestoreGameplayHud()
    {
        for (int i = 0; i < hiddenGameplayCanvases.Count; i++)
        {
            if (hiddenGameplayCanvases[i] != null)
            {
                hiddenGameplayCanvases[i].SetActive(true);
            }
        }
        hiddenGameplayCanvases.Clear();
    }

    void LoadGameScene(string sceneName)
    {
        RestoreGameplayHud();
        SceneManager.LoadScene(sceneName);
    }

    void Update()
    {
        if (settingsOverlay != null && settingsOverlay.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) settingsOverlay.SetActive(false);
            return;
        }
        if (creditsOverlay != null && creditsOverlay.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) creditsOverlay.SetActive(false);
            return;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            MoveSelection(1);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            MoveSelection(-1);
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
        {
            if (selectedIndex >= 0 && selectedIndex < menuItems.Count && menuItems[selectedIndex].interactable)
            {
                menuItems[selectedIndex].onClick?.Invoke();
            }
        }
    }

    void MoveSelection(int delta)
    {
        if (menuItems.Count == 0) return;
        int next = selectedIndex;
        for (int step = 0; step < menuItems.Count; step++)
        {
            next = (next + delta + menuItems.Count) % menuItems.Count;
            if (menuItems[next].interactable)
            {
                SelectIndex(next);
                return;
            }
        }
    }

    void SelectIndex(int index)
    {
        selectedIndex = index;
        for (int i = 0; i < menuItems.Count; i++)
        {
            var item = menuItems[i];
            bool active = (i == selectedIndex) && item.interactable;
            if (!item.interactable)
            {
                item.bgImage.color = ColBtnDisabled;
                item.labelText.color = ColTextDisabled;
            }
            else if (active)
            {
                item.bgImage.color = ColBtnSelected;
                item.labelText.color = ColTextSelected;
            }
            else
            {
                item.bgImage.color = ColBtnIdle;
                item.labelText.color = ColTextIdle;
            }
        }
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

    void BuildCleanMenu()
    {
        GameObject canvasGo = new GameObject("MGS_MainMenuCanvas");
        menuCanvas = canvasGo.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 1000;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGo.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 22);

        // Суцільний однотонний фон без зайвих елементів
        CreatePanel(canvasGo.transform, "SolidBackground", Vector2.zero, Vector2.one, solidBackgroundColor);

        // Верхня плашка MAIN MENU
        GameObject topBar = CreatePanel(canvasGo.transform, "TopHeaderBar", new Vector2(0f, 0.925f), new Vector2(1f, 1f), ColTopBottomBar);
        CreatePanel(topBar.transform, "TopBottomLine", new Vector2(0f, 0f), new Vector2(1f, 0.04f), new Color(0.55f, 0.56f, 0.49f, 1f));
        CreateText(topBar.transform, "MainMenuHeader", "MAIN MENU", font, 30, FontStyle.Bold, TextAnchor.MiddleLeft,
            new Vector2(0.032f, 0f), new Vector2(0.45f, 1f), ColHeaderDark);

        // Нижня плашка керування
        GameObject bottomBar = CreatePanel(canvasGo.transform, "BottomFooterBar", new Vector2(0f, 0f), new Vector2(1f, 0.075f), ColTopBottomBar);
        CreatePanel(bottomBar.transform, "BottomTopLine", new Vector2(0f, 0.96f), new Vector2(1f, 1f), new Color(0.55f, 0.56f, 0.49f, 1f));
        CreateText(bottomBar.transform, "ControlsHint", "[W / S] Navigate      [Enter / Click] Select      [Esc] Back",
            font, 20, FontStyle.Bold, TextAnchor.MiddleRight,
            new Vector2(0.45f, 0f), new Vector2(0.965f, 1f), ColHeaderDark);

        // Кнопки меню
        bool hasSave = WhiteStillSaveSystem.HasSave();

        AddMgsButton(canvasGo.transform, font, "НОВА ГРА", false, true, 0.77f, () =>
        {
            WhiteStillSaveSystem.ClearSaveForNewGame();
            LoadGameScene(firstLevelSceneName);
        });

        AddMgsButton(canvasGo.transform, font, "ПРОДОВЖИТИ", false, hasSave, 0.695f, () =>
        {
            if (WhiteStillSaveSystem.HasSave())
                LoadGameScene(WhiteStillSaveSystem.GetSavedScene());
        });

        AddMgsButton(canvasGo.transform, font, "НАЛАШТУВАННЯ", true, true, 0.585f, () =>
        {
            settingsOverlay.SetActive(true);
        });

        AddMgsButton(canvasGo.transform, font, "КРЕДИТИ", true, true, 0.51f, () =>
        {
            creditsOverlay.SetActive(true);
        });

        AddMgsButton(canvasGo.transform, font, "ВИЙТИ З ГРИ", false, true, 0.40f, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });

        settingsOverlay = BuildSettingsOverlay(canvasGo.transform, font);
        settingsOverlay.SetActive(false);

        creditsOverlay = BuildCreditsOverlay(canvasGo.transform, font);
        creditsOverlay.SetActive(false);
    }

    void AddMgsButton(Transform parent, Font font, string label, bool withDot, bool interactable, float topY, System.Action onClick)
    {
        float height = 0.056f;
        float xMin = 0.082f;
        float xMax = 0.425f;

        if (withDot)
        {
            CreateText(parent, "Dot_" + label, "•", font, 22, FontStyle.Bold, TextAnchor.MiddleCenter,
                new Vector2(xMin - 0.022f, topY - height), new Vector2(xMin - 0.004f, topY),
                new Color(0.92f, 0.92f, 0.86f, 0.9f));
        }

        GameObject btnGo = CreatePanel(parent, "Btn_" + label, new Vector2(xMin, topY - height), new Vector2(xMax, topY), ColBtnIdle);
        Image bg = btnGo.GetComponent<Image>();

        Text txt = CreateText(btnGo.transform, "Label", label, font, 21, FontStyle.Bold, TextAnchor.MiddleLeft,
            new Vector2(0.035f, 0f), new Vector2(0.96f, 1f), ColTextIdle);

        Button btn = btnGo.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.interactable = interactable;

        int idx = menuItems.Count;
        MenuItemEntry entry = new MenuItemEntry
        {
            label = label,
            hasDot = withDot,
            interactable = interactable,
            button = btn,
            bgImage = bg,
            labelText = txt,
            onClick = onClick
        };
        menuItems.Add(entry);

        btn.onClick.AddListener(() =>
        {
            if (entry.interactable) entry.onClick?.Invoke();
        });

        EventTrigger trigger = btnGo.AddComponent<EventTrigger>();
        EventTrigger.Entry hover = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        hover.callback.AddListener(_ =>
        {
            if (entry.interactable) SelectIndex(idx);
        });
        trigger.triggers.Add(hover);
    }

    GameObject BuildSettingsOverlay(Transform parent, Font font)
    {
        GameObject dim = CreatePanel(parent, "SettingsDim", Vector2.zero, Vector2.one, new Color(0.08f, 0.09f, 0.07f, 0.85f));
        GameObject box = CreatePanel(dim.transform, "SettingsBox", new Vector2(0.28f, 0.22f), new Vector2(0.72f, 0.78f), new Color(0.22f, 0.23f, 0.19f, 1f));
        CreatePanel(box.transform, "TopStrip", new Vector2(0f, 0.88f), new Vector2(1f, 1f), ColTopBottomBar);
        CreateText(box.transform, "Header", "НАЛАШТУВАННЯ", font, 24, FontStyle.Bold, TextAnchor.MiddleLeft,
            new Vector2(0.05f, 0.88f), new Vector2(0.95f, 1f), ColHeaderDark);

        Text volLabel = CreateText(box.transform, "VolLabel", "ГУЧНІСТЬ: " + Mathf.RoundToInt(WhiteStillSaveSystem.GetMasterVolume() * 100f) + "%",
            font, 20, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.06f, 0.72f), new Vector2(0.94f, 0.80f), ColTextIdle);
        Slider volSlider = CreateSlider(box.transform, new Vector2(0.06f, 0.65f), new Vector2(0.94f, 0.71f), 0f, 1f, WhiteStillSaveSystem.GetMasterVolume());
        volSlider.onValueChanged.AddListener(v =>
        {
            WhiteStillSaveSystem.SetMasterVolume(v);
            volLabel.text = "ГУЧНІСТЬ: " + Mathf.RoundToInt(v * 100f) + "%";
        });

        Text sensLabel = CreateText(box.transform, "SensLabel", "ЧУТЛИВІСТЬ МИШІ: " + WhiteStillSaveSystem.GetMouseSensitivity().ToString("0.0"),
            font, 20, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.06f, 0.50f), new Vector2(0.94f, 0.58f), ColTextIdle);
        Slider sensSlider = CreateSlider(box.transform, new Vector2(0.06f, 0.43f), new Vector2(0.94f, 0.49f), 0.3f, 8.0f, WhiteStillSaveSystem.GetMouseSensitivity());
        sensSlider.onValueChanged.AddListener(v =>
        {
            WhiteStillSaveSystem.SetMouseSensitivity(v);
            sensLabel.text = "ЧУТЛИВІСТЬ МИШІ: " + v.ToString("0.0");
        });

        bool isFull = WhiteStillSaveSystem.GetFullscreen();
        Button fullBtn = CreateSimpleButton(box.transform, isFull ? "ЕКРАН: ПОВНОЕКРАННИЙ" : "ЕКРАН: У ВІКНІ",
            font, new Vector2(0.06f, 0.25f), new Vector2(0.94f, 0.35f), null);
        fullBtn.onClick.AddListener(() =>
        {
            bool next = !WhiteStillSaveSystem.GetFullscreen();
            WhiteStillSaveSystem.SetFullscreen(next);
            Text t = fullBtn.GetComponentInChildren<Text>();
            if (t != null) t.text = next ? "ЕКРАН: ПОВНОЕКРАННИЙ" : "ЕКРАН: У ВІКНІ";
        });

        CreateSimpleButton(box.transform, "НАЗАД", font, new Vector2(0.06f, 0.07f), new Vector2(0.42f, 0.17f), () =>
        {
            dim.SetActive(false);
        });

        return dim;
    }

    GameObject BuildCreditsOverlay(Transform parent, Font font)
    {
        GameObject dim = CreatePanel(parent, "CreditsDim", Vector2.zero, Vector2.one, new Color(0.08f, 0.09f, 0.07f, 0.85f));
        GameObject box = CreatePanel(dim.transform, "CreditsBox", new Vector2(0.24f, 0.16f), new Vector2(0.76f, 0.84f), new Color(0.22f, 0.23f, 0.19f, 1f));
        CreatePanel(box.transform, "TopStrip", new Vector2(0f, 0.90f), new Vector2(1f, 1f), ColTopBottomBar);
        CreateText(box.transform, "Header", "КРЕДИТИ // АВТОРИ ТА 3D-МОДЕЛІ", font, 24, FontStyle.Bold, TextAnchor.MiddleLeft,
            new Vector2(0.05f, 0.90f), new Vector2(0.95f, 1f), ColHeaderDark);

        string body =
            "РОЗРОБКА, СЮЖЕТ ТА ГЕЙМДИЗАЙН:\n" +
            "• Ангеліна Проценко (KATORGɐ) — концепція, сценарій, левел-дизайн та програмування\n\n" +
            "3D-МОДЕЛІ ТА АСЕТИ:\n" +
            "• Використані моделі оточення, поїзда, реквізиту та персонажів згідно з вказаними джерелами та ліцензіями.\n\n" +
            "ЗВУК:\n" +
            "• Ембієнт та звукові ефекти гри.";

        CreateText(box.transform, "Body", body, font, 20, FontStyle.Normal, TextAnchor.UpperLeft,
            new Vector2(0.05f, 0.18f), new Vector2(0.95f, 0.86f), ColTextIdle);

        CreateSimpleButton(box.transform, "НАЗАД", font, new Vector2(0.05f, 0.05f), new Vector2(0.38f, 0.14f), () =>
        {
            dim.SetActive(false);
        });

        return dim;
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

    Text CreateText(Transform parent, string name, string content, Font font, int size, FontStyle style, TextAnchor align, Vector2 min, Vector2 max, Color color)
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
        t.fontStyle = style;
        t.alignment = align;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    Button CreateSimpleButton(Transform parent, string label, Font font, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = CreatePanel(parent, "Btn_" + label, min, max, ColBtnIdle);
        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = ColBtnIdle;
        cb.highlightedColor = ColBtnSelected;
        cb.pressedColor = ColBtnSelected;
        btn.colors = cb;

        CreateText(go.transform, "Label", label, font, 20, FontStyle.Bold, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, ColTextIdle);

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

        CreatePanel(go.transform, "Bg", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), new Color(0.14f, 0.15f, 0.12f, 1f));
        GameObject fillArea = CreatePanel(go.transform, "FillArea", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Color.clear);
        GameObject fill = CreatePanel(fillArea.transform, "Fill", Vector2.zero, Vector2.one, ColTagGold);
        slider.fillRect = fill.GetComponent<RectTransform>();

        GameObject handleArea = CreatePanel(go.transform, "HandleArea", Vector2.zero, Vector2.one, Color.clear);
        GameObject handle = CreatePanel(handleArea.transform, "Handle", new Vector2(0f, 0.1f), new Vector2(0.04f, 0.9f), ColBtnSelected);
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();

        return slider;
    }
}
