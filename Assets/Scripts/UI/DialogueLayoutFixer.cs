using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueLayoutFixer : MonoBehaviour
{
    public Sprite buttonNormalSprite;
    public Sprite buttonActiveSprite;

    static readonly Color ColBtnDark = new Color(0.065f, 0.085f, 0.080f, 0.98f);
    static readonly Color ColBtnHover = new Color(0.12f, 0.28f, 0.20f, 1.0f);
    static readonly Color ColBtnPressed = new Color(0.08f, 0.20f, 0.14f, 1.0f);
    static readonly Color ColTextBright = new Color(0.92f, 0.94f, 0.92f, 1.0f);

    void LateUpdate()
    {
        // 1. Вирівнюємо головний текст репліки та ім'я мовця всередині DialoguePanel
        TMP_Text[] allTexts = GetComponentsInChildren<TMP_Text>(false);
        for (int i = 0; i < allTexts.Length; i++)
        {
            if (allTexts[i].GetComponentInParent<Button>() != null) continue;

            RectTransform trt = allTexts[i].GetComponent<RectTransform>();
            string n = allTexts[i].gameObject.name.ToLower();
            allTexts[i].textWrappingMode = TextWrappingModes.Normal;
            allTexts[i].overflowMode = TextOverflowModes.Overflow;

            if (n.Contains("speaker") || n.Contains("name") || n.Contains("title"))
            {
                trt.anchorMin = new Vector2(0f, 1f);
                trt.anchorMax = new Vector2(1f, 1f);
                trt.pivot = new Vector2(0.5f, 1f);
                trt.offsetMin = new Vector2(28f, -44f);
                trt.offsetMax = new Vector2(-28f, -14f);
                allTexts[i].alignment = TextAlignmentOptions.Left;
            }
            else
            {
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.pivot = new Vector2(0.5f, 0.5f);
                trt.offsetMin = new Vector2(28f, 18f);
                trt.offsetMax = new Vector2(-28f, -50f);
                allTexts[i].alignment = TextAlignmentOptions.TopLeft;
            }
        }

        // 2. Фіксимо всі кнопки вибору в діалозі (темний фон + контрастний текст)
        Button[] choiceButtons = GetComponentsInChildren<Button>(false);
        if (choiceButtons.Length == 0) return;

        HorizontalOrVerticalLayoutGroup lg = choiceButtons[0].transform.parent.GetComponent<HorizontalOrVerticalLayoutGroup>();
        if (lg != null)
        {
            lg.childControlWidth = false;
            lg.childControlHeight = false;
            lg.childForceExpandWidth = false;
            lg.childForceExpandHeight = false;
            lg.spacing = 10f;
            lg.childAlignment = TextAnchor.MiddleCenter;
        }

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            Button btn = choiceButtons[i];
            RectTransform brt = btn.GetComponent<RectTransform>();
            brt.sizeDelta = new Vector2(880f, 44f);

            if (lg == null)
            {
                brt.anchorMin = new Vector2(0.5f, 1f);
                brt.anchorMax = new Vector2(0.5f, 1f);
                brt.pivot = new Vector2(0.5f, 0f);
                brt.anchoredPosition = new Vector2(0f, 14f + i * 52f);
            }

            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                if (buttonNormalSprite != null)
                {
                    img.sprite = buttonNormalSprite;
                    img.type = Image.Type.Sliced;
                    img.pixelsPerUnitMultiplier = 2.5f;
                    img.color = Color.white;

                    if (buttonActiveSprite != null)
                    {
                        btn.transition = Selectable.Transition.SpriteSwap;
                        SpriteState ss = btn.spriteState;
                        ss.highlightedSprite = buttonActiveSprite;
                        ss.pressedSprite = buttonActiveSprite;
                        ss.selectedSprite = buttonActiveSprite;
                        btn.spriteState = ss;
                    }
                }
                else
                {
                    // Гарантований темний фон, якщо спрайт не підтягнувся
                    img.color = Color.white;
                    btn.transition = Selectable.Transition.ColorTint;
                    ColorBlock cb = btn.colors;
                    cb.normalColor = ColBtnDark;
                    cb.highlightedColor = ColBtnHover;
                    cb.pressedColor = ColBtnPressed;
                    cb.selectedColor = ColBtnHover;
                    cb.colorMultiplier = 1f;
                    btn.colors = cb;
                }
            }

            TMP_Text bTxt = btn.GetComponentInChildren<TMP_Text>(true);
            if (bTxt != null)
            {
                RectTransform tRect = bTxt.GetComponent<RectTransform>();
                tRect.anchorMin = Vector2.zero;
                tRect.anchorMax = Vector2.one;
                tRect.offsetMin = new Vector2(18f, 4f);
                tRect.offsetMax = new Vector2(-18f, -4f);

                bTxt.textWrappingMode = TextWrappingModes.Normal;
                bTxt.alignment = TextAlignmentOptions.Center;
                bTxt.fontSize = 19;
                bTxt.fontStyle = FontStyles.Bold;
                bTxt.color = ColTextBright;
            }
        }
    }
}