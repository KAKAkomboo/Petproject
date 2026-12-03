using UnityEngine;

public class SilentHillFlashlightSway : MonoBehaviour
{
    public float followSpeed = 8f;
    public float swayAmount = 1.5f;

    private Quaternion targetLocalRotation;

    void Start()
    {
        targetLocalRotation = transform.localRotation;
    }

    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * swayAmount;
        float mouseY = Input.GetAxis("Mouse Y") * swayAmount;

        Quaternion sway = Quaternion.Euler(-mouseY, mouseX, 0f);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetLocalRotation * sway, Time.deltaTime * followSpeed);
    }
}
