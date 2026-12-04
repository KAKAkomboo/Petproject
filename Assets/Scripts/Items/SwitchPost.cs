using UnityEngine;

public class SwitchPost : MonoBehaviour, IInteractable
{
    public string requiredItemId = "lever_switch";
    public ItemData requiredItem;
    public Station1_BridgeController bridgeController;
    public TrainTravelController travel;

    public Transform leverHandle;
    public Vector3 activatedRotation = new Vector3(45f, 0f, 0f);
    public Light semaphoreLight;

    private bool done;

    void Start()
    {
        if (bridgeController == null) bridgeController = FindAnyObjectByType<Station1_BridgeController>();
        if (semaphoreLight != null) semaphoreLight.color = Color.red;
    }

    bool HasLever()
    {
        if (WhiteStillGameData.Instance != null && WhiteStillGameData.Instance.HasItem(requiredItemId))
            return true;

        if (requiredItem != null)
        {
            InventoryManager oldInv = FindAnyObjectByType<InventoryManager>();
            if (oldInv != null && oldInv.HasItem(requiredItem)) return true;
        }
        return false;
    }

    public string GetPrompt()
    {
        if (done) return "Колію перемкнуто";
        if (!HasLever()) return "Стрілочний механізм (потрібен важіль)";
        return "Вставити важіль і перемкнути колію";
    }

    public void Interact()
    {
        if (done) return;

        if (!HasLever())
        {
            MonologueUI m = FindAnyObjectByType<MonologueUI>();
            if (m != null)
                m.Show("Без важеля стрілку не перемкнути. Треба обшукати нижній поверх станції.");
            return;
        }

        if (WhiteStillGameData.Instance != null)
            WhiteStillGameData.Instance.ConsumeItemById(requiredItemId);

        if (requiredItem != null)
        {
            InventoryManager oldInv = FindAnyObjectByType<InventoryManager>();
            if (oldInv != null && oldInv.HasItem(requiredItem)) oldInv.RemoveItem(requiredItem);
        }

        done = true;

        if (leverHandle != null)
            leverHandle.localRotation = Quaternion.Euler(activatedRotation);

        if (semaphoreLight != null)
            semaphoreLight.color = new Color(0.25f, 0.95f, 0.45f, 1f);

        if (bridgeController != null)
        {
            bridgeController.OnSwitchActivated();
        }
        else
        {
            if (WhiteStillGameData.Instance != null) WhiteStillGameData.Instance.PlayRailwaySwitchSound();
            if (travel != null) travel.SetConditionMet();
        }

        MonologueUI monologue = FindAnyObjectByType<MonologueUI>();
        if (monologue != null)
            monologue.Show("Механізм спрацював! Рейки перевелися на північну гілку.");
    }
}
