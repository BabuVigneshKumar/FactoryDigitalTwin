using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject interiorPanel;
    //[SerializeField] private GameObject zonePanel;

    private void Awake()
    {
        ShowHomePanel();
    }

    public void ShowHomePanel()
    {
        homePanel.SetActive(true);
        interiorPanel.SetActive(false);
        //zonePanel.SetActive(false);
    }

    public void ShowInteriorPanel()
    {
        homePanel.SetActive(false);
        interiorPanel.SetActive(true);
        //zonePanel.SetActive(false);
    }
}