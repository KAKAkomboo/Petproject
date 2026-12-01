using UnityEngine;

public class PlayerPetrification : MonoBehaviour
{
    public float maxPetrification = 100f;
    public float currentPetrification;

    [Header("Спад")]
    public float decayRate = 4f;
    public float decayDelay = 3f;

    [Header("Застигання на 100%")]
    public float freezeDuration = 3f;
    public float valueAfterFreeze = 40f;

    public float Normalized
    {
        get { return currentPetrification / maxPetrification; }
    }

    public bool IsFrozen { get; private set; }

    // 1 = без сповільнення, 0.3 = на повному закам'янінні
    public float SpeedMultiplier
    {
        get { return IsFrozen ? 0f : Mathf.Lerp(1f, 0.3f, Normalized); }
    }

    private float decayTimer;
    private float freezeTimer;

    void Update()
    {
        if (IsFrozen)
        {
            freezeTimer -= Time.deltaTime;
            if (freezeTimer <= 0f)
            {
                IsFrozen = false;
                currentPetrification = valueAfterFreeze;
            }
            return;
        }

        if (decayTimer > 0f)
        {
            decayTimer -= Time.deltaTime;
        }
        else if (currentPetrification > 0f)
        {
            currentPetrification = Mathf.Max(currentPetrification - decayRate * Time.deltaTime, 0f);
        }
    }

    public void AddPetrification(float amount)
    {
        if (IsFrozen)
        {
            return;
        }

        currentPetrification = Mathf.Min(currentPetrification + amount, maxPetrification);
        decayTimer = decayDelay;

        if (currentPetrification >= maxPetrification)
        {
            IsFrozen = true;
            freezeTimer = freezeDuration;
        }
    }

    public void RemovePetrification(float amount)
    {
        currentPetrification = Mathf.Max(currentPetrification - amount, 0f);
    }
}