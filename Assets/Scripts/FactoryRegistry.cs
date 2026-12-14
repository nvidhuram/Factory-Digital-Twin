using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// A tiny "phone book" of every Zone and CCTV camera that is currently in the scene.
// Zones and cameras add themselves when they switch on (OnEnable) and remove themselves
// when they switch off (OnDisable). The UI listens to Changed and rebuilds its buttons.
// [AutoStaticsCleanup] makes Unity empty these lists when Play mode starts (Unity 6.7 asks for it).
[AutoStaticsCleanup]
public static partial class FactoryRegistry
{
    public static readonly List<Zone> Zones = new List<Zone>();
    public static readonly List<CctvPoint> Cameras = new List<CctvPoint>();

    // "Something in the lists changed". UI scripts subscribe to this.
    public static event Action Changed;

    public static void NotifyChanged() => Changed?.Invoke();
}
