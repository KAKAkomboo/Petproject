using UnityEngine;

public class PlayerPetrification : MonoBehaviour
{
    public float maxPetrification = 100f;
    public float currentPetrification;

    public float Normalized
    {
        get { return currentPetrification / maxPetrification; }
    }

    public bool IsFullyPetrified
    {
        get { return currentPetrification >= maxPetrification; }
    }

    public void AddPetrification(float amount)
    {
        currentPetrification = Mathf.Min(currentPetrification + amount, maxPetrification);

        if (IsFullyPetrified)
        {
            Debug.Log("Гравець повністю закам'янів");   // додати поразку
        }
    }

    public void RemovePetrification(float amount)
    {
        currentPetrification = Mathf.Max(currentPetrification - amount, 0f);
    }
}