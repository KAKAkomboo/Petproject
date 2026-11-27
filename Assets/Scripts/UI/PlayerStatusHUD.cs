using UnityEngine;
using TMPro;

public class PlayerStatusHUD : MonoBehaviour
{
    [Header("Дані гравця")]
    public PlayerHealth health;
    public PlayerController controller;
    public PlayerPetrification petrification;

    [Header("Смуги")]
    public SegmentedBar healthBar;
    public SegmentedBar staminaBar;
    public SegmentedBar petrificationBar;

    [Header("Інше")]
    public GameObject petrificationGroup;
    public TMP_Text statusText;

    void Update()
    {
        if (health != null && healthBar != null)
        {
            healthBar.SetValue(health.Normalized);
        }

        if (controller != null && staminaBar != null)
        {
            staminaBar.SetValue(controller.CurrentStamina / controller.maxStamina);
        }

        if (petrification != null)
        {
            if (petrificationBar != null)
            {
                petrificationBar.SetValue(petrification.Normalized);
            }
            if (petrificationGroup != null)
            {
                petrificationGroup.SetActive(petrification.currentPetrification > 0f);
            }
        }

        UpdateStatusText();
    }

    void UpdateStatusText()
    {
        if (statusText == null || health == null)
        {
            return;
        }

        string text = "Норма";

        if (health.IsDead)
        {
            text = "Мертвий";
        }
        else if (petrification != null && petrification.Normalized >= 0.5f)
        {
            text = "Закам'яніння";
        }
        else if (health.Normalized <= 0.25f)
        {
            text = "Критичний стан";
        }
        else if (health.Normalized <= 0.6f)
        {
            text = "Поранений";
        }

        if (statusText.text != text)
        {
            statusText.text = text;
        }
    }
}