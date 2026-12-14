using UnityEngine;

// One CCTV camera in the factory.
// Drop the "CCTV Camera" prefab in the scene and a button for it appears in the UI by itself.
public class CctvPoint : MonoBehaviour
{
    [Tooltip("Optional. If set, the camera id comes from this asset.")]
    public CameraData data;
    public string cameraId = "CAM_01";

    [Tooltip("Which part of the factory this camera watches. The camera list is grouped by area.")]
    public CameraArea area;

    [Tooltip("Untick to hide this camera's button (e.g. under maintenance). The camera keeps working.")]
    public bool showInUI = true;

    public GameObject cctvCamera;   // Cinemachine camera (with ZoneCameraAngle) at this CCTV spot

    public string CameraId => data ? data.cameraId : cameraId;

    void OnEnable()
    {
        FactoryRegistry.Cameras.Add(this);
        FactoryRegistry.NotifyChanged();
    }

    void OnDisable()
    {
        FactoryRegistry.Cameras.Remove(this);
        FactoryRegistry.NotifyChanged();
    }

    void OnValidate()
    {
        if (Application.isPlaying) FactoryRegistry.NotifyChanged();
    }

    public string AreaName => area ? area.displayName : "Unassigned";

    // Called by this camera's button: move our view to this camera.
    // (The web stream opens from the VIEW FEED button in the CCTV panel.)
    public void OnIconClicked()
    {
        FindAnyObjectByType<ViewManager>().ShowCctv(this);
    }
}
