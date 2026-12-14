# Factory Digital Twin

An interactive digital twin of a factory built in Unity for WebGL. You can view the plant from outside, lift the roof to look inside, focus on individual zones, switch between CCTV cameras and open a live data dashboard.

**▶ Play in the browser:** https://nvidhuram.github.io/Factory-Digital-Twin/ (desktop Chrome, Edge or Firefox; the first load downloads about 30 MB)

![Home view](Images/home.png)

## Setup and build

**Requirements**
- Unity **6000.7.0f1** (Unity 6), with the **WebGL Build Support** module
- Universal Render Pipeline 17.7, Cinemachine 3 and Timeline. These are already in `Packages/manifest.json`, so Unity installs them when the project first opens.

**Run in the Editor**
1. Clone the repo and open the folder in Unity Hub (*Add > Add project from disk*).
2. Open `Assets/Scenes/Factory Twin.unity`.
3. Press **Play**. The weather is fetched live, so an internet connection is needed for it. Without one, the UI shows "Offline".

**Build for WebGL**
1. Go to *File > Build Profiles*, select **Web** and click **Switch Platform**.
2. Make sure `Factory Twin` is the only scene ticked in the scene list.
3. Click **Build**, or **Build And Run**. Serve the output folder from a web server, because WebGL builds don't run from `file://`.

The hosted version in `docs/` is a release build with **Gzip** compression and **Decompression Fallback** on, because GitHub Pages can't send compression headers.

**Listening for the CCTV feed event in the web page**

The **VIEW FEED** button on the CCTV panel sends `ON_CameraFeed_CLICK` with the camera id. The host page can handle it in either of two ways:

```html
<script>
  // Option 1: a global function
  window.ON_CameraFeed_CLICK = function (cameraId) { console.log("Open stream for", cameraId); };

  // Option 2: a DOM event
  window.addEventListener("ON_CameraFeed_CLICK", e => console.log("Open stream for", e.detail));
</script>
```

The event is also always logged to the browser console. In the Editor, it is written to the Unity Console instead.

## Features

| Area | What it does |
|---|---|
| **Exterior / interior views** | The Home view shows the building. **Interior** lifts the roof (a Timeline animation), turns on the interior lights and moves to an overhead camera. Cinemachine blends smoothly between views. |
| **Zones** | Assembly, Inspection, Packaging and Storage. Each zone has its own camera angle and a panel with supervisor, shift, area, capacity, last safety check, a live occupancy ring and a 24 h footfall chart. |
| **CCTV** | Cameras are grouped by area (Entrance, Assembly Floor, Warehouse, Loading Dock, Offices). Each one shows its model, resolution, firmware and install/update dates, plus a VIEW FEED button for the web page. Switching between cameras fades to black and cuts, like a real CCTV monitor, so the view never flies through walls. |
| **Dashboard** | A full-screen overview with KPIs (units, people on site, temperature, cameras live), the hourly output trend, a zone occupancy table and camera health tiles. It refreshes every 2 seconds. |
| **Live weather** | Temperature, humidity and conditions for the factory location come from the free Open-Meteo API (no key needed) and refresh every 15 minutes. |
| **Sound** | A soft ambient background loop, hover and click sounds on every button, and a soft whoosh on smooth camera moves (the CCTV fade-cut is silent). Music and SFX run through an AudioMixer, and a speaker button in the top bar mutes everything (the choice is remembered). |
| **UI** | Frosted-glass panels, a collapsible side menu, hover/pressed/active button states, a live clock and the Inter font. |

![Interior](Images/interior.png)
![Zone](Images/zone.png)
![CCTV](Images/cctv.png)
![Dashboard](Images/dashboard.png)

## Implementation overview

My aim was to keep every script small and easy to read, and to make the scene **data-driven**. Adding a zone or camera should be a drag-and-drop job, not a code change.

**Architecture**

```
Zone / CctvPoint ──register──► FactoryRegistry ──Changed──► ButtonList ──► MenuButton
                                                                              │ click
UI buttons ──────────────────────────────────────────────────────────► ViewManager
     ViewManager ─► RoofController (Timeline) · Cinemachine camera · panels · ZoneUI / CctvUI · ScreenFader
WeatherService ─► OverviewUI          CctvUI "View feed" ─► WebBridge ─► WebBridge.jslib ─► web page
```

**Key technical decisions**

- **Self-registering registry.** `Zone` and `CctvPoint` add themselves to a static `FactoryRegistry` in `OnEnable` and remove themselves in `OnDisable`. The registry fires a `Changed` event, and `ButtonList` rebuilds its buttons from it. No list is maintained by hand, and a **Show In UI** checkbox hides a button without disabling the object.
- **One view controller.** `ViewManager` is the only place that changes the view. It moves the roof, switches the active Cinemachine camera (enable one, disable the rest, and the Brain blends), shows the right panel and fires `Changed` so the active button highlights itself.
- **ScriptableObject data.** `ZoneData` and `CameraData` hold each object's details, and `CameraArea` assets define the CCTV areas. Inspector buttons create a pre-filled asset for a camera or zone in one click, and an **Area** dropdown, including a "New area..." option, assigns cameras to areas. Renaming an area asset updates every camera and list header that uses it.
- **No `Update()`.** Periodic work uses `InvokeRepeating` (every 1–3 s), and animations (roof, menu, fade) use coroutines that run only while something is moving. Nothing runs every frame while the scene is idle.
- **Timeline roof.** The roof-lift Timeline is played forwards to open and stepped backwards by a coroutine to close. The Animator sits on the parent model and animates only the child `Roof_Control` position, so the roof's imported rotation is kept.
- **Cut between CCTV cameras.** A Cinemachine blend moves the camera in a straight line, which passed through walls. For CCTV-to-CCTV switches, `ScreenFader` fades to black, and `ViewManager` answers `CinemachineCore.GetBlendOverride` with a one-off **Cut**. All other transitions still blend.
- **Web bridge.** `WebBridge.cs` calls a `.jslib` plugin in WebGL builds, which calls a page function if one is defined and always dispatches a DOM event. In the Editor it only logs, so the same code runs everywhere.
- **Frosted-glass UI.** A small custom UI shader samples URP's Opaque Texture (already downsampled) at 9 points and tints it, instead of a full-screen blur pass. The Canvas is Screen Space - Camera at the near plane, and the shader uses `ZTest Always`, so 3D geometry never cuts through the panels.

## Adding content

- **Zone:** drag `Assets/Prefabs/Zone.prefab` into the scene, set its name and capacity, and adjust its camera with the pitch/yaw/distance fields. A button appears automatically. Optionally click **Create Zone Data**.
- **CCTV camera:** drag in `Assets/Prefabs/CCTV Camera.prefab`, set its id, pick an **Area** and aim the camera. Click **Create Camera Data** to generate its details asset.
- **Area:** pick **New area...** in any camera's Area dropdown, or *Create > Factory > Camera Area*. `sortOrder` controls the list order.

## Audio credits

All sounds in `Assets/Audio` are original. I synthesised them with a small Python script (NumPy/SciPy), so there are no third-party licences. They are imported as compressed Vorbis to keep the WebGL build small. Browsers block sound until the first click; Unity's WebGL player resumes audio automatically after it.

`SCRIPTS_GUIDE.md` explains every script and function in detail.

## A note on tools

AI tools were used to speed up parts of the scripting and the UI mockups. The architecture, design decisions and integration were mine.
