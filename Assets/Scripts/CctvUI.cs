using UnityEngine;
using TMPro;

// The CCTV panel: camera details (from CameraData) and a VIEW FEED button that asks
// the web page to show this camera's stream (ON_CameraFeed_CLICK).
// Put it on the CCTV panel.
public class CctvUI : MonoBehaviour
{
    public TMP_Text overlineText;      // "CCTV · WAREHOUSE"
    public TMP_Text titleText;         // "CAM_03"
    public TMP_Text[] rowValues;       // Model, Resolution, Firmware, Installed, Last software update

    CctvPoint cctv;   // the camera we are showing

    public void SetCamera(CctvPoint newCctv)
    {
        cctv = newCctv;
        overlineText.text = "CCTV  ·  " + cctv.AreaName.ToUpper();
        titleText.text = cctv.CameraId;

        CameraData d = cctv.data;
        SetRow(0, d ? d.model : "-");
        SetRow(1, d ? d.resolution.Replace("x", " × ") : "-");
        SetRow(2, d ? d.firmwareVersion : "-");
        SetRow(3, d ? d.installedDate : "-");
        SetRow(4, d ? d.lastSoftwareUpdate : "-");
    }

    void SetRow(int index, string value)
    {
        if (index < rowValues.Length) rowValues[index].text = value;
    }

    // VIEW FEED button. In the Editor this only prints to the Console;
    // in a WebGL build the web page receives the event and can open the stream.
    public void OpenFeed()
    {
        if (cctv) WebBridge.SendCameraFeedClick(cctv.CameraId);
    }
}
