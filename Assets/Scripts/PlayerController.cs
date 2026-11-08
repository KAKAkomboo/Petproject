using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float baseMoveSpeed = 6f;
    public float rotationSpeed = 800f;

    // Система ваги за дизайн-документом
    public float currentWeight = 30f;
    public float maxWeight = 120f;

    void Update()
    {
        // Розраховуємо поточну швидкість: чим більша вага, тим повільніший рух
        float currentSpeed = baseMoveSpeed * (1f - 0.5f * (currentWeight / maxWeight));
        
        currentSpeed = Mathf.Max(currentSpeed, baseMoveSpeed * 0.3f);

        float moveVertical = Input.GetAxis("Vertical");
        transform.position += transform.forward * moveVertical * currentSpeed * Time.deltaTime;

        float rotateHorizontal = Input.GetAxis("Horizontal");
        transform.Rotate(0, rotateHorizontal * rotationSpeed * Time.deltaTime, 0);
    }

    // Метод для підбору речей або спогадів (додає вагу)
    public void AddWeight(float amount)
    {
        currentWeight += amount;
        currentWeight = Mathf.Clamp(currentWeight, 0f, maxWeight);
        Debug.Log("Поточна вага ноші: " + currentWeight);
    }

    // Метод для скидання ваги (коли гравець щось викидає)
    public void RemoveWeight(float amount)
    {
        currentWeight -= amount;
        currentWeight = Mathf.Max(currentWeight, 0f);
        Debug.Log("Поточна вага ноші після скидання: " + currentWeight);
    }
}