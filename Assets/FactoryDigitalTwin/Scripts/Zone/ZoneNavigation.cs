using UnityEngine;

public class ZoneNavigation : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField] private RoofAndCameraToggle cameraController;
    [SerializeField] private ZonePanelController zonePanel;

    [Header("Zone Camera Points")]
    [SerializeField] private Transform assemblyPoint;
    [SerializeField] private Transform packagingPoint;
    [SerializeField] private Transform inspectionPoint;
    [SerializeField] private Transform storagePoint;

    public void OpenAssembly()
    {
        cameraController.FocusZone(assemblyPoint);
        zonePanel.ShowAssembly();
    }

    public void OpenPackaging()
    {
        cameraController.FocusZone(packagingPoint);
        zonePanel.ShowPackaging();
    }

    public void OpenInspection()
    {
        cameraController.FocusZone(inspectionPoint);
        zonePanel.ShowInspection();
    }

    public void OpenStorage()
    {
        cameraController.FocusZone(storagePoint);
        zonePanel.ShowStorage();
    }
}