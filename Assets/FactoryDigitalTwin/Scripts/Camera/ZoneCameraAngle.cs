using UnityEngine;

public class ZoneCameraAngle : MonoBehaviour
{
    [Header("Camera Information")]
    [SerializeField] private string cameraID = "CAM-01";

    [Header("Camera Angles")]
    [SerializeField, Range(-90f, 90f)]
    private float pitch = 25f;

    [SerializeField, Range(-180f, 180f)]
    private float yaw = 45f;

    public string CameraID => cameraID;

    private void Awake()
    {
        ApplyAngle();
    }

    private void OnValidate()
    {
        ApplyAngle();
    }

    public void ApplyAngle()
    {
        transform.localRotation =
            Quaternion.Euler(pitch, yaw, 0f);
    }
}