using System;
using TMPro;
using UnityEngine;

public class ZoneOutputChart : MonoBehaviour
{
    [Serializable]
    public class ZoneBar
    {
        public string zoneName;
        public RectTransform barFill;
        public TMP_Text valueText;
        public TMP_Text zoneNameText;

        [Min(0)]
        public int output;
    }

    [Header("Chart Settings")]
    [SerializeField, Min(1)]
    private int maxOutput = 1000;

    [SerializeField]
    private float maxBarHeight = 124f;

    [SerializeField]
    private float bottomOffset = 24f;

    [SerializeField]
    private float valueTextSpacing = 2f;

    [Header("Zone Data - Simulated")]
    [SerializeField]
    private ZoneBar[] zones;

    private void Start()
    {
        RefreshChart();
    }

    [ContextMenu("Refresh Chart")]
    public void RefreshChart()
    {
        if (zones == null)
            return;

        for (int i = 0; i < zones.Length; i++)
        {
            UpdateBar(zones[i]);
        }
    }

    private void UpdateBar(ZoneBar zone)
    {
        if (zone == null ||
            zone.barFill == null ||
            zone.valueText == null ||
            zone.zoneNameText == null)
            return;

        float normalizedValue = Mathf.Clamp01(
            (float)zone.output / Mathf.Max(1, maxOutput)
        );

        float barHeight =
            normalizedValue * maxBarHeight;

        zone.barFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            barHeight
        );

        zone.valueText.rectTransform.anchoredPosition =
            new Vector2(
                0f,
                bottomOffset + barHeight + valueTextSpacing
            );

        zone.valueText.text = zone.output.ToString();
        zone.zoneNameText.text = zone.zoneName;
    }

    public void SetZoneOutput(int index, int output)
    {
        if (zones == null ||
            index < 0 ||
            index >= zones.Length ||
            zones[index] == null)
            return;

        zones[index].output = Mathf.Max(0, output);

        UpdateBar(zones[index]);
    }
}