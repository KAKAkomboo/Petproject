// using UnityEngine;
// using UnityEngine.UI;

// [RequireComponent(typeof(CharacterController))]
// public class PlayerController : MonoBehaviour
// {
//     [Header("Movement")]
//     public float baseMoveSpeed = 6f;
//     public float sprintMultiplier = 1.5f;
//     [Range(0.1f, 10f)] public float mouseSensitivity = 2f;
//     public float gravity = -20f;

//     [Header("Weight")]
//     public float currentWeight = 0f;
//     public float maxWeight = 120f;
//     public float overloadLimit = 30f;                       
//     [Range(0f, 1f)] public float maxWeightSlowdown = 0.5f;

//     public bool IsOverweight => currentWeight > maxWeight;

//     [Header("Stamina")]
//     public float maxStamina = 100f;
//     public float currentStamina;
//     public float staminaDrainRate = 35f;
//     public float staminaRegenRate = 25f;
//     public float regenDelay = 1f;
//     [Range(0f, 1f)] public float recoverThreshold = 0.3f;

//     [Header("UI")]
//     public Image staminaBarFill;

//     private CharacterController controller;
//     private float verticalVelocity;
//     private float regenTimer;
//     private bool isExhausted = false;

//     // [Header("Camera")]
//     [Header("Camera")]
//     public Transform cameraTransform;
//     public float rotationSpeed = 720f;


//     void Start()
//     {
//         controller = GetComponent<CharacterController>();
//         if (cameraTransform == null && Camera.main != null)
//             cameraTransform = Camera.main.transform;
//         currentStamina = maxStamina;
//         Cursor.lockState = CursorLockMode.Locked;
//     }

//     void Update()
//     {
//         HandleMovement();
//         UpdateUI();

//         if (Input.GetKeyDown(KeyCode.Escape))
//         {
//             Cursor.lockState = CursorLockMode.None;
//         }
//     }

   
//     void HandleMovement()
//     {
//         float moveVertical = Input.GetAxis("Vertical");
//         float moveHorizontal = Input.GetAxis("Horizontal");

//         bool isMoving = moveVertical != 0f || moveHorizontal != 0f;
//         bool wantToSprint = Input.GetKey(KeyCode.LeftShift) && isMoving && !isExhausted && !IsOverweight;

//         // Швидкість з урахуванням ваги
//         float currentSpeed = baseMoveSpeed * GetWeightSpeedFactor();
//         currentSpeed = Mathf.Max(currentSpeed, baseMoveSpeed);

//         if (wantToSprint)
//         {
//             currentSpeed *= sprintMultiplier;
//             currentStamina -= staminaDrainRate * Time.deltaTime;
//             regenTimer = regenDelay;

//             if (currentStamina <= 0f)
//             {
//                 currentStamina = 0f;
//                 isExhausted = true;
//             }
//         }
//         else
//         {
//             if (regenTimer > 0f)
//             {
//                 regenTimer -= Time.deltaTime;
//             }
//             else if (currentStamina < maxStamina)
//             {
//                 currentStamina += staminaRegenRate * Time.deltaTime;
//                 currentStamina = Mathf.Min(currentStamina, maxStamina);
//             }

//             if (isExhausted && currentStamina >= maxStamina * recoverThreshold)
//             {
//                 isExhausted = false;
//             }
//         }

//         // Vector3 moveDirection = transform.forward * moveVertical + transform.right * moveHorizontal;
//         // moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);
//         // Vector3 velocity = moveDirection * currentSpeed;

//         Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
//         Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;

//         Vector3 moveDirection = camForward * moveVertical + camRight * moveHorizontal;
//         moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

//         // Персонаж повертається в бік руху
//         if (moveDirection.sqrMagnitude > 0.01f)
//         {
//             Quaternion targetRot = Quaternion.LookRotation(moveDirection);
//             transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
//         }

//         Vector3 velocity = moveDirection * currentSpeed;

//         // Гравітація
//         if (controller.isGrounded && verticalVelocity < 0f)
//         {
//             verticalVelocity = -2f;
//         }
//         verticalVelocity += gravity * Time.deltaTime;
//         velocity.y = verticalVelocity;

//         controller.Move(velocity * Time.deltaTime);
//     }

//     void UpdateUI()
//     {
//         if (staminaBarFill != null)
//         {
//             staminaBarFill.fillAmount = currentStamina / maxStamina;
//         }
//     }

//     float GetWeightSpeedFactor()
//     {
//         if (currentWeight <= maxWeight)
//         {
//             return 1f - maxWeightSlowdown * (currentWeight / maxWeight);
//         }

//         // Перевантаження: від (1 - maxWeightSlowdown) до 0
//         float overload = (currentWeight - maxWeight) / overloadLimit;
//         return Mathf.Lerp(1f - maxWeightSlowdown, 0f, Mathf.Clamp01(overload));
//     }

//     public bool CanCarry(float amount)
//     {
//         return currentWeight + amount <= maxWeight + overloadLimit;
//     }

//     public void AddWeight(float amount)
//     {
//         currentWeight = Mathf.Clamp(currentWeight + amount, 0f, maxWeight + overloadLimit);
//     }

//     public void RemoveWeight(float amount)
//     {
//         currentWeight = Mathf.Max(currentWeight - amount, 0f);
//     }
// }