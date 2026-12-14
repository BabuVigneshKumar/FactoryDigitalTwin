using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZoneLineGraph : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset fontAsset;

    private RectTransform plot;
    private RectTransform[] lines;
    private RectTransform[] points;
    private TMP_Text[] axisLabels;

    private bool initialized;

    private const int PointCount = 7;

    private readonly Color gridColor =
        new Color32(67, 81, 92, 255);

    private readonly Color lineColor =
        new Color32(52, 159, 229, 255);

    private readonly Color labelColor =
        new Color32(184, 197, 206, 255);

    private void Initialize()
    {
        if (initialized)
            return;

        initialized = true;

        plot = CreateRect(transform, "Plot");

        plot.anchorMin = Vector2.zero;
        plot.anchorMax = Vector2.one;
        plot.offsetMin = new Vector2(44, 28);
        plot.offsetMax = new Vector2(-24, -12);

        lines = new RectTransform[PointCount - 1];
        points = new RectTransform[PointCount];
        axisLabels = new TMP_Text[6];

        // Horizontal grid lines and Y-axis labels
        for (int i = 0; i <= 5; i++)
        {
            float ratio = i / 5f;

            RectTransform grid =
                CreateImage(plot, "GridLine", gridColor);

            grid.anchorMin = new Vector2(0, ratio);
            grid.anchorMax = new Vector2(1, ratio);
            grid.sizeDelta = new Vector2(0, 1);

            TMP_Text label = CreateLabel(plot, "0");

            RectTransform rect = label.rectTransform;

            rect.anchorMin = new Vector2(0, ratio);
            rect.anchorMax = rect.anchorMin;
            rect.sizeDelta = new Vector2(38, 20);
            rect.anchoredPosition = new Vector2(-24, 0);

            label.alignment =
                TextAlignmentOptions.MidlineRight;

            axisLabels[i] = label;
        }

        string[] times =
        {
            "11:00", "11:10", "11:20",
            "11:30", "11:40", "11:50", "12:00"
        };

        // Vertical grid lines and time labels
        for (int i = 0; i < PointCount; i++)
        {
            float ratio = i / 6f;

            RectTransform grid =
                CreateImage(plot, "VerticalGrid", gridColor);

            grid.anchorMin = new Vector2(ratio, 0);
            grid.anchorMax = new Vector2(ratio, 1);
            grid.sizeDelta = new Vector2(1, 0);

            TMP_Text label = CreateLabel(plot, times[i]);

            RectTransform rect = label.rectTransform;

            rect.anchorMin = new Vector2(ratio, 0);
            rect.anchorMax = rect.anchorMin;
            rect.sizeDelta = new Vector2(50, 20);
            rect.anchoredPosition = new Vector2(0, -16);
        }

        // Create line segments
        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] =
                CreateImage(plot, "Line", lineColor);

            lines[i].pivot = new Vector2(0, 0.5f);
        }

        // Create graph points
        for (int i = 0; i < points.Length; i++)
        {
            points[i] =
                CreateImage(plot, "Point", Color.white);

            points[i].sizeDelta = new Vector2(7, 7);
        }
    }

    public void SetData(float[] values, float maximum)
    {
        if (values == null || values.Length != PointCount)
            return;

        Initialize();

        Canvas.ForceUpdateCanvases();

        maximum = Mathf.Max(1f, maximum);

        foreach (float value in values)
            maximum = Mathf.Max(maximum, value);

        maximum = Mathf.Ceil(maximum / 5f) * 5f;

        for (int i = 0; i <= 5; i++)
        {
            axisLabels[i].text =
                (maximum * i / 5f).ToString("F0");
        }

        float width = plot.rect.width;
        float height = plot.rect.height;

        Vector2 previous = Vector2.zero;

        for (int i = 0; i < PointCount; i++)
        {
            Vector2 position = new Vector2(
                width * i / 6f,
                height * Mathf.Clamp01(values[i] / maximum)
            );

            points[i].anchoredPosition = position;

            if (i > 0)
            {
                Vector2 direction = position - previous;

                RectTransform line = lines[i - 1];

                line.anchoredPosition = previous;

                line.sizeDelta =
                    new Vector2(direction.magnitude, 3f);

                float angle = Mathf.Atan2(
                    direction.y, direction.x
                ) * Mathf.Rad2Deg;

                line.localRotation =
                    Quaternion.Euler(0, 0, angle);
            }

            previous = position;
        }
    }

    private RectTransform CreateRect(
        Transform parent, string objectName)
    {
        GameObject obj = new GameObject(
            objectName, typeof(RectTransform));

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;

        return rect;
    }

    private RectTransform CreateImage(
        Transform parent, string objectName, Color color)
    {
        RectTransform rect =
            CreateRect(parent, objectName);

        Image image =
            rect.gameObject.AddComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        return rect;
    }

    private TMP_Text CreateLabel(
        Transform parent, string value)
    {
        RectTransform rect = CreateRect(parent, "Label");

        TextMeshProUGUI text =
            rect.gameObject.AddComponent<TextMeshProUGUI>();

        text.font = fontAsset != null
            ? fontAsset
            : TMP_Settings.defaultFontAsset;

        text.text = value;
        text.fontSize = 13;
        text.color = labelColor;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        return text;
    }
}