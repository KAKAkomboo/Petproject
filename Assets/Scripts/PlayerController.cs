using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float baseMoveSpeed = 6f;
    public float sprintMultiplier = 1.5f;
    public float mouseSensitivity = 150f;

    public float currentWeight = 30f;
    public float maxWeight = 120f;

    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 35f;
    public float staminaRegenRate = 25f;
    private bool isExhausted = false;

    [Header("UI")]
    public Image staminaBarFill;

    void Start()
    {
        currentStamina = maxStamina;
        Cursor.lockState = CursorLockMode.Locked; 
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0, mouseX, 0);

        bool isMoving = Input.GetAxis("Vertical") != 0 || Input.GetAxis("Horizontal") != 0;
        bool wantToSprint = Input.GetKey(KeyCode.LeftShift) && isMoving && !isExhausted;

        float currentSpeed = baseMoveSpeed * (1f - 0.5f * (currentWeight / maxWeight));
        currentSpeed = Mathf.Max(currentSpeed, baseMoveSpeed * 0.3f);

        if (wantToSprint)
        {
            currentSpeed *= sprintMultiplier;
            currentStamina -= staminaDrainRate * Time.deltaTime;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isExhausted = true;
            }
        }
        else
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                if (currentStamina >= maxStamina * 0.3f)
                {
                    isExhausted = false;
                }
                currentStamina = Mathf.Min(currentStamina, maxStamina);
            }
        }

        if (staminaBarFill != null)
        {
            staminaBarFill.fillAmount = currentStamina / maxStamina;
        }

        float moveVertical = Input.GetAxis("Vertical");
        float moveHorizontal = Input.GetAxis("Horizontal");

        Vector3 moveDirection = (transform.forward * moveVertical + transform.right * moveHorizontal).normalized;
        transform.position += moveDirection * currentSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void AddWeight(float amount)
    {
        currentWeight += amount;
        currentWeight = Mathf.Clamp(currentWeight, 0f, maxWeight);
    }

    public void RemoveWeight(float amount)
    {
        currentWeight -= amount;
        currentWeight = Mathf.Max(currentWeight, 0f);
    }
}