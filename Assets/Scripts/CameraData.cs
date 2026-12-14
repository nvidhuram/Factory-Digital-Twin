using UnityEngine;

// Optional settings for a CCTV camera, saved as an asset (Create > Factory > Camera Data).
// If a CctvPoint has no CameraData, it uses the id typed on the component instead.
[CreateAssetMenu(menuName = "Factory/Camera Data")]
public class CameraData : ScriptableObject
{
    public string cameraId = "CAM_01";
}
