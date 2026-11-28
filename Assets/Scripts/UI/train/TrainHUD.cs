using UnityEngine;
using TMPro;

public class TrainHUD : MonoBehaviour
{
    public TrainController train;
    public TMP_Text speedText;
    public TMP_Text statusText;

    void Update()
    {
        if (train == null)
        {
            return;
        }

        if (speedText != null)
        {
            speedText.text = "ШВИДКІСТЬ: " + Mathf.RoundToInt(train.CurrentSpeed * 3.6f) + " км/г";
        }

        if (statusText != null)
        {
            statusText.text = GetStatus();
        }
    }

    string GetStatus()
    {
        if (train.IsStalled)
        {
            return "ДВИГУН ЗАГЛОХ";
        }
        if (train.fuel <= 0f)
        {
            return "НЕМАЄ ПАЛИВА";
        }
        if (train.throttleOn)
        {
            return "ЇДЕМО";
        }
        if (train.IsMoving)
        {
            return "ГАЛЬМУВАННЯ";
        }
        return "ПОЇЗД СТОЇТЬ";
    }
}