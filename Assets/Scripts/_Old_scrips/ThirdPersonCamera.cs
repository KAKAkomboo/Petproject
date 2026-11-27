// using UnityEngine;

// public class ThirdPersonCamera : MonoBehaviour
// {
//     public Transform target;
//     public Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
//     public float distance = 4f;

//     [Range(0.1f, 10f)] public float sensitivity = 2f;
//     public float minPitch = -20f;
//     public float maxPitch = 60f;
//     public bool invertY = false;

//     [Header("Smoothing")]
//     public float smoothTime = 0.05f;

//     [Header("Collision")]
//     public LayerMask collisionMask = ~0;
//     public float collisionRadius = 0.3f;

//     private float yaw, pitch;
//     private float smoothYaw, smoothPitch, yawVel, pitchVel;

//     void Start()
//     {
//         Vector3 e = transform.eulerAngles;
//         yaw = smoothYaw = e.y;
//         pitch = smoothPitch = 15f;
//     }

//     void LateUpdate()
//     {
//         if (target == null) return;

//         if (Cursor.lockState == CursorLockMode.Locked)
//         {
//             yaw += Input.GetAxisRaw("Mouse X") * sensitivity;
//             pitch += (invertY ? 1f : -1f) * Input.GetAxisRaw("Mouse Y") * sensitivity;
//             pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
//         }

//         smoothYaw = Mathf.SmoothDampAngle(smoothYaw, yaw, ref yawVel, smoothTime);
//         smoothPitch = Mathf.SmoothDampAngle(smoothPitch, pitch, ref pitchVel, smoothTime);

//         Quaternion rot = Quaternion.Euler(smoothPitch, smoothYaw, 0f);
//         Vector3 pivot = target.position + targetOffset;
//         Vector3 back = rot * Vector3.back;

//         float dist = distance;
//         if (Physics.SphereCast(pivot, collisionRadius, back, out RaycastHit hit, distance,
//                 collisionMask, QueryTriggerInteraction.Ignore))
//         {
//             dist = Mathf.Max(hit.distance, 0.5f);
//         }

//         transform.position = pivot + back * dist;
//         transform.rotation = rot;
//     }
// }