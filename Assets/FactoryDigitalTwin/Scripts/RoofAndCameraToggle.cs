using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.InputSystem;

public class RoofAndCameraToggle : MonoBehaviour
{
    [Header("Lighting")]
    [SerializeField] private LightSwitch lightSwitch;

    [Header("Timeline")]
    [SerializeField] private PlayableDirector roofDirector;

    [Header("Camera")]
    [SerializeField] private Transform mainCamera;
    [SerializeField] private Transform exteriorCamPoint;
    [SerializeField] private Transform interiorCamPoint;
    [SerializeField] private float cameraMoveSpeed = 4f;

    private bool isInteriorView;
    private bool isTransitioning;

    private double targetTime;
    private Transform targetCamPoint;

    [Header("UI")]
    [SerializeField] private UIManager uiManager;
    private void Start()
    {
        roofDirector.timeUpdateMode = DirectorUpdateMode.Manual;
        roofDirector.extrapolationMode = DirectorWrapMode.Hold;

        roofDirector.RebuildGraph();
        roofDirector.time = 0;
        roofDirector.Evaluate();

        targetCamPoint = exteriorCamPoint;

        mainCamera.SetPositionAndRotation(
            exteriorCamPoint.position,
            exteriorCamPoint.rotation
        );
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ToggleView();
        }

        UpdateRoof();
        UpdateCamera();
    }

    public void ToggleView()
    {
        if (isInteriorView)
            GoToExterior();
        else
            GoToInterior();
    }

    public void GoToInterior()
    {
        isInteriorView = true;
        isTransitioning = true;

        targetTime = roofDirector.duration;
        targetCamPoint = interiorCamPoint;

        lightSwitch.TurnOn();
        uiManager.ShowHomePanel();
    }

    public void GoToExterior()
    {
        isInteriorView = false;
        isTransitioning = true;

        targetTime = 0;
        targetCamPoint = exteriorCamPoint;

        lightSwitch.TurnOff();
        uiManager.ShowInteriorPanel();
    }

    private void UpdateRoof()
    {
        if (!isTransitioning)
            return;

        roofDirector.time = Mathf.MoveTowards((float)roofDirector.time, (float)targetTime, Time.deltaTime);

        roofDirector.Evaluate();

        if (System.Math.Abs(roofDirector.time - targetTime) < 0.001)
        {
            roofDirector.time = targetTime;
            roofDirector.Evaluate();

            isTransitioning = false;
        }
    }

    private void UpdateCamera()
    {
        float t = 1f - Mathf.Exp(-cameraMoveSpeed * Time.deltaTime);

        mainCamera.position = Vector3.Lerp(mainCamera.position, targetCamPoint.position, t);

        mainCamera.rotation = Quaternion.Slerp(mainCamera.rotation, targetCamPoint.rotation, t);
    }

    public void FocusZone(Transform zoneCameraPoint)
    {
        if (zoneCameraPoint == null)
            return;

        isInteriorView = true;

        isTransitioning = true;

        targetTime = roofDirector.duration;

        targetCamPoint = zoneCameraPoint;

        lightSwitch.TurnOn();
    }
}