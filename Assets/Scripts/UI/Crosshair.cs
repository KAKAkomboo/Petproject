using UnityEngine;

public class Crosshair : MonoBehaviour
{
    public PlayerController player;
    public GameObject root;                  // сам Crosshair (щоб ховати)
    public RectTransform top;
    public RectTransform bottom;
    public RectTransform left;
    public RectTransform right;

    [Header("Розширення")]
    public float baseGap = 12f;
    public float shotGap = 26f;
    public float returnSpeed = 10f;

    private float currentGap;

    void Start()
    {
        currentGap = baseGap;
    }

    void Update()
    {
        if (player != null && root != null)
        {
            bool visible = player.inputEnabled;
            if (root.activeSelf != visible)
            {
                root.SetActive(visible);
            }
        }

        currentGap = Mathf.Lerp(currentGap, baseGap, returnSpeed * Time.deltaTime);
        ApplyGap();
    }

    public void Pulse()
    {
        currentGap = shotGap;
    }

    void ApplyGap()
    {
        if (top != null) top.anchoredPosition = new Vector2(0f, currentGap);
        if (bottom != null) bottom.anchoredPosition = new Vector2(0f, -currentGap);
        if (left != null) left.anchoredPosition = new Vector2(-currentGap, 0f);
        if (right != null) right.anchoredPosition = new Vector2(currentGap, 0f);
    }
}