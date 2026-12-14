using UnityEngine;
using Unity.Cinemachine;

// The "brain" of the app. It remembers which view we are in
// (Home, Interior, Zone or CCTV) and switches cameras + UI panels.
// Put it on the GameManager object.
public class ViewManager : MonoBehaviour
{
    public enum View { Home, Interior, Zone, Cctv }

    public View CurrentView { get; private set; }
    public Object CurrentTarget { get; private set; }   // the Zone or CctvPoint we look at (null for Home/Interior)

    // "The view changed". Buttons listen to this to show which one is active.
    public event System.Action Changed;

    [Header("Cinemachine cameras (only one is switched on at a time)")]
    public GameObject homeCamera;
    public GameObject interiorCamera;

    [Header("UI panels")]
    public GameObject overviewPanel;
    public GameObject interiorPanel;
    public GameObject zonePanel;
    public GameObject cctvPanel;

    [Header("Other parts")]
    public RoofController roof;
    public ZoneUI zoneUI;
    public CctvUI cctvUI;
    public ScreenFader fader;   // fade to black between two CCTV cameras
    public AudioManager audioManager;

    bool cutNextBlend;          // true = the next camera change is a hard cut, not a blend

    GameObject activeCamera;   // the camera that is on right now

    void Start()
    {
        ShowHome();
    }

    // Cinemachine asks this before every blend. We answer "Cut" once when asked to.
    void OnEnable() => CinemachineCore.GetBlendOverride = BlendOverride;
    void OnDisable() => CinemachineCore.GetBlendOverride = null;

    CinemachineBlendDefinition BlendOverride(ICinemachineCamera from, ICinemachineCamera to,
                                             CinemachineBlendDefinition normal, Object owner)
    {
        if (!cutNextBlend) return normal;
        cutNextBlend = false;
        return new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0);
    }

    // Home button: roof closes, exterior camera, overview UI.
    public void ShowHome()
    {
        fader.Clear();
        roof.Close();
        SwitchCamera(homeCamera);
        ShowPanel(overviewPanel);
        SetView(View.Home, null);
    }

    // Interior button: roof lifts, lights turn on, interior UI.
    public void ShowInterior()
    {
        fader.Clear();
        roof.Open();
        SwitchCamera(interiorCamera);
        ShowPanel(interiorPanel);
        SetView(View.Interior, null);
    }

    // Called by a Zone (from a UI button) to focus that zone.
    public void ShowZone(Zone zone)
    {
        fader.Clear();
        roof.Open();                 // we must see inside
        SwitchCamera(zone.zoneCamera);
        ShowPanel(zonePanel);
        zoneUI.SetZone(zone);
        SetView(View.Zone, zone);
    }

    // Called by a CctvPoint to look through that CCTV camera.
    // From another CCTV camera a blend would fly through walls, so we fade to black,
    // cut, and fade back in (like a real CCTV monitor). From anywhere else we blend as usual.
    public void ShowCctv(CctvPoint cctv)
    {
        if (CurrentView == View.Cctv && cctv != CurrentTarget)   // same camera again: nothing to fade
        {
            audioManager.PlayCctvSwitch();
            fader.FadeThrough(() => { cutNextBlend = true; OpenCctv(cctv); });
        }
        else
        {
            fader.Clear();
            OpenCctv(cctv);
        }
    }

    void OpenCctv(CctvPoint cctv)
    {
        roof.Open();
        SwitchCamera(cctv.cctvCamera);
        ShowPanel(cctvPanel);
        cctvUI.SetCamera(cctv);
        SetView(View.Cctv, cctv);
    }

    // Remember where we are and tell the buttons, so the right one lights up.
    void SetView(View view, Object target)
    {
        CurrentView = view;
        CurrentTarget = target;
        Changed?.Invoke();
    }

    // Turn the old camera off and the new one on.
    // Cinemachine Brain (on Main Camera) then blends smoothly between them.
    void SwitchCamera(GameObject newCamera)
    {
        if (activeCamera == newCamera) return;
        // A smooth blend gets a soft whoosh. Not at start-up, and not for the CCTV cut (it has its own sound).
        if (activeCamera != null && !cutNextBlend) audioManager.PlayCameraMove();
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
