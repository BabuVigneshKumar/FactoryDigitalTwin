using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZonePanelController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject interiorPanel;

    [Header("Header")]
    [SerializeField] private TMP_Text zoneTitle;

    [Header("KPI Values")]
    [SerializeField] private TMP_Text footfallText;
    [SerializeField] private TMP_Text occupancyText;
    [SerializeField] private TMP_Text temperatureText;

    [Header("Occupancy")]
    [SerializeField] private TMP_Text occupancyCountText;
    [SerializeField] private TMP_Text peakHoursText;
    [SerializeField] private Slider occupancySlider;

    [Header("Analytics")]
    [SerializeField] private TMP_Text graphTitle;
    [SerializeField] private ZoneLineGraph lineGraph;

    private int capacity = 50;
    private int occupancy = 34;
    private bool isOccupancyGraph;

    private readonly float[] footfallData = new float[7];
    private readonly float[] occupancyData = new float[7];

    private readonly float[] pattern =
    {
        0.4f, 0.6f, 0.8f, 1f,
        0.85f, 0.65f, 0.5f
    };

    private void Awake()
    {
        occupancySlider.onValueChanged.AddListener(
            OnOccupancyChanged);
    }

    private void OnDestroy()
    {
        if (occupancySlider != null)
        {
            occupancySlider.onValueChanged.RemoveListener(
                OnOccupancyChanged);
        }
    }

    public void ShowAssembly()
    {
        ShowZone(
            "Assembly Zone", 248, 34,
            50, 28.4f, "10 AM - 12 PM");
    }

    public void ShowPackaging()
    {
        ShowZone(
            "Packaging Zone", 186, 22,
            40, 27.2f, "11 AM - 1 PM");
    }

    public void ShowInspection()
    {
        ShowZone(
            "Inspection Zone", 124, 15,
            30, 26.5f, "9 AM - 11 AM");
    }

    public void ShowStorage()
    {
        ShowZone(
            "Storage Zone", 92, 8,
            25, 25.8f, "2 PM - 4 PM");
    }

    public void ShowZone(
        string zoneName,
        int footfall,
        int currentOccupancy,
        int maxCapacity,
        float temperature,
        string peakHours)
    {
        homePanel.SetActive(false);
        interiorPanel.SetActive(false);

        gameObject.SetActive(true);

        capacity = Mathf.Max(1, maxCapacity);

        occupancy = Mathf.Clamp(
            currentOccupancy, 0, capacity);

        zoneTitle.text = zoneName;

        footfallText.text = footfall.ToString("N0");

        temperatureText.text =
            $"{temperature:F1}°C";

        peakHoursText.text =
            $"Peak Hours: {peakHours}";

        // Simulated historical data
        for (int i = 0; i < 7; i++)
        {
            footfallData[i] = Mathf.Round(
                footfall / 8f * pattern[i]);

            occupancyData[i] = Mathf.Round(
                capacity * 0.8f * pattern[i]);
        }

        occupancyData[6] = occupancy;

        occupancySlider.SetValueWithoutNotify(0);

        occupancySlider.minValue = 0;
        occupancySlider.maxValue = capacity;
        occupancySlider.wholeNumbers = true;

        occupancySlider.SetValueWithoutNotify(occupancy);

        RefreshOccupancy();
        ShowFootfallGraph();
    }

    private void OnOccupancyChanged(float value)
    {
        occupancy = Mathf.RoundToInt(value);

        occupancyData[6] = occupancy;

        RefreshOccupancy();

        if (isOccupancyGraph)
            ShowOccupancyGraph();
    }

    private void RefreshOccupancy()
    {
        float percentage =
            occupancy * 100f / capacity;

        occupancyText.text = $"{percentage:F0}%";

        occupancyCountText.text =
            $"{occupancy} / {capacity}";

        occupancyText.color = percentage >= 90f
            ? new Color32(255, 77, 77, 255)
            : new Color32(80, 204, 72, 255);
    }

    public void ShowFootfallGraph()
    {
        isOccupancyGraph = false;

        graphTitle.text = "Footfall Trend";

        lineGraph.SetData(footfallData, 50);
    }

    public void ShowOccupancyGraph()
    {
        isOccupancyGraph = true;

        graphTitle.text = "Occupancy Trend";

        lineGraph.SetData(occupancyData, capacity);
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
        interiorPanel.SetActive(true);
    }
}