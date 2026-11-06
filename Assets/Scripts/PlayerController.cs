using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotationSpeed = 800f;

    void Update()
    {
        float moveVertical = Input.GetAxis("Vertical");
        transform.position += transform.forward * moveVertical * moveSpeed * Time.deltaTime;

        float rotateHorizontal = Input.GetAxis("Horizontal");
        transform.Rotate(0, rotateHorizontal * rotationSpeed * Time.deltaTime, 0);
    }
}