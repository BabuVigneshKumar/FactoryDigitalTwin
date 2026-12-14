using UnityEngine;
using UnityEngine.Events;

public class CCTVController : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField]
    private RoofAndCameraToggle cameraController;

    [SerializeField]
    private UIManager uiManager;

    [Header("CCTV Cameras")]
    [SerializeField] private ZoneCameraAngle[] cameras;

    [Header("Camera Feed Event")]
    public UnityEvent<string> ON_CameraFeed_CLICK =
        new UnityEvent<string>();

    public void SelectCamera(int index)
    {
        if (index < 0 || index >= cameras.Length)
            return;

        ZoneCameraAngle selectedCamera = cameras[index];

        if (selectedCamera == null)
            return;

        selectedCamera.ApplyAngle();

        cameraController.FocusZone(
            selectedCamera.transform);

        uiManager.ShowInteriorPanel();

        ON_CameraFeed_CLICK.Invoke(
            selectedCamera.CameraID);

        Debug.Log(
            "CCTV Selected: " + selectedCamera.CameraID);
    }
}