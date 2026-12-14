using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MachineStatusChart : MonoBehaviour
{
    [Header("Chart Segments")]
    [SerializeField] private Image runningFill;
    [SerializeField] private Image idleFill;
    [SerializeField] private Image faultFill;
    [SerializeField] private Image offlineFill;

    [Header("Machine Count Texts")]
    [SerializeField] private TMP_Text totalValueText;
    [SerializeField] private TMP_Text runningValueText;
    [SerializeField] private TMP_Text idleValueText;
    [SerializeField] private TMP_Text faultValueText;
    [SerializeField] private TMP_Text offlineValueText;

    [Header("Simulated Machine Data")]
    [SerializeField, Min(0)] private int running = 16;
    [SerializeField, Min(0)] private int idle = 2;
    [SerializeField, Min(0)] private int fault = 2;
    [SerializeField, Min(0)] private int offline = 2;

    private void Start()
    {
        RefreshChart();
    }

    public void SetMachineStatus(
        int runningCount,
        int idleCount,
        int faultCount,
        int offlineCount)
    {
        running = Mathf.Max(0, runningCount);
        idle = Mathf.Max(0, idleCount);
        fault = Mathf.Max(0, faultCount);
        offline = Mathf.Max(0, offlineCount);

        RefreshChart();
    }

    [ContextMenu("Refresh Chart")]
    public void RefreshChart()
    {
        int total = running + idle + fault + offline;

        totalValueText.text = total.ToString();
        runningValueText.text = running.ToString();
        idleValueText.text = idle.ToString();
        faultValueText.text = fault.ToString();
        offlineValueText.text = offline.ToString();

        float angle = 0f;

        UpdateSegment(runningFill, running, total, ref angle);
        UpdateSegment(idleFill, idle, total, ref angle);
        UpdateSegment(faultFill, fault, total, ref angle);
        UpdateSegment(offlineFill, offline, total, ref angle);
    }

    private void UpdateSegment(Image segment, int count, int total, ref float angle)
    {
        float percentage = total > 0 ? (float)count / total : 0f;

        segment.fillAmount = percentage;

        segment.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -angle);

        angle += percentage * 360f;
    }
}