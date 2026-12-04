using UnityEngine;

public class Station1FuelBridge : MonoBehaviour
{
    private FuelPort port;
    private Station1_BridgeController bridge;
    private int lastCount = 0;

    void Start()
    {
        port = GetComponent<FuelPort>();
        bridge = FindAnyObjectByType<Station1_BridgeController>();
    }

    void Update()
    {
        if (port == null || bridge == null) return;
        // Відстежуємо момент здачі кожної каністри в бак
        if (port.travel != null && port.travel.conditionMet && lastCount < 2)
        {
            while (lastCount < 2)
            {
                lastCount++;
                bridge.RegisterCanisterDelivered();
            }
        }
    }
}
