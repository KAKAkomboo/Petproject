using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public Transform spawnPoint;

    void Start()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null || spawnPoint == null)
        {
            return;
        }

        CharacterController controller = player.GetComponent<CharacterController>();

        controller.enabled = false;
        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;
        controller.enabled = true;

        player.SetInputEnabled(true);
    }
}