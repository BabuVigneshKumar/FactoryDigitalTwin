using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    [SerializeField] private GameObject interiorLights;

    private void Awake()
    {
        TurnOff();
    }

    public void TurnOn()
    {
        interiorLights.SetActive(true);
    }

    public void TurnOff()
    {
        interiorLights.SetActive(false);
    }
}