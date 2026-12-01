using UnityEngine;

public class PlayerAmmo : MonoBehaviour
{
    public int reserveAmmo = 12;
    public int maxReserveAmmo = 36;

    public bool AddAmmo(int amount)
    {
        if (reserveAmmo >= maxReserveAmmo)
        {
            return false;
        }

        reserveAmmo = Mathf.Min(reserveAmmo + amount, maxReserveAmmo);
        return true;
    }
}