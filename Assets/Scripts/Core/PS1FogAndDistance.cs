using UnityEngine;

// Повісь цей скрипт на порожній об'єкт на сцені (наприклад, FogManager) або на Main Camera.
// Він автоматично вмикає легкий туман та обрізає дальність промальовки (як у Silent Hill на PS1),
// щоб локацію не було видно повністю і краї карти ховалися в димці.
public class PS1FogAndDistance : MonoBehaviour
{
    [Header("Налаштування туману (Білий Штиль)")]
    [Tooltip("Колір туману та неба за межами видимості")]
    public Color fogColor = new Color(0.68f, 0.71f, 0.74f, 1f);

    [Tooltip("Дистанція (в метрах), на якій туман починає згущуватися")]
    public float fogStartDistance = 8f;

    [Tooltip("Дистанція (в метрах), де все повністю зникає в тумані")]
    public float fogEndDistance = 28f;

    [Header("Прогрузка / Дальність камери")]
    [Tooltip("Додатковий запас метрів за туманом, де камера обрізає 3D-об'єкти")]
    public float extraClipBuffer = 4f;

    void Start()
    {
        ApplyAtmosphere();
    }

    // Оновлює параметри прямо в редакторі, коли ти крутиш повзунки в Inspector
    void OnValidate()
    {
        ApplyAtmosphere();
    }

    public void ApplyAtmosphere()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogStartDistance = fogStartDistance;
        RenderSettings.fogEndDistance = fogEndDistance;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = fogColor;
            cam.farClipPlane = fogEndDistance + extraClipBuffer;
        }
    }
}
