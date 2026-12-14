using UnityEngine;

// Settings + (dummy) device info for a CCTV camera, saved as an asset.
// Easiest way to make one: select a CCTV camera and press "Create Camera Data" in its Inspector.
// Dates are plain text (yyyy-MM-dd) because Unity cannot save a DateTime in an asset.
[CreateAssetMenu(menuName = "Factory/Camera Data")]
public class CameraData : ScriptableObject
{
    public string cameraId = "CAM_01";
    public string model = "DomeCam 4K";
    public string resolution = "3840x2160";
    public string firmwareVersion = "v1.0.0";
    public string installedDate = "2026-01-01";
    public string lastSoftwareUpdate = "2026-01-01";

    // One block of text for the UI.
    public string Summary() =>
        $"Model: {model}  ({resolution})\nFirmware: {firmwareVersion}\n" +
        $"Installed: {installedDate}\nLast update: {lastSoftwareUpdate}";
}
