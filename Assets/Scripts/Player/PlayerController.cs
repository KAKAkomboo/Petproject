using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Керування")]
    public bool inputEnabled = true;

    [Header("Рух")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float gravity = -20f;

    [Header("Огляд")]
    public Transform cameraHolder;
    [Range(0.1f, 10f)] public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;

    [Header("Витривалість")]
    public float maxStamina = 100f;
    public float drainRate = 25f;
    public float regenRate = 15f;
    public float regenDelay = 1f;
    [Range(0f, 1f)] public float recoverThreshold = 0.25f;
    public SegmentedBar staminaBar;

    [Header("Headbob")]
    public float bobSpeed = 9f;
    public float bobAmount = 0.04f;
    public float sprintBobMultiplier = 1.4f;
    public float bobReturnSpeed = 8f;

    [Header("Відкидання")]
    public float knockbackDecay = 6f;

    // Стан
    public float CurrentStamina { get; private set; }
    public bool IsSprinting { get; private set; }

    private CharacterController controller;
    private float verticalVelocity;
    private float xRotation;
    private float regenTimer;
    private bool isExhausted;
    private Vector3 knockbackVelocity;
    private Vector3 cameraStartPos;
    private float bobTimer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        CurrentStamina = maxStamina;

        if (cameraHolder != null)
        {
            cameraStartPos = cameraHolder.localPosition;
        }

        LockCursor();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (inputEnabled)
        {
            LockCursor();
        }
    }

    void Update()
    {
        HandleCursor();

        if (!inputEnabled)
        {
            return;
        }

        HandleLook();
        HandleMovement();
        HandleHeadbob();
        UpdateStaminaUI();
    }


    void HandleCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (inputEnabled && Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0))
        {
            LockCursor();
        }
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void HandleLook()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        if (cameraHolder != null)
        {
            cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
    }


    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool isMoving = Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f;

        bool wantsSprint = Input.GetKey(KeyCode.LeftShift) && isMoving && !isExhausted;
        IsSprinting = wantsSprint;

        UpdateStamina(wantsSprint);

        float speed = IsSprinting ? sprintSpeed : walkSpeed;

        Vector3 move = transform.right * h + transform.forward * v;
        move = Vector3.ClampMagnitude(move, 1f) * speed;


        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;


        knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, knockbackDecay * Time.deltaTime);

        Vector3 velocity = move + knockbackVelocity;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateStamina(bool sprinting)
    {
        if (sprinting)
        {
            CurrentStamina -= drainRate * Time.deltaTime;
            regenTimer = regenDelay;

            if (CurrentStamina <= 0f)
            {
                CurrentStamina = 0f;
                isExhausted = true;
            }
        }
        else
        {
            if (regenTimer > 0f)
            {
                regenTimer -= Time.deltaTime;
            }
            else
            {
                CurrentStamina = Mathf.Min(CurrentStamina + regenRate * Time.deltaTime, maxStamina);
            }

            if (isExhausted && CurrentStamina >= maxStamina * recoverThreshold)
            {
                isExhausted = false;
            }
        }
    }

    void UpdateStaminaUI()
    {
        if (staminaBar != null)
        {
            staminaBar.SetValue(CurrentStamina / maxStamina);
        }
    }



    void HandleHeadbob()
    {
        if (cameraHolder == null)
        {
            return;
        }

        Vector3 flatVelocity = controller.velocity;
        flatVelocity.y = 0f;
        bool walking = controller.isGrounded && flatVelocity.magnitude > 0.2f;

        if (walking)
        {
            float multiplier = IsSprinting ? sprintBobMultiplier : 1f;
            bobTimer += Time.deltaTime * bobSpeed * multiplier;

            float offsetY = Mathf.Sin(bobTimer) * bobAmount * multiplier;
            float offsetX = Mathf.Cos(bobTimer * 0.5f) * bobAmount * 0.5f;

            cameraHolder.localPosition = cameraStartPos + new Vector3(offsetX, offsetY, 0f);
        }
        else
        {
            bobTimer = 0f;
            cameraHolder.localPosition = Vector3.Lerp(
                cameraHolder.localPosition, cameraStartPos, bobReturnSpeed * Time.deltaTime);
        }
    }



    public void ApplyKnockback(Vector3 direction, float force)
    {
        direction.y = 0f;
        knockbackVelocity = direction.normalized * force;
    }

    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;

        if (value)
        {
            LockCursor();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}