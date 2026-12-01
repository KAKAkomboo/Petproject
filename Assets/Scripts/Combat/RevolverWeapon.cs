using UnityEngine;
using TMPro;

public class RevolverWeapon : MonoBehaviour
{
    [Header("Посилання")]
    public PlayerController player;
    public PlayerAmmo ammo;
    public Camera playerCamera;
    public Transform cameraHolder;
    public Crosshair crosshair;

    [Header("Стрільба")]
    public int magazineSize = 6;
    public int currentAmmo = 6;
    public float damage = 1f;
    public float range = 60f;
    public float fireCooldown = 0.5f;
    public float reloadTime = 2f;
    public LayerMask hitMask = ~0;

    [Header("Віддача")]
    public float recoilAngle = 4f;
    public float recoilReturnSpeed = 10f;

    [Header("Спалах")]
    public Light muzzleLight;
    public float flashIntensity = 6f;
    public float flashTime = 0.08f;

    [Header("Звук")]
    public AudioSource audioSource;
    public AudioClip shotClip;
    public AudioClip emptyClip;
    public AudioClip reloadClip;

    [Header("UI")]
    public TMP_Text ammoText;
    public TMP_Text magazineText;
    public TMP_Text reserveText;

    private float nextFireTime;
    private bool isReloading;
    private float reloadTimer;
    private float flashTimer;
    private float recoil;

    void Start()
    {
        if (muzzleLight != null)
        {
            muzzleLight.intensity = 0f;
        }
        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
        UpdateFlash();
        UpdateRecoil();
        UpdateReload();

        if (!player.inputEnabled || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton5))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton1))
        {
            StartReload();
        }
    }

    void Shoot()
    {
        if (isReloading || Time.time < nextFireTime)
        {
            return;
        }

        if (currentAmmo <= 0)
        {
            PlaySound(emptyClip);
            StartReload();
            return;
        }

        currentAmmo--;
        nextFireTime = Time.time + fireCooldown;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }

        flashTimer = flashTime;
        recoil = recoilAngle;

        if (crosshair != null)
        {
            crosshair.Pulse();
        }
        
        PlaySound(shotClip);
        UpdateUI();
    }

    void StartReload()
    {
        if (isReloading || currentAmmo >= magazineSize || ammo.reserveAmmo <= 0)
        {
            return;
        }

        isReloading = true;
        reloadTimer = reloadTime;
        PlaySound(reloadClip);
        UpdateUI();
    }

    void UpdateReload()
    {
        if (!isReloading)
        {
            return;
        }

        reloadTimer -= Time.deltaTime;
        if (reloadTimer <= 0f)
        {
            int needed = magazineSize - currentAmmo;
            int taken = Mathf.Min(needed, ammo.reserveAmmo);
            currentAmmo += taken;
            ammo.reserveAmmo -= taken;
            isReloading = false;
            UpdateUI();
        }
    }

    void UpdateFlash()
    {
        if (muzzleLight == null)
        {
            return;
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            muzzleLight.intensity = flashIntensity * (flashTimer / flashTime);
        }
        else
        {
            muzzleLight.intensity = 0f;
        }
    }

    void UpdateRecoil()
    {
        recoil = Mathf.Lerp(recoil, 0f, recoilReturnSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(-recoil, 0f, 0f);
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
        if (isReloading)
        {
            if (magazineText != null) magazineText.text = "...";
        }
        else
        {
            if (magazineText != null) magazineText.text = currentAmmo.ToString();
        }

        if (reserveText != null)
        {
            reserveText.text = ammo.reserveAmmo.ToString();
        }

        if (ammoText != null)
        {
            ammoText.text = isReloading ? "Перезарядка..." : currentAmmo + " / " + ammo.reserveAmmo;
        }
    }
}