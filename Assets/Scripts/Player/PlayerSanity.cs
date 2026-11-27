using UnityEngine;

public class PlayerSanity : MonoBehaviour
{
    public float maxSanity = 100f;
    public float currentSanity;

    public float Normalized
    {
        get { return currentSanity / maxSanity; }
    }

    void Awake()
    {
        currentSanity = maxSanity;
    }

    public void LoseSanity(float amount)
    {
        currentSanity = Mathf.Max(currentSanity - amount, 0f);
    }

    public void RestoreSanity(float amount)
    {
        currentSanity = Mathf.Min(currentSanity + amount, maxSanity);
    }
}