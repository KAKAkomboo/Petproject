using UnityEngine;

public class SilentHillAtmosphere : MonoBehaviour
{
    [Header("1. Туман та освітлення світу (Silent Hill)")]
    public Color fogColor = new Color(0.62f, 0.65f, 0.68f, 1f);
    public Color ambientSkyColor = new Color(0.28f, 0.30f, 0.33f, 1f);
    public Color ambientGroundColor = new Color(0.10f, 0.11f, 0.12f, 1f);
    public float fogStart = 4f;
    public float fogEnd = 24f;

    [Header("2. Кишеньковий ліхтарик гравця (прив'язаний до камери)")]
    public Light playerFlashlight;
    public KeyCode toggleKey = KeyCode.F;
    public float flashlightRange = 22f;
    public float flashlightAngle = 48f;
    public Color flashlightColor = new Color(1f, 0.93f, 0.80f, 1f);
    public float flashlightIntensity = 2.6f;

    [Header("3. Мерехтливі лампи на станціях (опціонально)")]
    public Light[] flickeringLamps;
    public float minLampIntensity = 0.2f;
    public float maxLampIntensity = 1.6f;

    private bool isFlashlightOn = true;

    void Start()
    {
        SetupWorldLighting();
        SetupFlashlight();
    }

    void OnValidate()
    {
        SetupWorldLighting();
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey) && playerFlashlight != null)
        {
            isFlashlightOn = !isFlashlightOn;
            playerFlashlight.enabled = isFlashlightOn;
        }

        if (flickeringLamps != null)
        {
            for (int i = 0; i < flickeringLamps.Length; i++)
            {
                if (flickeringLamps[i] != null)
                {
                    float noise = Mathf.PerlinNoise(Time.time * 7.5f, i * 13.7f);
                    if (noise < 0.22f)
                    {
                        flickeringLamps[i].intensity = minLampIntensity;
                    }
                    else
                    {
                        flickeringLamps[i].intensity = Mathf.Lerp(minLampIntensity, maxLampIntensity, noise);
                    }
                }
            }
        }
    }

    public void SetupWorldLighting()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = ambientSkyColor;
        RenderSettings.ambientEquatorColor = fogColor * 0.55f;
        RenderSettings.ambientGroundColor = ambientGroundColor;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = fogColor;
            cam.farClipPlane = fogEnd + 3f;
        }
    }

    void SetupFlashlight()
    {
        if (playerFlashlight == null)
        {
            return;
        }

        playerFlashlight.type = LightType.Spot;
        playerFlashlight.range = flashlightRange;
        playerFlashlight.spotAngle = flashlightAngle;
        playerFlashlight.innerSpotAngle = flashlightAngle * 0.55f;
        playerFlashlight.color = flashlightColor;
        playerFlashlight.intensity = flashlightIntensity;
        playerFlashlight.shadows = LightShadows.Hard;
    }
}
