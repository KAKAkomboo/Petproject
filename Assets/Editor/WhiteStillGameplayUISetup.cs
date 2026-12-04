using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class WhiteStillGameplayUISetup
{
    static readonly Color ColSolidBg = new Color(0.03f, 0.04f, 0.038f, 1.0f);
    static readonly Color ColCardBg = new Color(0.055f, 0.072f, 0.068f, 1.0f);
    static readonly Color ColTextMain = new Color(0.90f, 0.92f, 0.90f, 1f);
    static readonly Color ColGreen = new Color(0.37f, 0.88f, 0.53f, 1f);
    static readonly Color ColAmber = new Color(0.88f, 0.65f, 0.27f, 1f);

    [MenuItem("Tools/Build Full Inventory, Notebook & Cassettes")]
    public static void BuildGameplaySystems()
    {
        GameObject persistentRoot = GameObject.Find("PersistentRoot");
        if (persistentRoot == null)
        {
            persistentRoot = new GameObject("PersistentRoot");
            Undo.RegisterCreatedObjectUndo(persistentRoot, "Create PersistentRoot");
        }

        // Вішаємо WhiteStillGameData на PersistentRoot
        WhiteStillGameData gameData = persistentRoot.GetComponent<WhiteStillGameData>();
        if (gameData == null) gameData = persistentRoot.AddComponent<WhiteStillGameData>();

        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            Debug.LogError("Не знайдено 'Canvas'!");
            return;
        }

        Sprite spPanel = PrepSprite("UI_Panel_9Slice", true);
        Sprite spBtnNorm = PrepSprite("UI_Button_Normal", true);
        Sprite spBtnAct = PrepSprite("UI_Button_Active", true);
        Sprite spSlot = PrepSprite("UI_Slot_Square", false);

        Transform menuP = FindDeepChild(canvasObj.transform, "MenuPanel");
        if (menuP == null)
        {
            Debug.LogError("Не знайдено 'MenuPanel' у Canvas!");
            return;
        }

        Undo.RecordObject(menuP.gameObject, "Rebuild MenuPanel");

        // Очищаємо старі з'їхавші дочірні об'єкти всередині MenuPanel і будуємо чистий 3-вкладковий інтерфейс
        for (int i = menuP.childCount - 1; i >= 0; i--)
        {
            Undo.DestroyObjectImmediate(menuP.GetChild(i).gameObject);
        }

        RectTransform mrt = menuP.GetComponent<RectTransform>();
        mrt.anchorMin = Vector2.zero; mrt.anchorMax = Vector2.one;
        mrt.offsetMin = Vector2.zero; mrt.offsetMax = Vector2.zero;

        Image mBg = menuP.GetComponent<Image>();
        if (mBg == null) mBg = menuP.gameObject.AddComponent<Image>();
        mBg.sprite = null;
        mBg.color = ColSolidBg;

        // Головний контейнер меню по центру (1240 x 720)
        GameObject win = CreateBox("Menu_Container", menuP, spPanel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1240f, 720f));

        // Верхня панель вкладок
        GameObject topBar = new GameObject("Tabs_Header");
        topBar.transform.SetParent(win.transform, false);
        RectTransform tbRt = topBar.AddComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0f, 1f); tbRt.anchorMax = new Vector2(1f, 1f);
        tbRt.pivot = new Vector2(0.5f, 1f);
        tbRt.anchoredPosition = new Vector2(0f, -24f);
        tbRt.sizeDelta = new Vector2(-48f, 54f);
        HorizontalLayoutGroup hlg = topBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 14f;
        hlg.childControlWidth = true; hlg.childControlHeight = true;

        Button btnInv = CreateBtn("Tab_Inv", topBar.transform, spBtnAct, spBtnAct, "ІНВЕНТАР");
        Button btnCas = CreateBtn("Tab_Cas", topBar.transform, spBtnNorm, spBtnAct, "АУДІОКАСЕТИ");
        Button btnNot = CreateBtn("Tab_Not", topBar.transform, spBtnNorm, spBtnAct, "ЩОДЕННИК ЛІРИ");
        Button btnClose = CreateBtn("Tab_Close", topBar.transform, spBtnNorm, spBtnAct, "ЗАКРИТИ [TAB]");

        // --- ВКЛАДКА 1: ІНВЕНТАР ---
        GameObject pageInv = CreateStretchArea("Page_Inventory", win.transform, new Vector2(24f, 24f), new Vector2(-24f, -96f));
        GameObject gridBox = CreateBox("Grid_Container", pageInv.transform, spPanel, new Vector2(0f, 0.5f), new Vector2(310f, 0f), new Vector2(620f, 580f));
        GameObject gridParent = CreateStretchArea("Slots_Grid", gridBox.transform, new Vector2(24f, 24f), new Vector2(-24f, -24f));
        GridLayoutGroup glg = gridParent.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(132f, 132f);
        glg.spacing = new Vector2(14f, 14f);

        GameObject infoBox = CreateBox("Item_Info", pageInv.transform, spPanel, new Vector2(1f, 0.5f), new Vector2(-270f, 0f), new Vector2(540f, 580f));
        TMP_Text iTitle = CreateTMP("Item_Title", infoBox.transform, "БЛОКНОТ ПАМ'ЯТІ ЛІРИ", 24, ColAmber, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -64), new Vector2(-24, -24));
        iTitle.fontStyle = FontStyles.Bold;
        TMP_Text iDesc = CreateTMP("Item_Desc", infoBox.transform, "Опис предмета...", 20, ColTextMain, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(24, 96), new Vector2(-24, -76));
        Button useBtn = CreateBtn("Use_Item_Btn", infoBox.transform, spBtnAct, spBtnAct, "[ ВИКОРИСТАТИ ]");
        RectTransform uRt = useBtn.GetComponent<RectTransform>();
        uRt.anchorMin = new Vector2(0.5f, 0f); uRt.anchorMax = new Vector2(0.5f, 0f);
        uRt.pivot = new Vector2(0.5f, 0f);
        uRt.anchoredPosition = new Vector2(0f, 24f);
        uRt.sizeDelta = new Vector2(360f, 52f);

        // --- ВКЛАДКА 2: АУДІОКАСЕТИ ---
        GameObject pageCas = CreateStretchArea("Page_Cassettes", win.transform, new Vector2(24f, 24f), new Vector2(-24f, -96f));
        GameObject casListBox = CreateBox("Cassette_List_Box", pageCas.transform, spPanel, new Vector2(0f, 0.5f), new Vector2(210f, 0f), new Vector2(420f, 580f));
        GameObject casListParent = CreateStretchArea("List_Content", casListBox.transform, new Vector2(20f, 20f), new Vector2(-20f, -20f));
        VerticalLayoutGroup cvlg = casListParent.AddComponent<VerticalLayoutGroup>();
        cvlg.spacing = 10f; cvlg.childControlHeight = false; cvlg.childControlWidth = true;

        GameObject casViewBox = CreateBox("Cassette_Player_Box", pageCas.transform, spPanel, new Vector2(1f, 0.5f), new Vector2(-370f, 0f), new Vector2(740f, 580f));
        TMP_Text cTitle = CreateTMP("Cas_Title", casViewBox.transform, "АУДІОРОЗШИФРОВКА", 24, ColGreen, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -66), new Vector2(-28, -24));
        cTitle.fontStyle = FontStyles.Bold;
        TMP_Text cBody = CreateTMP("Cas_Body", casViewBox.transform, "Оберіть касету зліва...", 20, ColTextMain, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(28, 28), new Vector2(-28, -80));
        pageCas.SetActive(false);

        // --- ВКЛАДКА 3: ЩОДЕННИК ЛІРИ ---
        GameObject pageNot = CreateBox("Page_Notebook", win.transform, spPanel, new Vector2(0.5f, 0.5f), new Vector2(0f, -36f), new Vector2(1192f, 580f));
        TMP_Text nDate = CreateTMP("Note_Date", pageNot.transform, "ЗАПИС #00", 17, ColGreen, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(36, -52), new Vector2(-36, -24));
        TMP_Text nTitle = CreateTMP("Note_Title", pageNot.transform, "ЗАГОЛОВОК", 26, ColAmber, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(36, -92), new Vector2(-36, -54));
        nTitle.fontStyle = FontStyles.Bold;
        TMP_Text nBody = CreateTMP("Note_Body", pageNot.transform, "Текст сторінки...", 21, ColTextMain, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(36, 86), new Vector2(-36, -104));

        Button prevBtn = CreateBtn("Prev_Page", pageNot.transform, spBtnNorm, spBtnAct, "← ПОПЕРЕДНЯ");
        RectTransform prevRt = prevBtn.GetComponent<RectTransform>();
        prevRt.anchorMin = prevRt.anchorMax = prevRt.pivot = new Vector2(0f, 0f);
        prevRt.anchoredPosition = new Vector2(36f, 22f); prevRt.sizeDelta = new Vector2(220f, 46f);

        Button nextBtn = CreateBtn("Next_Page", pageNot.transform, spBtnNorm, spBtnAct, "НАСТУПНА →");
        RectTransform nextRt = nextBtn.GetComponent<RectTransform>();
        nextRt.anchorMin = nextRt.anchorMax = nextRt.pivot = new Vector2(1f, 0f);
        nextRt.anchoredPosition = new Vector2(-36f, 22f); nextRt.sizeDelta = new Vector2(220f, 46f);

        TMP_Text nCounter = CreateTMP("Page_Counter", pageNot.transform, "СТОРІНКА 1 / 2", 18, ColGreen, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-150f, 22f), new Vector2(150f, 68f));
        pageNot.SetActive(false);

        // Підключаємо WhiteStillFullMenuUI до MenuPanel
        WhiteStillFullMenuUI menuUI = menuP.GetComponent<WhiteStillFullMenuUI>();
        if (menuUI == null) menuUI = menuP.gameObject.AddComponent<WhiteStillFullMenuUI>();
        menuUI.pageInventory = pageInv;
        menuUI.pageCassettes = pageCas;
        menuUI.pageNotebook = pageNot;
        menuUI.tabBtnInventory = btnInv;
        menuUI.tabBtnCassettes = btnCas;
        menuUI.tabBtnNotebook = btnNot;
        menuUI.closeMenuBtn = btnClose;
        menuUI.spriteBtnNormal = spBtnNorm;
        menuUI.spriteBtnActive = spBtnAct;
        menuUI.spriteSlot = spSlot;

        menuUI.inventoryGridParent = gridParent.transform;
        menuUI.invItemTitle = iTitle;
        menuUI.invItemDesc = iDesc;
        menuUI.useItemBtn = useBtn;
        menuUI.useItemBtnText = useBtn.GetComponentInChildren<TMP_Text>();

        menuUI.cassettesListParent = casListParent.transform;
        menuUI.cassetteTitleText = cTitle;
        menuUI.cassetteTranscriptText = cBody;

        menuUI.notebookHeaderText = nDate;
        menuUI.notebookTitleText = nTitle;
        menuUI.notebookBodyText = nBody;
        menuUI.notebookPageCounter = nCounter;
        menuUI.prevPageBtn = prevBtn;
        menuUI.nextPageBtn = nextBtn;

        // Зв'язуємо з QuestPanel на HUD
        Transform questP = FindDeepChild(canvasObj.transform, "QuestPanel");
        if (questP != null)
        {
            TMP_Text[] qTexts = questP.GetComponentsInChildren<TMP_Text>(true);
            if (qTexts.Length >= 1) menuUI.hudQuestHeaderText = qTexts[0];
            if (qTexts.Length >= 2) menuUI.hudQuestBodyText = qTexts[1];
        }

        EditorUtility.SetDirty(canvasObj);
        EditorUtility.SetDirty(persistentRoot);
        Debug.Log("Готово! Інвентар, Щоденник Ліри, Аудіокасети та Таск-Трекер повністю зібрані й підключені.");
    }

    static Sprite PrepSprite(string name, bool sliced)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:Texture2D");
        if (guids.Length == 0) return null;
        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.filterMode = FilterMode.Point;
            if (sliced) imp.spriteBorder = new Vector4(8, 8, 8, 8);
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject CreateBox(string name, Transform parent, Sprite sp, Vector2 anchorPivot, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchorPivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        if (sp != null) { img.sprite = sp; img.type = Image.Type.Sliced; img.color = Color.white; }
        else img.color = ColCardBg;
        return go;
    }

    static GameObject CreateStretchArea(string name, Transform parent, Vector2 oMin, Vector2 oMax)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = oMin; rt.offsetMax = oMax;
        return go;
    }

    static Button CreateBtn(string name, Transform parent, Sprite norm, Sprite act, string label)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        Image img = go.AddComponent<Image>();
        if (norm != null) { img.sprite = norm; img.type = Image.Type.Sliced; img.color = Color.white; }
        else img.color = new Color(0.08f, 0.12f, 0.10f, 1f);

        Button btn = go.AddComponent<Button>();
        if (act != null)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            SpriteState ss = btn.spriteState;
            ss.highlightedSprite = act; ss.pressedSprite = act; ss.selectedSprite = act;
            btn.spriteState = ss;
        }
        CreateTMP("Label", go.transform, label, 18, ColTextMain, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(10, 4), new Vector2(-10, -4));
        return btn;
    }

    static TMP_Text CreateTMP(string name, Transform parent, string text, float size, Color col, TextAlignmentOptions align, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = oMin; rt.offsetMax = oMax;
        TMP_Text tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size; tmp.color = col;
        tmp.alignment = align; tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    static Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform c in parent)
        {
            if (c.name == name) return c;
            Transform r = FindDeepChild(c, name);
            if (r != null) return r;
        }
        return null;
    }
}
