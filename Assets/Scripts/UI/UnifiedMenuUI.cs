using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnifiedMenuUI : MonoBehaviour
{
    [Header("Посилання")]
    public PlayerController player;
    public InventoryManager inventory;
    public GameObject menuPanel;

    [Header("Вкладки")]
    public GameObject inventoryTab;
    public GameObject cassettesTab;
    public GameObject notebookTab;
    public Button notebookButton;

    [Header("Списки")]
    public Transform inventoryList;
    public Transform cassetteList;
    public Transform notebookList;
    public MenuEntryButton entryPrefab;

    [Header("Опис")]
    public TMP_Text descriptionText;
    public AudioSource cassettePlayer;

    public bool IsOpen { get; private set; }

    private float previousTimeScale = 1f;

    void Start()
    {
        menuPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.JoystickButton7))
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                TryOpen();
            }
        }
    }

    void TryOpen()
    {
        if (!player.inputEnabled)
        {
            return;
        }

        IsOpen = true;
        menuPanel.SetActive(true);
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        player.SetInputEnabled(false);

        if (notebookButton != null)
        {
            notebookButton.interactable = inventory.notebookUnlocked;
        }

        ShowInventoryTab();
    }

    public void Close()
    {
        IsOpen = false;
        menuPanel.SetActive(false);
        Time.timeScale = previousTimeScale;
        player.SetInputEnabled(true);

        if (cassettePlayer != null)
        {
            cassettePlayer.Stop();
        }
    }


    public void ShowInventoryTab()
    {
        SwitchTab(inventoryTab);
        Fill(inventoryList, ItemType.Gift, ItemType.Key);
        descriptionText.text = "";
    }

    public void ShowCassettesTab()
    {
        SwitchTab(cassettesTab);
        Fill(cassetteList, ItemType.Cassette, ItemType.Cassette);
        descriptionText.text = "";
    }

    public void ShowNotebookTab()
    {
        if (!inventory.notebookUnlocked)
        {
            return;
        }
        SwitchTab(notebookTab);
        Fill(notebookList, ItemType.Photo, ItemType.Note);
        descriptionText.text = "";
    }

    void SwitchTab(GameObject active)
    {
        inventoryTab.SetActive(active == inventoryTab);
        cassettesTab.SetActive(active == cassettesTab);
        notebookTab.SetActive(active == notebookTab);
    }

    void Fill(Transform list, ItemType from, ItemType to)
    {
        for (int i = list.childCount - 1; i >= 0; i--)
        {
            Destroy(list.GetChild(i).gameObject);
        }

        for (int i = 0; i < inventory.items.Count; i++)
        {
            ItemData item = inventory.items[i];
            if (!Matches(item.type, from, to))
            {
                continue;
            }

            MenuEntryButton entry = Instantiate(entryPrefab, list);
            entry.Setup(this, item);
        }
    }

    bool Matches(ItemType type, ItemType from, ItemType to)
    {
        if (from == ItemType.Gift && to == ItemType.Key)
        {
            return type == ItemType.Gift || type == ItemType.Key;
        }
        if (from == ItemType.Photo && to == ItemType.Note)
        {
            return type == ItemType.Photo || type == ItemType.Note;
        }
        return type == from;
    }

    public void OnEntryClicked(ItemData item)
    {
        if (item.type == ItemType.Cassette)
        {
            descriptionText.text = item.memoryText;

            if (cassettePlayer != null && item.cassetteAudio != null)
            {
                cassettePlayer.Stop();
                cassettePlayer.clip = item.cassetteAudio;
                cassettePlayer.Play();
            }
        }
        else if (item.type == ItemType.Photo || item.type == ItemType.Note)
        {
            descriptionText.text = item.description + "\n\n" + item.memoryText;
        }
        else
        {
            descriptionText.text = item.description;
        }
    }
}