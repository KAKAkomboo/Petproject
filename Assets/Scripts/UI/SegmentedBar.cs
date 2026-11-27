using UnityEngine;
using UnityEngine.UI;

public class SegmentedBar : MonoBehaviour
{
    public int segmentCount = 16;
    public float spacing = 3f;
    public Color fullColor = new Color(0.66f, 0.2f, 0.2f);
    public Color emptyColor = new Color(0.12f, 0.13f, 0.15f);

    private Image[] segments;
    private bool built;

    void Awake()
    {
        Build();
    }

    void Build()
    {
        if (built)
        {
            return;
        }
        built = true;

        HorizontalLayoutGroup layout = GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
        {
            layout = gameObject.AddComponent<HorizontalLayoutGroup>();
        }
        layout.spacing = spacing;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        segments = new Image[segmentCount];
        for (int i = 0; i < segmentCount; i++)
        {
            GameObject segment = new GameObject("Segment " + i, typeof(RectTransform));
            segment.transform.SetParent(transform, false);
            segments[i] = segment.AddComponent<Image>();
            segments[i].color = fullColor;
        }
    }

    public void SetValue(float value)
    {
        Build();

        value = Mathf.Clamp01(value);
        int filled = Mathf.CeilToInt(value * segmentCount);

        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].color = (i < filled) ? fullColor : emptyColor;
        }
    }
}