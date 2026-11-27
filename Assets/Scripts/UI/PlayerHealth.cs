using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    public bool IsDead { get; private set; }

    public float Normalized
    {
        get { return currentHealth / maxHealth; }
    }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - amount, 0f);

        if (currentHealth <= 0f)
        {
            IsDead = true;
            Debug.Log("Гравець загинув"); // додати плашку смерті
        }
    }

    public void Heal(float amount)
    {
        if (IsDead)
        {
            return;
        }
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }
}