using UnityEngine;
using TMPro;

public class FlareGun : MonoBehaviour
{
    [Header("Посилання")]
    public PlayerController player;
    public Camera playerCamera;
    public Transform muzzle;
    public GameObject flarePrefab;

    [Header("Набої")]
    public int magazineSize = 2;
    public int currentAmmo = 2;
    public int reserveAmmo = 4;
    public int maxReserveAmmo = 12;

    [Header("Стрільба")]
    public float fireCooldown = 0.6f;
    public float flareSpeed = 35f;
    public float reloadTime = 1.5f;

    [Header("Спалах дула")]
    public Light muzzleLight;
    public float muzzleFlashIntensity = 5f;
    public float muzzleFlashTime = 0.12f;

    [Header("Звук")]
    public AudioSource audioSource;
    public AudioClip shotClip;
    public AudioClip emptyClip;
    public AudioClip reloadClip;

    [Header("UI")]
    public TMP_Text ammoText;

    private float nextFireTime;
    private bool isReloading;
    private float reloadTimer;
    private float flashTimer;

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
        UpdateMuzzleFlash();
        UpdateReload();

        if (!player.inputEnabled || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartReload();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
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
        Vector3 targetPoint = ray.GetPoint(100f);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f, ~0, QueryTriggerInteraction.Ignore))
        {
            targetPoint = hit.point;
        }

        Vector3 direction = (targetPoint - muzzle.position).normalized;

        GameObject flare = Instantiate(flarePrefab, muzzle.position, Quaternion.LookRotation(direction));
        FlareProjectile projectile = flare.GetComponent<FlareProjectile>();
        if (projectile != null)
        {
            projectile.Launch(direction * flareSpeed);
        }

        flashTimer = muzzleFlashTime;
        PlaySound(shotClip);
        UpdateUI();
    }

    void StartReload()
    {
        if (isReloading || currentAmmo >= magazineSize || reserveAmmo <= 0)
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
            int taken = Mathf.Min(needed, reserveAmmo);
            currentAmmo += taken;
            reserveAmmo -= taken;
            isReloading = false;
            UpdateUI();
        }
    }

    void UpdateMuzzleFlash()
    {
        if (muzzleLight == null)
        {
            return;
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            muzzleLight.intensity = muzzleFlashIntensity * (flashTimer / muzzleFlashTime);
        }
        else
        {
            muzzleLight.intensity = 0f;
        }
    }

    public bool AddAmmo(int amount)
    {
        if (reserveAmmo >= maxReserveAmmo)
        {
            return false;
        }

        reserveAmmo = Mathf.Min(reserveAmmo + amount, maxReserveAmmo);
        UpdateUI();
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
        if (ammoText == null)
        {
            return;
        }

        if (isReloading)
        {
            ammoText.text = "Перезарядка...";
        }
        else
        {
            ammoText.text = currentAmmo + " / " + reserveAmmo;
        }
    }
}