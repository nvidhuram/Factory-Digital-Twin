using UnityEngine;
using TMPro;

// The "brain" of the app. It remembers which view we are in
// (Home, Interior, Zone or CCTV) and switches cameras + UI panels.
// Put it on the GameManager object.
public class ViewManager : MonoBehaviour
{
    public enum View { Home, Interior, Zone, Cctv }

    public View CurrentView { get; private set; }

    [Header("Cinemachine cameras (only one is switched on at a time)")]
    public GameObject homeCamera;
    public GameObject interiorCamera;

    [Header("UI panels")]
    public GameObject overviewPanel;
    public GameObject interiorPanel;
    public GameObject zonePanel;
    public GameObject cctvPanel;
    public TMP_Text cctvTitleText;     // shows which CCTV camera we are looking through

    [Header("Other parts")]
    public RoofController roof;
    public ZoneUI zoneUI;

    GameObject activeCamera;   // the camera that is on right now

    void Start()
    {
        ShowHome();
    }

    // Home button: roof closes, exterior camera, overview UI.
    public void ShowHome()
    {
        CurrentView = View.Home;
        roof.Close();
        SwitchCamera(homeCamera);
        ShowPanel(overviewPanel);
    }

    // Interior button: roof lifts, lights turn on, interior UI.
    public void ShowInterior()
    {
        CurrentView = View.Interior;
        roof.Open();
        SwitchCamera(interiorCamera);
        ShowPanel(interiorPanel);
    }

    // Called by a Zone (from a UI button) to focus that zone.
    public void ShowZone(Zone zone)
    {
        CurrentView = View.Zone;
        roof.Open();                 // we must see inside
        SwitchCamera(zone.zoneCamera);
        ShowPanel(zonePanel);
        zoneUI.SetZone(zone);
    }

    // Called by a CctvPoint to look through that CCTV camera.
    public void ShowCctv(CctvPoint cctv)
    {
        CurrentView = View.Cctv;
        roof.Open();
        SwitchCamera(cctv.cctvCamera);
        ShowPanel(cctvPanel);
        cctvTitleText.text = "CCTV  " + cctv.CameraId;
    }

    // Turn the old camera off and the new one on.
    // Cinemachine Brain (on Main Camera) then blends smoothly between them.
    void SwitchCamera(GameObject newCamera)
    {
        if (activeCamera == newCamera) return;
        if (activeCamera != null) activeCamera.SetActive(false);
        newCamera.SetActive(true);
        activeCamera = newCamera;
    }

    // Hide every panel, then show just the one we want.
    void ShowPanel(GameObject panel)
    {
        overviewPanel.SetActive(panel == overviewPanel);
        interiorPanel.SetActive(panel == interiorPanel);
        zonePanel.SetActive(panel == zonePanel);
        cctvPanel.SetActive(panel == cctvPanel);
    }
}
