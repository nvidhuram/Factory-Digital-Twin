using UnityEngine;

// One CCTV camera in the factory.
// Drop the "CCTV Camera" prefab in the scene and a button for it appears in the UI by itself.
public class CctvPoint : MonoBehaviour
{
    [Tooltip("Optional. If set, the camera id comes from this asset.")]
    public CameraData data;
    public string cameraId = "CAM_01";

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

    // Called by this camera's button.
    public void OnIconClicked()
    {
        FindAnyObjectByType<ViewManager>().ShowCctv(this);   // move our view to this camera
        WebBridge.SendCameraFeedClick(CameraId);             // tell the web page to open the feed
    }
}
