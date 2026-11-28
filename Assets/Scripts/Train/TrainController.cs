using UnityEngine;
using UnityEngine.Events;

public class TrainController : MonoBehaviour
{
    [Header("Рух")]
    public float maxSpeed = 20f;
    public float acceleration = 4f;
    public float deceleration = 6f;
    public bool throttleOn;

    [Header("Паливо")]
    public float maxFuel = 100f;
    public float fuel = 100f;
    public float fuelBurnRate = 2f;

    [Header("Тиск")]
    public float maxPressure = 100f;
    public float pressure;
    public float pressureRiseRate = 1.5f;
    public float spikeMin = 10f;
    public float spikeMax = 25f;
    public float spikeIntervalMin = 15f;
    public float spikeIntervalMax = 30f;
    public float ventAmount = 60f;
    public float restartPressure = 40f;
    [Range(0f, 1f)] public float warningLevel = 0.75f;

    [Header("Події")]
    public UnityEvent onFuelEmpty;
    public UnityEvent onOverpressure;

    [Header("UI (необов'язково)")]
    public SegmentedBar fuelBar;
    public SegmentedBar pressureBar;
    public GameObject pressureWarning;

    [Header("Звук (необов'язково)")]
    public AudioSource audioSource;
    public AudioClip ventClip;
    public AudioClip stallClip;

    public float CurrentSpeed { get; private set; }
    public float Speed01 { get { return CurrentSpeed / maxSpeed; } }
    public bool IsMoving { get { return CurrentSpeed > 0.1f; } }
    public bool IsStalled { get; private set; }
    public float Pressure01 { get { return pressure / maxPressure; } }

    private float spikeTimer;
    private bool fuelEmptyFired;

    void Start()
    {
        ResetSpikeTimer();
        UpdateUI();
    }

    void Update()
    {
        float targetSpeed = 0f;
        if (throttleOn && fuel > 0f && !IsStalled)
        {
            targetSpeed = maxSpeed;
        }

        float rate = (targetSpeed > CurrentSpeed) ? acceleration : deceleration;
        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, rate * Time.deltaTime);

        if (IsMoving)
        {
            UpdateFuel();
            UpdatePressure();
        }
        else
        {
            pressure = Mathf.Max(pressure - 2f * Time.deltaTime, 0f);
        }

        if (IsStalled && pressure <= restartPressure)
        {
            IsStalled = false;
        }

        UpdateUI();
    }


    void UpdateFuel()
    {
        fuel -= fuelBurnRate * Time.deltaTime;

        if (fuel <= 0f)
        {
            fuel = 0f;
            throttleOn = false;

            if (!fuelEmptyFired)
            {
                fuelEmptyFired = true;
                onFuelEmpty.Invoke();
            }
        }
    }

    public void AddFuel(float amount)
    {
        fuel = Mathf.Min(fuel + amount, maxFuel);
        if (fuel > 0f)
        {
            fuelEmptyFired = false;
        }
    }


    void UpdatePressure()
    {
        pressure += pressureRiseRate * Time.deltaTime;

        spikeTimer -= Time.deltaTime;
        if (spikeTimer <= 0f)
        {
            pressure += Random.Range(spikeMin, spikeMax);
            ResetSpikeTimer();
        }

        if (pressure >= maxPressure)
        {
            pressure = maxPressure;
            Stall();
        }
    }

    void ResetSpikeTimer()
    {
        spikeTimer = Random.Range(spikeIntervalMin, spikeIntervalMax);
    }

    void Stall()
    {
        IsStalled = true;
        throttleOn = false;
        PlaySound(stallClip);
        onOverpressure.Invoke();
    }

    public void VentPressure()
    {
        pressure = Mathf.Max(pressure - ventAmount, 0f);
        PlaySound(ventClip);
    }


    public bool ToggleThrottle()
    {
        if (throttleOn)
        {
            throttleOn = false;
            return true;
        }

        if (IsStalled || fuel <= 0f)
        {
            return false;
        }

        throttleOn = true;
        return true;
    }


    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void UpdateUI()
    {
        if (fuelBar != null)
        {
            fuelBar.SetValue(fuel / maxFuel);
        }
        if (pressureBar != null)
        {
            pressureBar.SetValue(Pressure01);
        }
        if (pressureWarning != null)
        {
            bool warn = Pressure01 >= warningLevel;
            if (pressureWarning.activeSelf != warn)
            {
                pressureWarning.SetActive(warn);
            }
        }
    }
}