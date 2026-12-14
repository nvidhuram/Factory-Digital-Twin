using System.Runtime.InteropServices;
using UnityEngine;

// Talks to the web page that hosts the WebGL build.
// The JavaScript side lives in Assets/Plugins/WebGL/WebBridge.jslib.
public static class WebBridge
{
#if UNITY_WEBGL && !UNITY_EDITOR
    // This function is written in JavaScript (the .jslib file).
    [DllImport("__Internal")]
    static extern void ON_CameraFeed_CLICK(string cameraId);
#endif

    public static void SendCameraFeedClick(string cameraId)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        ON_CameraFeed_CLICK(cameraId);
#else
        // In the Editor there is no web page, so just log it.
        Debug.Log($"ON_CameraFeed_CLICK({cameraId}): the web page would open this camera's stream (sent only in a WebGL build)");
#endif
    }
}
