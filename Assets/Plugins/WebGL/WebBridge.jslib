mergeInto(LibraryManager.library, {
  // Called from C# (WebBridge.cs). Unity passes strings as pointers,
  // so UTF8ToString turns it back into normal text.
  ON_CameraFeed_CLICK: function (cameraIdPtr) {
    var cameraId = UTF8ToString(cameraIdPtr);
    console.log("ON_CameraFeed_CLICK", cameraId);   // for now: just show it in the browser console
    // If the page defined window.ON_CameraFeed_CLICK, call it...
    if (typeof window.ON_CameraFeed_CLICK === "function") {
      window.ON_CameraFeed_CLICK(cameraId);
    }
    // ...and always fire a DOM event the page can listen for.
    window.dispatchEvent(new CustomEvent("ON_CameraFeed_CLICK", { detail: cameraId }));
  }
});
