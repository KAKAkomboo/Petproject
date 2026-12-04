using UnityEngine;

// Повісь на об'єкт важеля / пульта стрілочного переводу на Станції 2 («Розвилка»).
// Коли гравець підходить і тисне E — важіль перемикається, змінює колір семафора з червоного на зелений,
// повертає стрілку рейки (якщо призначено) і зараховує прогрес завдання зі звуком!
public class RailwaySwitchController : MonoBehaviour
{
    [Header("Налаштування стрілочного переводу")]
    public string switchName = "Стрілочний перевід №1";
    public float interactDistance = 3.2f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Візуал (опціонально)")]
    public Transform leverHandle;           // Ручка важеля, яка нахилиться при перемиканні
    public Vector3 activatedRotation = new Vector3(45f, 0f, 0f);
    public Light semaphoreLight;            // Лампа семафора (червоний -> зелений)
    public Transform railwayTrackPivot;     // Рейка-стрілка, яка повернеться на гірську гілку
    public float trackTurnAngle = 15f;

    [Header("Звук скреготу металу")]
    public AudioClip switchClankSound;

    private bool isActivated = false;
    private Transform playerCam;

    void Start()
    {
        if (Camera.main != null) playerCam = Camera.main.transform;
        if (semaphoreLight != null) semaphoreLight.color = Color.red;
    }

    void Update()
    {
        if (isActivated || playerCam == null || Time.timeScale == 0f) return;

        float dist = Vector3.Distance(playerCam.position, transform.position);
        if (dist <= interactDistance && Input.GetKeyDown(interactKey))
        {
            ActivateSwitch();
        }
    }

    public void ActivateSwitch()
    {
        if (isActivated) return;
        isActivated = true;

        if (leverHandle != null)
            leverHandle.localRotation = Quaternion.Euler(activatedRotation);

        if (semaphoreLight != null)
            semaphoreLight.color = new Color(0.25f, 0.95f, 0.45f, 1f);

        if (railwayTrackPivot != null)
            railwayTrackPivot.localRotation *= Quaternion.Euler(0f, trackTurnAngle, 0f);

        if (switchClankSound != null)
            AudioSource.PlayClipAtPoint(switchClankSound, transform.position, 1f);

        if (WhiteStillGameData.Instance != null)
        {
            WhiteStillGameData.Instance.RegisterRailwaySwitchActivated();
        }
    }
}
