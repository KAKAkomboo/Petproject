using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuEntryButton : MonoBehaviour
{
    public Button button;
    public TMP_Text label;
    public Image icon;

    private UnifiedMenuUI menu;
    private ItemData item;

    public void Setup(UnifiedMenuUI owner, ItemData data)
    {
        menu = owner;
        item = data;
        label.text = data.itemName;

        if (icon != null)
        {
            icon.enabled = (data.icon != null);
            icon.sprite = data.icon;
        }

        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        menu.OnEntryClicked(item);
    }
}