using UnityEngine;
using TMPro;

public class TrainControlPanel : MonoBehaviour, IInteractable
{
    public TrainController train;
    public PlayerController player;
    public GameObject panel;
    public TMP_Text throttleButtonText;

    private bool isOpen;

    void Start()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    public string GetPrompt()
    {
        return "Відкрити пульт керування";
    }

    public void Interact()
    {
        Open();
    }

    void Update()
    {
        if (!isOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        if (throttleButtonText != null)
        {
            throttleButtonText.text = train.throttleOn ? "ЗУПИНИТИ" : "РУШИТИ";
        }
    }

    void Open()
    {
        isOpen = true;
        panel.SetActive(true);
        player.SetInputEnabled(false);
    }

    public void Close()
    {
        isOpen = false;
        panel.SetActive(false);
        player.SetInputEnabled(true);
    }

    public void OnThrottleClicked()
    {
        train.ToggleThrottle();
    }

    public void OnVentClicked()
    {
        train.VentPressure();
    }
}