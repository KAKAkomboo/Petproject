using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WhiteStillFullMenuUI : MonoBehaviour
{
    [Header("Вкладки меню")]
    public GameObject pageInventory;
    public GameObject pageCassettes;
    public GameObject pageNotebook;

    public Button tabBtnInventory;
    public Button tabBtnCassettes;
    public Button tabBtnNotebook;
    public Button closeMenuBtn;

    public Sprite spriteBtnNormal;
    public Sprite spriteBtnActive;
    public Sprite spriteSlot;

    [Header("Інвентар (Слоти та опис)")]
    public Transform inventoryGridParent;
    public TMP_Text invItemTitle;
    public TMP_Text invItemDesc;
    public Button useItemBtn;
    public TMP_Text useItemBtnText;

    [Header("Аудіокасети (Список та плеєр)")]
    public Transform cassettesListParent;
    public TMP_Text cassetteTitleText;
    public TMP_Text cassetteTranscriptText;
    public AudioSource cassettePlayerSource;

    [Header("Щоденник Ліри (Сторінки)")]
    public TMP_Text notebookHeaderText;
    public TMP_Text notebookTitleText;
    public TMP_Text notebookBodyText;
    public TMP_Text notebookPageCounter;
    public Button prevPageBtn;
    public Button nextPageBtn;

    [Header("Зв'язок із Таск-Трекером на HUD")]
    public TMP_Text hudQuestHeaderText;
    public TMP_Text hudQuestBodyText;

    private string selectedItemId = "";
    private int currentNotebookIndex = 0;

    void Start()
    {
        if (tabBtnInventory != null) tabBtnInventory.onClick.AddListener(() => OpenTab(0));
        if (tabBtnCassettes != null) tabBtnCassettes.onClick.AddListener(() => OpenTab(1));
        if (tabBtnNotebook != null) tabBtnNotebook.onClick.AddListener(() => OpenTab(2));
        if (closeMenuBtn != null) closeMenuBtn.onClick.AddListener(() => gameObject.SetActive(false));

        if (useItemBtn != null) useItemBtn.onClick.AddListener(OnUseSelectedItem);
        if (prevPageBtn != null) prevPageBtn.onClick.AddListener(() => ChangeNotebookPage(-1));
        if (nextPageBtn != null) nextPageBtn.onClick.AddListener(() => ChangeNotebookPage(1));

        if (WhiteStillGameData.Instance != null)
        {
            WhiteStillGameData.Instance.OnDataChanged += RefreshAll;
        }
        RefreshAll();
    }

    void OnEnable()
    {
        OpenTab(0);
        RefreshAll();
    }

    void Update()
    {
        // Постійно синхронізуємо текст завдання на HUD, щоб воно ніколи не застрягало
        if (WhiteStillGameData.Instance != null)
        {
            if (hudQuestHeaderText != null) hudQuestHeaderText.text = WhiteStillGameData.Instance.currentQuestTitle;
            if (hudQuestBodyText != null) hudQuestBodyText.text = WhiteStillGameData.Instance.currentQuestDesc;
        }
    }

    public void OpenTab(int index)
    {
        if (pageInventory != null) pageInventory.SetActive(index == 0);
        if (pageCassettes != null) pageCassettes.SetActive(index == 1);
        if (pageNotebook != null) pageNotebook.SetActive(index == 2);

        UpdateTabButtonLook(tabBtnInventory, index == 0);
        UpdateTabButtonLook(tabBtnCassettes, index == 1);
        UpdateTabButtonLook(tabBtnNotebook, index == 2);

        RefreshAll();
    }

    void UpdateTabButtonLook(Button btn, bool active)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        if (img != null && spriteBtnNormal != null && spriteBtnActive != null)
        {
            img.sprite = active ? spriteBtnActive : spriteBtnNormal;
        }
    }

    public void RefreshAll()
    {
        var db = WhiteStillGameData.Instance;
        if (db == null) return;

        RefreshInventory(db);
        RefreshCassettes(db);
        RefreshNotebook(db);
    }

    void RefreshInventory(WhiteStillGameData db)
    {
        if (inventoryGridParent == null) return;

        foreach (Transform child in inventoryGridParent)
            Destroy(child.gameObject);

        for (int s = 0; s < 12; s++)
        {
            GameObject slotObj = new GameObject("Slot_" + s);
            slotObj.transform.SetParent(inventoryGridParent, false);
            Image bg = slotObj.AddComponent<Image>();
            if (spriteSlot != null) bg.sprite = spriteSlot;
            bg.color = Color.white;

            if (s < db.items.Count)
            {
                InventoryEntry item = db.items[s];
                Button btn = slotObj.AddComponent<Button>();
                string capturedId = item.id;
                btn.onClick.AddListener(() => SelectInventoryItem(capturedId));

                // Іконка предмета
                GameObject iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(slotObj.transform, false);
                RectTransform irt = iconObj.AddComponent<RectTransform>();
                irt.anchorMin = Vector2.zero; irt.anchorMax = Vector2.one;
                irt.offsetMin = new Vector2(14, 14); irt.offsetMax = new Vector2(-14, -14);
                Image iImg = iconObj.AddComponent<Image>();
                if (item.icon != null)
                {
                    iImg.sprite = item.icon;
                    iImg.preserveAspect = true;
                }
                else
                {
                    iImg.color = new Color(0.35f, 0.75f, 0.50f, 0.8f);
                }

                // Кількість (якщо > 1)
                if (item.count > 1)
                {
                    GameObject cntObj = new GameObject("Count");
                    cntObj.transform.SetParent(slotObj.transform, false);
                    RectTransform crt = cntObj.AddComponent<RectTransform>();
                    crt.anchorMin = Vector2.zero; crt.anchorMax = Vector2.one;
                    crt.offsetMin = new Vector2(4, 4); crt.offsetMax = new Vector2(-8, -4);
                    TMP_Text cTxt = cntObj.AddComponent<TextMeshProUGUI>();
                    cTxt.text = "x" + item.count;
                    cTxt.fontSize = 16;
                    cTxt.fontStyle = FontStyles.Bold;
                    cTxt.alignment = TextAlignmentOptions.BottomRight;
                    cTxt.color = new Color(0.95f, 0.85f, 0.45f, 1f);
                }
            }
        }

        if (db.items.Count > 0)
        {
            if (string.IsNullOrEmpty(selectedItemId)) selectedItemId = db.items[0].id;
            SelectInventoryItem(selectedItemId);
        }
        else
        {
            if (invItemTitle != null) invItemTitle.text = "ІНВЕНТАР ПОРОЖНІЙ";
            if (invItemDesc != null) invItemDesc.text = "Досліджуйте станції, щоб знайти спорядження та медикаменти.";
            if (useItemBtn != null) useItemBtn.gameObject.SetActive(false);
        }
    }

    void SelectInventoryItem(string id)
    {
        var db = WhiteStillGameData.Instance;
        if (db == null) return;

        selectedItemId = id;
        for (int i = 0; i < db.items.Count; i++)
        {
            if (db.items[i].id == id)
            {
                if (invItemTitle != null) invItemTitle.text = db.items[i].itemName.ToUpper();
                if (invItemDesc != null) invItemDesc.text = db.items[i].description;
                if (useItemBtn != null)
                {
                    useItemBtn.gameObject.SetActive(db.items[i].isConsumable);
                    if (useItemBtnText != null)
                        useItemBtnText.text = "[ ВИКОРИСТАТИ (+" + db.items[i].healAmount + " HP) ]";
                }
                return;
            }
        }
    }

    void OnUseSelectedItem()
    {
        if (WhiteStillGameData.Instance != null && !string.IsNullOrEmpty(selectedItemId))
        {
            WhiteStillGameData.Instance.UseItem(selectedItemId);
        }
    }

    void RefreshCassettes(WhiteStillGameData db)
    {
        if (cassettesListParent == null) return;

        foreach (Transform child in cassettesListParent)
            Destroy(child.gameObject);

        if (db.cassettes.Count == 0)
        {
            if (cassetteTitleText != null) cassetteTitleText.text = "КАСЕТИ НЕ ЗНАЙДЕНО";
            if (cassetteTranscriptText != null) cassetteTranscriptText.text = "Шукайте магнітні касети на столах диспетчерських та у вагонах. Вони розкривають події до катастрофи.";
            return;
        }

        for (int i = 0; i < db.cassettes.Count; i++)
        {
            CassetteEntry cas = db.cassettes[i];
            GameObject btnObj = new GameObject("CasBtn_" + i);
            btnObj.transform.SetParent(cassettesListParent, false);
            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(360f, 48f);

            Image img = btnObj.AddComponent<Image>();
            if (spriteBtnNormal != null)
            {
                img.sprite = spriteBtnNormal;
                img.type = Image.Type.Sliced;
            }
            else img.color = new Color(0.08f, 0.12f, 0.10f, 1f);

            Button btn = btnObj.AddComponent<Button>();
            int idx = i;
            btn.onClick.AddListener(() => PlayCassette(idx));

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform trt = txtObj.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(16, 4); trt.offsetMax = new Vector2(-12, -4);
            TMP_Text t = txtObj.AddComponent<TextMeshProUGUI>();
            t.text = "▶ " + cas.title;
            t.fontSize = 18;
            t.alignment = TextAlignmentOptions.Left;
            t.color = new Color(0.90f, 0.92f, 0.90f, 1f);
        }

        PlayCassette(0);
    }

    void PlayCassette(int idx)
    {
        var db = WhiteStillGameData.Instance;
        if (db == null || idx < 0 || idx >= db.cassettes.Count) return;

        CassetteEntry cas = db.cassettes[idx];
        if (cassetteTitleText != null) cassetteTitleText.text = cas.title.ToUpper();
        if (cassetteTranscriptText != null) cassetteTranscriptText.text = cas.transcript;

        if (cassettePlayerSource != null && cas.voiceClip != null)
        {
            cassettePlayerSource.Stop();
            cassettePlayerSource.clip = cas.voiceClip;
            cassettePlayerSource.Play();
        }
    }

    void RefreshNotebook(WhiteStillGameData db)
    {
        if (db.notebookPages.Count == 0) return;
        currentNotebookIndex = Mathf.Clamp(currentNotebookIndex, 0, db.notebookPages.Count - 1);
        NotebookPage page = db.notebookPages[currentNotebookIndex];

        if (notebookHeaderText != null) notebookHeaderText.text = page.dateAndStation;
        if (notebookTitleText != null) notebookTitleText.text = page.title.ToUpper();
        if (notebookBodyText != null) notebookBodyText.text = page.content;
        if (notebookPageCounter != null) notebookPageCounter.text = "СТОРІНКА " + (currentNotebookIndex + 1) + " / " + db.notebookPages.Count;
    }

    void ChangeNotebookPage(int delta)
    {
        var db = WhiteStillGameData.Instance;
        if (db == null || db.notebookPages.Count == 0) return;
        currentNotebookIndex = (currentNotebookIndex + delta + db.notebookPages.Count) % db.notebookPages.Count;
        RefreshNotebook(db);
    }
}
