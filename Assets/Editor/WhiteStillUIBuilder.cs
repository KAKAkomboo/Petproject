using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class WhiteStillUIStyler
{
    static readonly Color ColSolidScreenBg = new Color(0.03f, 0.04f, 0.038f, 1.0f); // Єдиний 100% НЕПРОЗОРИЙ фон для Меню і Кодека
    static readonly Color ColPanelDark = new Color(0.055f, 0.070f, 0.066f, 0.98f);
    static readonly Color ColTextMain = new Color(0.90f, 0.92f, 0.90f, 1f);
    static readonly Color ColMGSGreen = new Color(0.37f, 0.88f, 0.53f, 1f);
    static readonly Color ColAmber = new Color(0.88f, 0.65f, 0.27f, 1f);
    static readonly Color ColRed = new Color(0.82f, 0.26f, 0.26f, 1f);
    static readonly Color ColPetrify = new Color(0.55f, 0.72f, 0.82f, 1f);

    [MenuItem("Tools/Rebuild WhiteStill UI (MGS Style)")]
    public static void RebuildAll()
    {
        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            Debug.LogError("Не знайдено 'Canvas' на сцені!");
            return;
        }

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        Sprite spPanel = PrepSprite("UI_Panel_9Slice", true);
        Sprite spBtnNorm = PrepSprite("UI_Button_Normal", true);
        Sprite spBtnAct = PrepSprite("UI_Button_Active", true);
        Sprite spBullet = PrepSprite("UI_Bullet_Icon", false);
        Sprite spCross = PrepSprite("UI_Crosshair", false);
        Sprite spMgsFrame = PrepSprite("UI_MGS_PortraitFrame", false);
        Sprite spMgsCenter = PrepSprite("UI_MGS_CenterDisplay", false);
        Sprite spArrowL = PrepSprite("UI_MGS_ArrowLeft", false);
        Sprite spArrowR = PrepSprite("UI_MGS_ArrowRight", false);

        Undo.RecordObject(canvasObj, "Fix All UI");

        // 1. ВИПРАВЛЯЄМО PROMPT TEXT (прибираємо вертикальний стовпчик тексту по центру екрана!)
        Transform promptT = FindDeepChild(canvasObj.transform, "PromptText");
        if (promptT != null)
        {
            RectTransform prt = promptT.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.anchoredPosition = new Vector2(0f, -55f);
            prt.sizeDelta = new Vector2(520f, 44f);

            TMP_Text pTxt = promptT.GetComponent<TMP_Text>();
            if (pTxt != null)
            {
                pTxt.alignment = TextAlignmentOptions.Center;
                pTxt.textWrappingMode = TextWrappingModes.Normal;
                pTxt.fontSize = 20;
                pTxt.color = ColAmber;
            }
        }

        // 2. СТИЛІЗУЄМО ВСІ КНОПКИ В ПРОЄКТІ (прибираємо білі прямокутники!)
        Button[] allBtns = canvasObj.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < allBtns.Length; i++)
        {
            StyleButtonClean(allBtns[i], spBtnNorm, spBtnAct);
        }

        // 3. ПЕРЕРОБЛЯЄМО MENU PANEL (100% непрозорий фон + рівний стовпчик кнопок по центру)
        Transform menuP = FindDeepChild(canvasObj.transform, "MenuPanel");
        if (menuP != null)
        {
            RectTransform mrt = menuP.GetComponent<RectTransform>();
            mrt.anchorMin = Vector2.zero;
            mrt.anchorMax = Vector2.one;
            mrt.offsetMin = Vector2.zero;
            mrt.offsetMax = Vector2.zero;

            Image mImg = menuP.GetComponent<Image>();
            if (mImg == null) mImg = menuP.gameObject.AddComponent<Image>();
            mImg.sprite = null; // Без розтягнутої рамки по краях всього екрана
            mImg.color = ColSolidScreenBg; // Єдиний 100% непрозорий темний фон

            // Шукаємо заголовок "МЕНЮ" і вирівнюємо його зверху по центру
            TMP_Text[] mTexts = menuP.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < mTexts.Length; i++)
            {
                if (mTexts[i].GetComponentInParent<Button>() != null) continue;
                RectTransform trt = mTexts[i].GetComponent<RectTransform>();
                trt.anchorMin = new Vector2(0.5f, 0.5f);
                trt.anchorMax = new Vector2(0.5f, 0.5f);
                trt.pivot = new Vector2(0.5f, 0.5f);
                trt.anchoredPosition = new Vector2(0f, 190f);
                trt.sizeDelta = new Vector2(500f, 60f);
                mTexts[i].alignment = TextAlignmentOptions.Center;
                mTexts[i].fontSize = 36;
                mTexts[i].fontStyle = FontStyles.Bold;
                mTexts[i].color = ColAmber;
            }

            // Вирівнюємо кнопки меню вертикальним стовпчиком рівно по центру екрана
            Button[] menuBtns = menuP.GetComponentsInChildren<Button>(true);
            float startY = 85f;
            float stepY = 68f;
            for (int b = 0; b < menuBtns.Length; b++)
            {
                RectTransform brt = menuBtns[b].GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(0.5f, 0.5f);
                brt.anchorMax = new Vector2(0.5f, 0.5f);
                brt.pivot = new Vector2(0.5f, 0.5f);
                brt.anchoredPosition = new Vector2(0f, startY - b * stepY);
                brt.sizeDelta = new Vector2(340f, 52f);
            }
        }

        // 4. STATUS PANEL, QUEST PANEL, AMMO PANEL (ігровий HUD)
        Transform statusP = FindDeepChild(canvasObj.transform, "StatusPanel");
        if (statusP != null)
        {
            RectTransform srt = statusP.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 1f);
            srt.anchorMax = new Vector2(0f, 1f);
            srt.pivot = new Vector2(0f, 1f);
            srt.anchoredPosition = new Vector2(24f, -24f);
            srt.sizeDelta = new Vector2(340f, 175f);
            ApplyPanelStyle(statusP.gameObject, spPanel);
        }

        Transform questP = FindDeepChild(canvasObj.transform, "QuestPanel");
        if (questP != null)
        {
            RectTransform qrt = questP.GetComponent<RectTransform>();
            qrt.anchorMin = new Vector2(1f, 1f);
            qrt.anchorMax = new Vector2(1f, 1f);
            qrt.pivot = new Vector2(1f, 1f);
            qrt.anchoredPosition = new Vector2(-24f, -24f);
            qrt.sizeDelta = new Vector2(400f, 115f);
            ApplyPanelStyle(questP.gameObject, spPanel);
        }

        Transform ammoP = FindDeepChild(canvasObj.transform, "AmmoPanel");
        if (ammoP != null)
        {
            RectTransform art = ammoP.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(1f, 0f);
            art.anchorMax = new Vector2(1f, 0f);
            art.pivot = new Vector2(1f, 0f);
            art.anchoredPosition = new Vector2(-24f, 28f);
            art.sizeDelta = new Vector2(220f, 84f);
            ApplyPanelStyle(ammoP.gameObject, spPanel);

            Image[] childImgs = ammoP.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < childImgs.Length; i++)
            {
                if (childImgs[i].gameObject == ammoP.gameObject) continue;
                if (spBullet != null)
                {
                    childImgs[i].sprite = spBullet;
                    childImgs[i].color = Color.white;
                    childImgs[i].preserveAspect = true;
                    childImgs[i].GetComponent<RectTransform>().sizeDelta = new Vector2(24f, 48f);
                }
            }
        }

        // 5. DIALOGUE PANEL ТА КНОПКИ ВИБОРУ В ДІАЛОЗІ
        Transform dlg = FindDeepChild(canvasObj.transform, "DialoguePanel");
        if (dlg != null)
        {
            RectTransform rt = dlg.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 32f);
            rt.sizeDelta = new Vector2(1100f, 210f);
            ApplyPanelStyle(dlg.gameObject, spPanel);

            DialogueLayoutFixer fixer = dlg.GetComponent<DialogueLayoutFixer>();
            if (fixer == null) fixer = dlg.gameObject.AddComponent<DialogueLayoutFixer>();
            fixer.buttonNormalSprite = spBtnNorm;
            fixer.buttonActiveSprite = spBtnAct;

            // Нормальні широкі кнопки вибору в правій частині діалогу або стовпчиком
            Button[] dlgBtns = dlg.GetComponentsInChildren<Button>(true);
            for (int b = 0; b < dlgBtns.Length; b++)
            {
                StyleButtonClean(dlgBtns[b], spBtnNorm, spBtnAct);
                RectTransform brt = dlgBtns[b].GetComponent<RectTransform>();
                if (brt.sizeDelta.x < 220f) brt.sizeDelta = new Vector2(320f, 42f);
                if (brt.sizeDelta.y < 38f) brt.sizeDelta = new Vector2(brt.sizeDelta.x, 42f);
            }
        }

        // 6. КОДЕК У СТИЛІ MGS1 (ПОРТРЕТИ ПО БОКАХ НЕ ПЕРЕКРИВАЮТЬСЯ З ЧАСТОТОЮ + НЕПРОЗОРИЙ ФОН)
        Transform oldCodec = canvasObj.transform.Find("CodecPanel");
        if (oldCodec != null) Undo.DestroyObjectImmediate(oldCodec.gameObject);

        GameObject codecPanel = new GameObject("CodecPanel");
        codecPanel.transform.SetParent(canvasObj.transform, false);
        RectTransform cRt = codecPanel.AddComponent<RectTransform>();
        cRt.anchorMin = Vector2.zero;
        cRt.anchorMax = Vector2.one;
        cRt.offsetMin = Vector2.zero;
        cRt.offsetMax = Vector2.zero;
        Image cBg = codecPanel.AddComponent<Image>();
        cBg.color = ColSolidScreenBg; // Той самий 100% непрозорий фон, що і в меню!

        // Ширший контейнер 1240px, щоб портрети, стрілки і дисплей частоти стояли вільно й не налізали один на одного
        GameObject topBlock = new GameObject("MGS_TopConsole");
        topBlock.transform.SetParent(codecPanel.transform, false);
        RectTransform topRt = topBlock.AddComponent<RectTransform>();
        topRt.anchorMin = topRt.anchorMax = topRt.pivot = new Vector2(0.5f, 0.5f);
        topRt.anchoredPosition = new Vector2(0f, 115f);
        topRt.sizeDelta = new Vector2(1240f, 320f);

        // Лівий портрет (Ліра) — крайній лівий слот (X = -460 від центру, ширина 230 -> від -575 до -345)
        GameObject pLeft = CreateRawImageBox("Portrait_Lira", topBlock.transform, spMgsFrame, new Vector2(0.5f, 0.5f), new Vector2(-460f, 0f), new Vector2(230f, 300f));
        GameObject pLeftInner = new GameObject("Art_Lira");
        pLeftInner.transform.SetParent(pLeft.transform, false);
        RectTransform pliRt = pLeftInner.AddComponent<RectTransform>();
        pliRt.anchorMin = Vector2.zero; pliRt.anchorMax = Vector2.one;
        pliRt.offsetMin = new Vector2(8, 8); pliRt.offsetMax = new Vector2(-8, -8);
        Image pliImg = pLeftInner.AddComponent<Image>();
        pliImg.color = new Color(0.18f, 0.48f, 0.28f, 0.30f);
        CreateTMP("Name_Lira", pLeft.transform, "ЛІРА", 18, ColMGSGreen, TextAlignmentOptions.Bottom, Vector2.zero, Vector2.one, new Vector2(0, 10), Vector2.zero);

        // Правий портрет (Артур) — крайній правий слот (X = +460 від центру, ширина 230 -> від +345 до +575)
        GameObject pRight = CreateRawImageBox("Portrait_Arthur", topBlock.transform, spMgsFrame, new Vector2(0.5f, 0.5f), new Vector2(460f, 0f), new Vector2(230f, 300f));
        GameObject pRightInner = new GameObject("Art_Arthur");
        pRightInner.transform.SetParent(pRight.transform, false);
        RectTransform priRt = pRightInner.AddComponent<RectTransform>();
        priRt.anchorMin = Vector2.zero; priRt.anchorMax = Vector2.one;
        priRt.offsetMin = new Vector2(8, 8); priRt.offsetMax = new Vector2(-8, -8);
        Image priImg = pRightInner.AddComponent<Image>();
        priImg.color = new Color(0.18f, 0.48f, 0.28f, 0.30f);
        CreateTMP("Name_Arthur", pRight.transform, "АРТУР", 18, ColMGSGreen, TextAlignmentOptions.Bottom, Vector2.zero, Vector2.one, new Vector2(0, 10), Vector2.zero);

        // Плашка PTT зверху по центру
        GameObject pttTag = CreateRawImageBox("PTT_Header", topBlock.transform, spPanel, new Vector2(0.5f, 0.5f), new Vector2(0f, 128f), new Vector2(220f, 34f));
        CreateTMP("PTT_Text", pttTag.transform, "P T T", 20, ColMGSGreen, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        // Центральний дисплей частоти (ширина 380 -> від -190 до +190, нічого не зачіпає!)
        GameObject centerDisp = CreateRawImageBox("MGS_FreqDisplay", topBlock.transform, spMgsCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(380f, 190f));
        TMP_Text freqVal = CreateTMP("Freq_Value", centerDisp.transform, "140.85", 54, ColMGSGreen, TextAlignmentOptions.BottomRight, Vector2.zero, Vector2.one, new Vector2(130f, 16f), new Vector2(-20f, -16f));
        freqVal.fontStyle = FontStyles.Bold;

        // Стрілочки перемикання хвилі (X = ±235, ширина 44 -> від ±213 до ±257, чітко між дисплеєм ±190 і портретами ±345!)
        CreateRawImageBox("Arrow_Left", topBlock.transform, spArrowL, new Vector2(0.5f, 0.5f), new Vector2(-240f, 0f), new Vector2(46f, 46f));
        CreateRawImageBox("Arrow_Right", topBlock.transform, spArrowR, new Vector2(0.5f, 0.5f), new Vector2(240f, 0f), new Vector2(46f, 46f));

        // Плашка MEMORY знизу по центру
        GameObject memTag = CreateRawImageBox("MEMORY_Footer", topBlock.transform, spPanel, new Vector2(0.5f, 0.5f), new Vector2(0f, -128f), new Vector2(220f, 34f));
        CreateTMP("MEMORY_Text", memTag.transform, "M E M O R Y", 18, ColMGSGreen, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        // Субтитри знизу
        GameObject subArea = new GameObject("MGS_SubtitlesArea");
        subArea.transform.SetParent(codecPanel.transform, false);
        RectTransform subRt = subArea.AddComponent<RectTransform>();
        subRt.anchorMin = subRt.anchorMax = subRt.pivot = new Vector2(0.5f, 0.5f);
        subRt.anchoredPosition = new Vector2(0f, -185f);
        subRt.sizeDelta = new Vector2(980f, 200f);

        TMP_Text cSpeaker = CreateTMP("Codec_Speaker", subArea.transform, "ЛІРА", 22, ColMGSGreen, TextAlignmentOptions.TopLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -34f), Vector2.zero);
        cSpeaker.fontStyle = FontStyles.Bold;

        TMP_Text cBody = CreateTMP("Codec_Body", subArea.transform, "Прийом. Натисни [C] щоб закрити канал.", 25, ColTextMain, TextAlignmentOptions.TopLeft, Vector2.zero, Vector2.one, new Vector2(0f, 0f), new Vector2(0f, -42f));

        codecPanel.SetActive(false);

        // Підключаємо CodecKeyHandler + посилання на HUD та MenuPanel для паузи і приховування HUD
        CodecKeyHandler codecHandler = canvasObj.GetComponent<CodecKeyHandler>();
        if (codecHandler == null) codecHandler = canvasObj.AddComponent<CodecKeyHandler>();
        codecHandler.codecPanel = codecPanel;
        codecHandler.menuPanel = menuP != null ? menuP.gameObject : null;
        codecHandler.hudElements = new List<GameObject>();
        if (statusP != null) codecHandler.hudElements.Add(statusP.gameObject);
        if (questP != null) codecHandler.hudElements.Add(questP.gameObject);
        if (ammoP != null) codecHandler.hudElements.Add(ammoP.gameObject);
        if (promptT != null) codecHandler.hudElements.Add(promptT.gameObject);

        codecHandler.frequencyText = freqVal;
        codecHandler.speakerText = cSpeaker;
        codecHandler.bodyText = cBody;

        codecHandler.act1Calls.Clear();
        codecHandler.act2Calls.Clear();
        codecHandler.act3Calls.Clear();

        foreach (string n in new[] { "Act1_Call_1", "Act1_Call_2", "Act1_Call_3" })
        {
            DialogueData d = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogues/" + n + ".asset");
            if (d != null) codecHandler.act1Calls.Add(d);
        }
        foreach (string n in new[] { "Act2_Call_1", "Act2_Call_2", "Act2_Call_3" })
        {
            DialogueData d = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogues/" + n + ".asset");
            if (d != null) codecHandler.act2Calls.Add(d);
        }
        DialogueData a3 = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogues/Act3_Radio.asset");
        if (a3 != null) codecHandler.act3Calls.Add(a3);
        codecHandler.secret14048 = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogues/Secret_140_48.asset");

        // Ставимо MenuPanel і CodecPanel в самий низ Canvas, щоб вони перекривали все інше, коли відкриті
        if (menuP != null) menuP.SetAsLastSibling();
        codecPanel.transform.SetAsLastSibling();

        EditorUtility.SetDirty(canvasObj);
        Debug.Log("Готово! Кнопки, Меню, Пауза, Кодек і HUD виправлено.");
    }

    static void StyleButtonClean(Button btn, Sprite spNorm, Sprite spAct)
    {
        if (btn == null) return;
        Image bImg = btn.GetComponent<Image>();
        if (bImg == null) bImg = btn.gameObject.AddComponent<Image>();

        if (spNorm != null)
        {
            bImg.sprite = spNorm;
            bImg.type = Image.Type.Sliced;
            bImg.pixelsPerUnitMultiplier = 2.5f;
            bImg.color = Color.white;

            if (spAct != null)
            {
                btn.transition = Selectable.Transition.SpriteSwap;
                SpriteState ss = btn.spriteState;
                ss.highlightedSprite = spAct;
                ss.pressedSprite = spAct;
                ss.selectedSprite = spAct;
                btn.spriteState = ss;
            }
        }
        else
        {
            bImg.color = new Color(0.08f, 0.11f, 0.10f, 1f);
        }

        TMP_Text bTxt = btn.GetComponentInChildren<TMP_Text>(true);
        if (bTxt != null)
        {
            bTxt.color = ColTextMain;
            bTxt.fontSize = 19;
            bTxt.fontStyle = FontStyles.Bold;
            bTxt.alignment = TextAlignmentOptions.Center;
            bTxt.textWrappingMode = TextWrappingModes.Normal;
        }
    }

    static Sprite PrepSprite(string spriteName, bool isSliced)
    {
        string[] guids = AssetDatabase.FindAssets(spriteName + " t:Texture2D");
        if (guids.Length == 0) return null;
        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            bool changed = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
            if (imp.filterMode != FilterMode.Point) { imp.filterMode = FilterMode.Point; changed = true; }
            if (imp.textureCompression != TextureImporterCompression.Uncompressed) { imp.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
            if (isSliced && imp.spriteBorder != new Vector4(8, 8, 8, 8)) { imp.spriteBorder = new Vector4(8, 8, 8, 8); changed = true; }
            if (changed) imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void ApplyPanelStyle(GameObject go, Sprite spPanel)
    {
        Image img = go.GetComponent<Image>();
        if (img == null) img = go.AddComponent<Image>();
        if (spPanel != null)
        {
            img.sprite = spPanel;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1.5f;
            img.color = Color.white;
        }
        else
        {
            img.color = ColPanelDark;
        }
    }

    static GameObject CreateRawImageBox(string name, Transform parent, Sprite sp, Vector2 anchorPivot, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchorPivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        if (sp != null)
        {
            img.sprite = sp;
            img.color = Color.white;
        }
        else
        {
            img.color = ColPanelDark;
        }
        return go;
    }

    static TMP_Text CreateTMP(string name, Transform parent, string text, float size, Color col, TextAlignmentOptions align, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = oMin;
        rt.offsetMax = oMax;
        TMP_Text tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = col;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    static Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            Transform res = FindDeepChild(child, name);
            if (res != null) return res;
        }
        return null;
    }
}