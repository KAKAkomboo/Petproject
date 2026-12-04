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

    // Кольори чорнила на паперовому щоденнику
    static readonly Color ColInkDark = new Color(0.14f, 0.12f, 0.10f, 1f);
    static readonly Color ColInkTitle = new Color(0.35f, 0.12f, 0.10f, 1f);
    static readonly Color ColInkStamp = new Color(0.16f, 0.30f, 0.24f, 1f);

    [MenuItem("Tools/Build Full Inventory, Notebook & Cassettes")]
    public static void BuildGameplaySystems()
    {
        GameObject persistentRoot = GameObject.Find("PersistentRoot");
        if (persistentRoot == null)
        {
            persistentRoot = new GameObject("PersistentRoot");
            Undo.RegisterCreatedObjectUndo(persistentRoot, "Create PersistentRoot");
        }

        WhiteStillGameData gameData = persistentRoot.GetComponent<WhiteStillGameData>();
        if (gameData == null) gameData = persistentRoot.AddComponent<WhiteStillGameData>();

        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            Debug.LogError("Не знайдено 'Canvas'!");
            return;
        }

        // Видаляємо старий зламаний компонент UnifiedMenuUI з Canvas, якщо він залишився і спамить помилками в консоль!
        Component oldBrokenMenu = canvasObj.GetComponent("UnifiedMenuUI");
        if (oldBrokenMenu != null)
        {
            Undo.DestroyObjectImmediate(oldBrokenMenu);
        }

        Sprite spPanel = PrepSprite("UI_Panel_9Slice", true);
        Sprite spBtnNorm = PrepSprite("UI_Button_Normal", true);
        Sprite spBtnAct = PrepSprite("UI_Button_Active", true);
        Sprite spSlot = PrepSprite("UI_Slot_Square", true);
        Sprite spNotebook = PrepSprite("UI_Open_Notebook", false);

        Transform menuP = FindDeepChild(canvasObj.transform, "MenuPanel");
        if (menuP == null)
        {
            Debug.LogError("Не знайдено 'MenuPanel' у Canvas!");
            return;
        }

        Undo.RecordObject(menuP.gameObject, "Rebuild MenuPanel");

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

        // Головне вікно меню (1240 x 720)
        GameObject win = CreatePanelBox("Menu_Container", menuP, spPanel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1240f, 720f));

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

        // ==================== ВКЛАДКА 1: ІНВЕНТАР (ЧІТКО 2 КОЛОНКИ БЕЗ ПЕРЕКРИТТЯ!) ====================
        GameObject pageInv = CreateStretchArea("Page_Inventory", win.transform, new Vector2(24f, 24f), new Vector2(-24f, -96f));

        // Ліва колонка: Сітка слотів (620px зліва, прив'язана до лівого краю anchor 0..0)
        GameObject gridBox = CreatePanelBox("Grid_Container", pageInv.transform, spPanel, new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(620f, 580f));
        GameObject gridParent = CreateStretchArea("Slots_Grid", gridBox.transform, new Vector2(26f, 26f), new Vector2(-26f, -26f));
        GridLayoutGroup glg = gridParent.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(130f, 130f);
        glg.spacing = new Vector2(16f, 16f);
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 4;

        // Права колонка: Опис предмета (550px справа, прив'язана до правого краю anchor 1..1)
        GameObject infoBox = CreatePanelBox("Item_Info", pageInv.transform, spPanel, new Vector2(1f, 0.5f), new Vector2(0f, 0f), new Vector2(552f, 580f));
        TMP_Text iTitle = CreateTMP("Item_Title", infoBox.transform, "БЛОКНОТ ПАМ'ЯТІ ЛІРИ", 24, ColAmber, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -68), new Vector2(-28, -26));
        iTitle.fontStyle = FontStyles.Bold;
        TMP_Text iDesc = CreateTMP("Item_Desc", infoBox.transform, "Опис предмета...", 20, ColTextMain, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(28, 96), new Vector2(-28, -80));
        Button useBtn = CreateBtn("Use_Item_Btn", infoBox.transform, spBtnAct, spBtnAct, "[ ВИКОРИСТАТИ ]");
        RectTransform uRt = useBtn.GetComponent<RectTransform>();
        uRt.anchorMin = new Vector2(0.5f, 0f); uRt.anchorMax = new Vector2(0.5f, 0f);
        uRt.pivot = new Vector2(0.5f, 0f);
        uRt.anchoredPosition = new Vector2(0f, 26f);
        uRt.sizeDelta = new Vector2(360f, 52f);

        // ==================== ВКЛАДКА 2: АУДІОКАСЕТИ (2 КОЛОНКИ БЕЗ ПЕРЕКРИТТЯ) ====================
        GameObject pageCas = CreateStretchArea("Page_Cassettes", win.transform, new Vector2(24f, 24f), new Vector2(-24f, -96f));
        GameObject casListBox = CreatePanelBox("Cassette_List_Box", pageCas.transform, spPanel, new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(420f, 580f));
        GameObject casListParent = CreateStretchArea("List_Content", casListBox.transform, new Vector2(20f, 20f), new Vector2(-20f, -20f));
        VerticalLayoutGroup cvlg = casListParent.AddComponent<VerticalLayoutGroup>();
        cvlg.spacing = 10f; cvlg.childControlHeight = false; cvlg.childControlWidth = true;

        GameObject casViewBox = CreatePanelBox("Cassette_Player_Box", pageCas.transform, spPanel, new Vector2(1f, 0.5f), new Vector2(0f, 0f), new Vector2(752f, 580f));
        TMP_Text cTitle = CreateTMP("Cas_Title", casViewBox.transform, "АУДІОРОЗШИФРОВКА", 24, ColGreen, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -66), new Vector2(-28, -24));
        cTitle.fontStyle = FontStyles.Bold;
        TMP_Text cBody = CreateTMP("Cas_Body", casViewBox.transform, "Оберіть касету зліва...", 20, ColTextMain, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(28, 28), new Vector2(-28, -80));
        pageCas.SetActive(false);

        // ==================== ВКЛАДКА 3: РОЗГОРНУТИЙ ЩОДЕННИК ЛІРИ (ЯК СПРАВЖНІЙ БЛОКНОТ!) ====================
        GameObject pageNot = new GameObject("Page_Notebook");
        pageNot.transform.SetParent(win.transform, false);
        RectTransform nRt = pageNot.AddComponent<RectTransform>();
        nRt.anchorMin = nRt.anchorMax = nRt.pivot = new Vector2(0.5f, 0.5f);
        nRt.anchoredPosition = new Vector2(0f, -36f);
        nRt.sizeDelta = new Vector2(1192f, 580f);
        Image nImg = pageNot.AddComponent<Image>();
        if (spNotebook != null)
        {
            nImg.sprite = spNotebook;
            nImg.color = Color.white;
        }
        else
        {
            nImg.color = new Color(0.84f, 0.80f, 0.72f, 1f);
        }

        // Ліва сторінка блокнота (X: від 45 до 565)
        GameObject leftCol = CreateStretchArea("Left_Page", pageNot.transform, new Vector2(56f, 75f), new Vector2(-625f, -26f));
        TMP_Text lDate = CreateTMP("L_Date", leftCol.transform, "ЗАПИС #00", 15, ColInkStamp, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -36), new Vector2(-10, -8));
        lDate.fontStyle = FontStyles.Bold;
        TMP_Text lTitle = CreateTMP("L_Title", leftCol.transform, "Пам'ятка самій собі", 24, ColInkTitle, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -76), new Vector2(-10, -38));
        lTitle.fontStyle = FontStyles.Bold;
        TMP_Text lBody = CreateTMP("L_Body", leftCol.transform, "Текст лівої сторінки...", 19, ColInkDark, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(24, 10), new Vector2(-10, -86));

        // Права сторінка блокнота (X: від 625 до 1136)
        GameObject rightCol = CreateStretchArea("Right_Page", pageNot.transform, new Vector2(625f, 75f), new Vector2(-56f, -26f));
        TMP_Text rDate = CreateTMP("R_Date", rightCol.transform, "ЗАПИС #01", 15, ColInkStamp, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -36), new Vector2(-10, -8));
        rDate.fontStyle = FontStyles.Bold;
        TMP_Text rTitle = CreateTMP("R_Title", rightCol.transform, "Властивості Білого Штилю", 24, ColInkTitle, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -76), new Vector2(-10, -38));
        rTitle.fontStyle = FontStyles.Bold;
        TMP_Text rBody = CreateTMP("R_Body", rightCol.transform, "Текст правої сторінки...", 19, ColInkDark, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(24, 10), new Vector2(-10, -86));

        // Кнопки гортання сторінок знизу блокнота
        Button prevBtn = CreateBtn("Prev_Page", pageNot.transform, spBtnNorm, spBtnAct, "← ПОПЕРЕДНЯ");
        RectTransform prevRt = prevBtn.GetComponent<RectTransform>();
        prevRt.anchorMin = prevRt.anchorMax = prevRt.pivot = new Vector2(0f, 0f);
        prevRt.anchoredPosition = new Vector2(44f, 18f); prevRt.sizeDelta = new Vector2(210f, 44f);

        Button nextBtn = CreateBtn("Next_Page", pageNot.transform, spBtnNorm, spBtnAct, "НАСТУПНА →");
        RectTransform nextRt = nextBtn.GetComponent<RectTransform>();
        nextRt.anchorMin = nextRt.anchorMax = nextRt.pivot = new Vector2(1f, 0f);
        nextRt.anchoredPosition = new Vector2(-44f, 18f); nextRt.sizeDelta = new Vector2(210f, 44f);

        TMP_Text nCounter = CreateTMP("Page_Counter", pageNot.transform, "СТОР. 1–2 / 2", 17, ColInkDark, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-140f, 18f), new Vector2(140f, 62f));
        nCounter.fontStyle = FontStyles.Bold;
        pageNot.SetActive(false);

        // Підключаємо все в WhiteStillFullMenuUI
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

        menuUI.leftPageDateText = lDate;
        menuUI.leftPageTitleText = lTitle;
        menuUI.leftPageBodyText = lBody;

        menuUI.rightPageDateText = rDate;
        menuUI.rightPageTitleText = rTitle;
        menuUI.rightPageBodyText = rBody;

        menuUI.notebookPageCounter = nCounter;
        menuUI.prevPageBtn = prevBtn;
        menuUI.nextPageBtn = nextBtn;

        Transform questP = FindDeepChild(canvasObj.transform, "QuestPanel");
        if (questP != null)
        {
            TMP_Text[] qTexts = questP.GetComponentsInChildren<TMP_Text>(true);
            if (qTexts.Length >= 1) menuUI.hudQuestHeaderText = qTexts[0];
            if (qTexts.Length >= 2) menuUI.hudQuestBodyText = qTexts[1];
        }

        EditorUtility.SetDirty(canvasObj);
        EditorUtility.SetDirty(persistentRoot);
        Debug.Log("Готово! Інвентар рознесено в 2 колонки без накладання, Щоденник оформлено як розгорнутий паперовий блокнот.");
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
            if (sliced) imp.spriteBorder = new Vector4(6, 6, 6, 6);
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject CreatePanelBox(string name, Transform parent, Sprite sp, Vector2 anchorPivot, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchorPivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        if (sp != null)
        {
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2.0f;
            img.color = Color.white;
        }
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
        if (norm != null)
        {
            img.sprite = norm;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2.0f;
            img.color = Color.white;
        }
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
