using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";

    private GameObject pauseRoot;
    private GameObject mainPauseBox;
    private GameObject settingsBox;
    private GameObject quitConfirmBox;
    private bool isPaused = false;
    private bool quitToDesktopAfterConfirm = false;

    void Start()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
        BuildPauseCanvas();
        pauseRoot.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                if (quitConfirmBox != null && quitConfirmBox.activeSelf)
                {
                    quitConfirmBox.SetActive(false);
                    mainPauseBox.SetActive(true);
                }
                else if (settingsBox != null && settingsBox.activeSelf)
                {
                    settingsBox.SetActive(false);
                    mainPauseBox.SetActive(true);
                }
                else
                {
                    ResumeGame();
                }
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pauseRoot.SetActive(true);
        mainPauseBox.SetActive(true);
        settingsBox.SetActive(false);
        quitConfirmBox.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) pc.enabled = false;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseRoot.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) pc.enabled = true;
    }

    void BuildPauseCanvas()
    {
        GameObject canvasGo = new GameObject("PauseMenuCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGo.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Consolas", 22);

        pauseRoot = CreatePanel(canvasGo.transform, "PauseDimmer", Vector2.zero, Vector2.one, new Color(0.02f, 0.03f, 0.04f, 0.78f));

        // 1. Головне вікно паузи
        mainPauseBox = CreatePanel(pauseRoot.transform, "MainPauseBox", new Vector2(0.35f, 0.26f), new Vector2(0.65f, 0.76f), new Color(0.09f, 0.10f, 0.12f, 0.98f));
        CreateText(mainPauseBox.transform, "Title", "ПАУЗА", font, 38, TextAnchor.MiddleCenter,
            new Vector2(0.08f, 0.80f), new Vector2(0.92f, 0.94f), new Color(0.94f, 0.95f, 0.98f));

        CreateBtn(mainPauseBox.transform, "ПРОДОВЖИТИ ГРУ", font, new Vector2(0.10f, 0.60f), new Vector2(0.90f, 0.73f), ResumeGame);

        CreateBtn(mainPauseBox.transform, "НАЛАШТУВАННЯ", font, new Vector2(0.10f, 0.43f), new Vector2(0.90f, 0.56f), () =>
        {
            mainPauseBox.SetActive(false);
            settingsBox.SetActive(true);
        });

        CreateBtn(mainPauseBox.transform, "ВИЙТИ В ГОЛОВНЕ МЕНЮ", font, new Vector2(0.10f, 0.26f), new Vector2(0.90f, 0.39f), () =>
        {
            quitToDesktopAfterConfirm = false;
            mainPauseBox.SetActive(false);
            quitConfirmBox.SetActive(true);
        });

        CreateBtn(mainPauseBox.transform, "ВИЙТИ З ГРИ", font, new Vector2(0.10f, 0.09f), new Vector2(0.90f, 0.22f), () =>
        {
            quitToDesktopAfterConfirm = true;
            mainPauseBox.SetActive(false);
            quitConfirmBox.SetActive(true);
        });

        // 2. Вікно налаштувань у паузі
        settingsBox = CreatePanel(pauseRoot.transform, "PauseSettingsBox", new Vector2(0.32f, 0.24f), new Vector2(0.68f, 0.78f), new Color(0.09f, 0.10f, 0.12f, 0.98f));
        CreateText(settingsBox.transform, "Header", "НАЛАШТУВАННЯ", font, 32, TextAnchor.MiddleCenter,
            new Vector2(0.08f, 0.83f), new Vector2(0.92f, 0.95f), Color.white);

        Text volLabel = CreateText(settingsBox.transform, "VolLabel", "Загальна гучність: " + Mathf.RoundToInt(WhiteStillSaveSystem.GetMasterVolume() * 100f) + "%",
            font, 21, TextAnchor.MiddleLeft, new Vector2(0.08f, 0.68f), new Vector2(0.92f, 0.76f), Color.white);
        Slider volSlider = CreateSlider(settingsBox.transform, new Vector2(0.08f, 0.61f), new Vector2(0.92f, 0.67f), 0f, 1f, WhiteStillSaveSystem.GetMasterVolume());
        volSlider.onValueChanged.AddListener(v =>
        {
            WhiteStillSaveSystem.SetMasterVolume(v);
            volLabel.text = "Загальна гучність: " + Mathf.RoundToInt(v * 100f) + "%";
        });

        Text sensLabel = CreateText(settingsBox.transform, "SensLabel", "Чутливість камери: " + WhiteStillSaveSystem.GetMouseSensitivity().ToString("0.0"),
            font, 21, TextAnchor.MiddleLeft, new Vector2(0.08f, 0.46f), new Vector2(0.92f, 0.54f), Color.white);
        Slider sensSlider = CreateSlider(settingsBox.transform, new Vector2(0.08f, 0.39f), new Vector2(0.92f, 0.45f), 0.3f, 8.0f, WhiteStillSaveSystem.GetMouseSensitivity());
        sensSlider.onValueChanged.AddListener(v =>
        {
            WhiteStillSaveSystem.SetMouseSensitivity(v);
            sensLabel.text = "Чутливість камери: " + v.ToString("0.0");
        });

        bool isFull = WhiteStillSaveSystem.GetFullscreen();
        Button fullBtn = CreateBtn(settingsBox.transform, isFull ? "ЕКРАН: ПОВНОЕКРАННИЙ" : "ЕКРАН: У ВІКНІ",
            font, new Vector2(0.08f, 0.23f), new Vector2(0.92f, 0.33f), null);
        fullBtn.onClick.AddListener(() =>
        {
            bool next = !WhiteStillSaveSystem.GetFullscreen();
            WhiteStillSaveSystem.SetFullscreen(next);
            Text t = fullBtn.GetComponentInChildren<Text>();
            if (t != null) t.text = next ? "ЕКРАН: ПОВНОЕКРАННИЙ" : "ЕКРАН: У ВІКНІ";
        });

        CreateBtn(settingsBox.transform, "НАЗАД", font, new Vector2(0.25f, 0.06f), new Vector2(0.75f, 0.17f), () =>
        {
            settingsBox.SetActive(false);
            mainPauseBox.SetActive(true);
        });

        // 3. Вікно попередження при виході!
        quitConfirmBox = CreatePanel(pauseRoot.transform, "QuitConfirmBox", new Vector2(0.28f, 0.28f), new Vector2(0.72f, 0.72f), new Color(0.11f, 0.08f, 0.08f, 0.99f));
        CreateText(quitConfirmBox.transform, "WarnTitle", "ПОПЕРЕДЖЕННЯ ПРО ЗБЕРЕЖЕННЯ", font, 28, TextAnchor.MiddleCenter,
            new Vector2(0.06f, 0.76f), new Vector2(0.94f, 0.91f), new Color(0.96f, 0.35f, 0.30f));

        CreateText(quitConfirmBox.transform, "WarnBody",
            "Гра зберігається автоматично лише в той момент, коли ви перейшли на нову локацію.\n\n" +
            "Усі дії на поточній станції будуть втрачені. Ви точно хочете вийти?",
            font, 22, TextAnchor.MiddleCenter,
            new Vector2(0.07f, 0.32f), new Vector2(0.93f, 0.74f), new Color(0.92f, 0.92f, 0.94f));

        CreateBtn(quitConfirmBox.transform, "ТАК, ВИЙТИ", font, new Vector2(0.08f, 0.10f), new Vector2(0.47f, 0.24f), () =>
        {
            Time.timeScale = 1f;
            if (quitToDesktopAfterConfirm)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            else
            {
                SceneManager.LoadScene(mainMenuSceneName);
            }
        });

        CreateBtn(quitConfirmBox.transform, "НІ, ЗАЛИШИТИСЯ", font, new Vector2(0.53f, 0.10f), new Vector2(0.92f, 0.24f), () =>
        {
            quitConfirmBox.SetActive(false);
            mainPauseBox.SetActive(true);
        });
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
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    Button CreateBtn(Transform parent, string label, Font font, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = CreatePanel(parent, "Btn_" + label, min, max, new Color(0.16f, 0.18f, 0.21f, 0.95f));
        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.16f, 0.18f, 0.21f, 0.95f);
        cb.highlightedColor = new Color(0.75f, 0.22f, 0.20f, 0.95f);
        cb.pressedColor = new Color(0.50f, 0.14f, 0.14f, 1f);
        btn.colors = cb;

        CreateText(go.transform, "Label", label, font, 21, TextAnchor.MiddleCenter,
            new Vector2(0.04f, 0f), new Vector2(0.96f, 1f), Color.white);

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
