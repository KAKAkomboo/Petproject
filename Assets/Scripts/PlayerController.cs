using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float baseMoveSpeed = 6f;
    public float sprintMultiplier = 1.5f;
    public float mouseSensitivity = 150f;
    public float gravity = -20f;

    [Header("Weight")]
    public float currentWeight = 30f;
    public float maxWeight = 120f;
    [Range(0f, 1f)] public float maxWeightSlowdown = 0.5f; // на скільки максимум сповільнює вага
    [Range(0f, 1f)] public float minSpeedFactor = 0.3f;    // мінімум від базової швидкості

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 35f;
    public float staminaRegenRate = 25f;
    public float regenDelay = 1f;                          // пауза перед відновленням
    [Range(0f, 1f)] public float recoverThreshold = 0.3f;  // коли знову можна бігти

    [Header("UI")]
    public Image staminaBarFill;

    private CharacterController controller;
    private float verticalVelocity;
    private float regenTimer;
    private bool isExhausted = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentStamina = maxStamina;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
        UpdateUI();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0f, mouseX, 0f);
    }

    void HandleMovement()
    {
        float moveVertical = Input.GetAxis("Vertical");
        float moveHorizontal = Input.GetAxis("Horizontal");

        bool isMoving = moveVertical != 0f || moveHorizontal != 0f;
        bool wantToSprint = Input.GetKey(KeyCode.LeftShift) && isMoving && !isExhausted;

        // Швидкість з урахуванням ваги
        float currentSpeed = baseMoveSpeed * (1f - maxWeightSlowdown * (currentWeight / maxWeight));
        currentSpeed = Mathf.Max(currentSpeed, baseMoveSpeed * minSpeedFactor);

        if (wantToSprint)
        {
            currentSpeed *= sprintMultiplier;
            currentStamina -= staminaDrainRate * Time.deltaTime;
            regenTimer = regenDelay;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isExhausted = true;
            }
        }
        else
        {
            if (regenTimer > 0f)
            {
                regenTimer -= Time.deltaTime;
            }
            else if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
            }

            if (isExhausted && currentStamina >= maxStamina * recoverThreshold)
            {
                isExhausted = false;
            }
        }

        // Напрямок руху
        Vector3 moveDirection = transform.forward * moveVertical + transform.right * moveHorizontal;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);
        Vector3 velocity = moveDirection * currentSpeed;

        // Гравітація
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateUI()
    {
        if (staminaBarFill != null)
        {
            staminaBarFill.fillAmount = currentStamina / maxStamina;
        }
    }

    public void AddWeight(float amount)
    {
        currentWeight = Mathf.Clamp(currentWeight + amount, 0f, maxWeight);
    }

    public void RemoveWeight(float amount)
    {
        currentWeight = Mathf.Max(currentWeight - amount, 0f);
    }
}