# Factory Digital Twin: how the scripts work

All scripts are in `Assets/Scripts`, plus one JavaScript file in `Assets/Plugins/WebGL`.
They compile with zero errors and zero warnings in Unity 6000.7.

**No script uses `Update()`.** Things that change on a timer use `InvokeRepeating` (Zone, ZoneUI,
OverviewUI), the roof uses a coroutine that only runs while it moves, and the weather uses a
coroutine that sleeps 15 minutes between requests.

## The big picture

```
UI buttons ──► ViewManager ──► switches Cinemachine cameras (only one ON at a time)
                   │      └──► shows one UI panel, hides the others
                   └─────────► RoofController (roof Timeline forwards/backwards + lights)

Zone / CctvPoint ──(OnEnable/OnDisable)──► FactoryRegistry ──Changed──► ButtonList (makes the buttons)
Zone (mock data) ──► ZoneUI (slider, peak hour, bar graph)
FactoryRegistry.Zones ──► OverviewUI ◄── WeatherService (Open-Meteo)
CctvPoint ──► ViewManager.ShowCctv + WebBridge ──► WebBridge.jslib ──► web page
```

**Key idea for the cameras:** every view has its own Cinemachine Camera object. The
ViewManager turns the old one off and the new one on. The **Cinemachine Brain** on Main Camera
notices and blends smoothly between them, so we never write any camera-movement code.

---

## ViewManager.cs (on `GameManager`)

The "brain". It knows which of the 4 views we are in, stored in an `enum`
(a list of named choices): `Home, Interior, Zone, Cctv`.

| Function | What it does |
|---|---|
| `Start()` | Unity calls this once when the game starts. We open the Home view. |
| `ShowHome()` | Closes the roof, turns on the home (exterior) camera, shows the overview panel. Hook your **Home** button to this. |
| `ShowInterior()` | Opens the roof (lights come on), interior camera, interior info panel. Hook your **Interior** button to this. |
| `ShowZone(Zone zone)` | Opens the roof, switches to *that zone's* camera, shows the zone panel and tells `ZoneUI` which zone to display. Called by `Zone.Focus()`. |
| `ShowCctv(CctvPoint cctv)` | Opens the roof, switches to that CCTV camera, shows the CCTV panel and tells `CctvUI` which camera to display. Called by `CctvPoint.OnIconClicked()`. |
| `SetView(view, target)` | Remembers the view (`CurrentView`) and the Zone / CctvPoint we look at (`CurrentTarget`), then fires the `Changed` event. Every `MenuButton` listens and checks "is that me?" to light up. |
| `SwitchCamera(GameObject)` | Turns the current camera object off and the new one on. Cinemachine does the smooth blend. |
| `ShowPanel(GameObject)` | Hides all 4 panels except the one passed in. `panel == overviewPanel` is `true` only for the matching panel, so `SetActive` turns just that one on. |

## RoofController.cs (on `Roof_Control`)

Plays the roof-lift Timeline (`Assets/Animations/RoofLift.playable`, lifts the roof 60 m in 2 s).
**Why the Animator is on `factory_` and not on `Roof_Control`:** Timeline treats the object that
owns the Animator as the "root" and overwrites its rotation with the track offset (0,0,0). That
flattened the roof's real rotation (-89.98 on X, scale 100, from the FBX) and stood it up like a
wall. So the Animator lives on the parent `factory_`, and the clip `RoofLift.anim` animates only
the **position** of the child path `Roof_Control`. Its rotation and scale are never touched.
A Timeline can't play **backwards** by itself, so instead of `director.Play()` we move the
Timeline's clock ourselves in a **coroutine**. The coroutine only exists while the roof is
moving, so when the roof is still it costs nothing (an `Update()` would run every frame forever).

| Function | What it does |
|---|---|
| `Start()` | Prepares the Timeline (`RebuildGraph`), puts it at time 0 (roof closed), applies that pose (`Evaluate`), and turns the lights off. |
| `Open()` | Turns the interior lights (`lightSwitch`) on and moves the Timeline to its end (roof up). |
| `Close()` | Moves the Timeline back to 0 (roof down). |
| `MoveTo(target)` | Stops any roof animation already running (e.g. you press Home while it is still opening) and starts a new one. |
| `Animate(target)` | The coroutine. Each frame it adds or subtracts `Time.deltaTime` from the Timeline time without overshooting, shows that pose (`Evaluate`), then `yield return null` waits for the next frame. When it reaches 0 it also turns the lights off. |

## ZoneCameraAngle.cs (on each zone / CCTV Cinemachine camera)

Aims a camera with two angles: **pitch** (look up/down, positive = down) and **yaw**
(turn left/right). If **distance** is above 0, the camera also circles its **parent** at that
distance. The Zone prefab uses this (the zone is the parent), so you just move the zone and
dial pitch / yaw / distance. CCTV cameras use distance 0, so they only turn in place.

| Function | What it does |
|---|---|
| `OnValidate()` | Unity calls this whenever you change a value in the Inspector, so the camera moves live while you drag the slider. |
| `Awake()` | Applies the angle when the game starts. |
| `Apply()` | `Quaternion.Euler(pitch, yaw, 0)` turns the two angles into a rotation. With a distance, it then places the camera `distance` metres behind the parent along that view direction. |

`[ExecuteAlways]` lets it run in the Editor too (not only in Play mode).

## FactoryRegistry.cs (no GameObject, a static class)

A tiny "phone book" of every Zone and CCTV camera that is switched on in the scene.

| Member | What it does |
|---|---|
| `Zones`, `Cameras` | The two lists. Zones and cameras add/remove themselves; nobody fills them by hand. |
| `Changed` | An event: "something in the lists changed". `ButtonList` listens to it. |
| `NotifyChanged()` | Fires `Changed`. Called when something joins, leaves, or its *Show In UI* box changes. |

`static` means there is only one, shared by everyone. `[AutoStaticsCleanup]` tells Unity 6.7 to
empty the lists when Play mode starts (otherwise old entries could survive between runs).

## ZoneData.cs / CameraData.cs (ScriptableObjects, in `Assets/Data`)

Settings and (dummy) details saved as **assets** instead of on a scene object. Useful when the
same setup is shared by several scenes, or edited without opening the scene. If a Zone / CCTV
camera has no data asset, it simply uses the values typed on its own component.

- `CameraData`: camera id, model, resolution, firmware version, installed date, last software update.
- `ZoneData`: zone name, capacity, supervisor, shift, area (m²), created date, last safety inspection.
- `Summary()` on each turns the fields into the few lines of text shown in the CCTV / Zone panel.

Dates are stored as text (`yyyy-MM-dd`) because Unity can't save a `DateTime` inside an asset.

**Making one:** select a CCTV camera (or Zone) and press **Create Camera Data** (or **Create Zone
Data**) at the bottom of its Inspector. Works with several selected at once.

## Editor/DataAssetUtility.cs + Editor/DataAssetEditors.cs (Editor only)

**Area dropdown (new):** the CCTV camera Inspector shows **Area** as a dropdown with
*Unassigned*, every CameraArea asset (by sort order) and *New area...*. It works on several
selected cameras at once. `DrawPropertiesExcluding` draws the normal fields except `area`;
`AreaDropdown` finds all areas with `AssetDatabase.FindAssets("t:CameraArea")` and writes the
pick through a `SerializedProperty`, which gives Undo and prefab-instance saving for free.
`DataAssetUtility.CreateCameraArea()` makes the new asset for *New area...*.


Scripts inside a folder called `Editor` only run in the Unity Editor and are left out of the
WebGL build, so tools like this cost the game nothing.

| Function | What it does |
|---|---|
| `CctvPointEditor` / `ZoneEditor` | `[CustomEditor(typeof(...))]` replaces the Inspector of that component. `DrawDefaultInspector()` draws the normal fields, then `GUILayout.Button` adds the button underneath. `targets` = every selected object. |
| `CreateCameraData(camera)` | Makes `Assets/Data/Camera_<cameraId>.asset`, copies the id in, fills dummy data, puts it in the camera's **Data** field, and renames the GameObject to the camera id. |
| `CreateZoneData(zone)` | Same for zones: `Zone_<zoneName>.asset`, with the zone's name and capacity; the GameObject is renamed to the zone name. |
| `Rename(go, name)` | `Undo.RecordObject` + `go.name = name`, so the Hierarchy matches the id (Ctrl+Z undoes it). |
| `FillDummy(...)` | Today's date for the dates, plus realistic random values (camera model, resolution, firmware `v3.4.12`, supervisor, shift, area). |
| `CreateAsset<T>(name)` | `ScriptableObject.CreateInstance` + `AssetDatabase.CreateAsset`. `GenerateUniqueAssetPath` adds " 1", " 2"... if that name is already taken, so nothing is overwritten. |
| `Assign(...)` | `Undo.RecordObject` first (so **Ctrl+Z** works), then sets the field, `SetDirty` (so Unity saves it), and `RecordPrefabInstancePropertyModifications` (so a prefab instance keeps the change instead of reverting to the prefab). Finally it flashes the new asset in the Project window. |

## Zone.cs (Zone prefab, children of `Zones`)

Holds a zone's name, capacity and camera, and **makes up mock data**.

| Function / property | What it does |
|---|---|
| `data` | Optional `ZoneData` asset. |
| `showInUI` | *Show In UI* tick box. Untick to hide the zone's button; the zone keeps working. |
| `ZoneName`, `Capacity` | Use these instead of the fields: they return the asset's value if there is an asset, otherwise the component's (`data ? a : b` means "if data exists use a, else b"). |
| `Occupancy` | People in the zone right now (read-only from outside). |
| `HourlyFootfall` | 24 numbers: people per hour from 00:00 to 23:00. |
| `OnEnable()` | Unity calls this when the zone switches on: it adds itself to `FactoryRegistry.Zones` and tells the UI. |
| `OnDisable()` | When it switches off or is deleted: removes itself and tells the UI, so the button disappears. |
| `OnValidate()` | Runs when you edit a value in the Inspector. In Play mode it tells the UI, so ticking *Show In UI* updates the buttons at once. |
| `Start()` | Fills `HourlyFootfall` with random numbers (busy 08:00-18:00, quiet at night), picks a starting occupancy, then uses `InvokeRepeating` to call `UpdateOccupancy` every 3 seconds. |
| `UpdateOccupancy()` | Changes occupancy by a random -3..+3 and keeps it between 0 and capacity (`Mathf.Clamp`). Makes the dashboard feel live. |
| `PeakHour()` | Loops over the 24 hours and returns the one with the biggest footfall. |
| `Focus()` | Called by the zone's button: finds the ViewManager and asks it to show this zone. |

## ZoneUI.cs (on the Zone panel)

| Function | What it does |
|---|---|
| `SetZone(Zone)` | Remembers which zone to show. Writes the title, colours the dot, ring and chart with the zone's colour (`UITheme.ZoneColor`), fills the 5 detail rows from its `ZoneData`, writes the peak hour, gives the 24 footfall numbers to the area chart, and refreshes occupancy straight away. |
| `SetRow(index, value)` | Writes one value into the detail rows (Supervisor, Shift, Area, Capacity, Last safety check). |
| `OnEnable()` / `OnDisable()` | Unity calls these when the panel is shown / hidden. They start and stop a once-a-second `RefreshOccupancy` (occupancy only changes every 3 s, so every frame would be wasted work). |
| `RefreshOccupancy()` | occupancy / capacity = a fraction 0..1. It goes into the ring (`Image.fillAmount` on a *Filled, Radial 360* image draws that much of the circle), the "50%" text, the slider and the "30 / 60 people" text. |

## CctvUI.cs (on the CCTV panel)

| Function | What it does |
|---|---|
| `SetCamera(CctvPoint)` | Remembers the camera, writes "CCTV · WAREHOUSE" (its area) above the title and the camera id as the title, and fills the 5 detail rows (Model, Resolution, Firmware, Installed, Last software update) from its `CameraData`. |
| `OpenFeed()` | The **VIEW FEED** button. Sends `ON_CameraFeed_CLICK` with the camera id to the web page (through `WebBridge`). In the Editor it only prints a line in the Console; in a WebGL build the browser console logs it too and the page gets the event. |

There is no live preview any more: Unity has no stream to show, so the web page opens it.
Clicking a camera button only moves the view; the web event comes from VIEW FEED alone.

## AudioManager.cs (on GameManager)

Two AudioSources: **music** loops `ambient_loop`, **sfx** plays short effects with `PlayOneShot`
(effects can overlap on one source). Both go through `Assets/Audio/Sound.mixer`, which has
**Music** and **SFX** groups, so you can change each volume in Window > Audio > Audio Mixer.

| Function | What it does |
|---|---|
| `Start()` | Starts the music. In a browser, sound is blocked until the first click; Unity's WebGL player waits for that click and then plays it. |
| `PlayClick()` / `PlayHover()` | Button sounds (called by `UISound`). |
| `PlayCameraMove()` | Soft whoosh. `ViewManager.SwitchCamera` calls it for every smooth blend (not at start-up). |

## MuteButton.cs (speaker button in the top bar)

| Function | What it does |
|---|---|
| `Start()` | Reads the saved choice (`PlayerPrefs` key "muted") and applies it, so a muted app stays muted next time. |
| `Toggle()` | The button's On Click. Flips between muted and unmuted and saves the choice. |
| `Apply(muted)` | Sets `AudioListener.volume` (the master volume of the whole app, music and effects) to 0 or 1 and swaps the icon between `soundOn` and `soundOff`. |

## UISound.cs (next to every Button)

Implements `IPointerEnterHandler` (mouse over → hover sound) and `IPointerClickHandler`
(click → click sound). No code per button: the UI builder adds it to every button and to the
MenuButton prefab, so camera and zone buttons made at runtime get it too.
Disabled (non-interactable) buttons stay silent.

The sounds are original, made by `AgentScripts/make_sounds.py` (sine-wave pads, filtered
noise), and imported as Vorbis (compressed) for a small WebGL build.

## ScreenFader.cs (on Canvas/ScreenFade)

A black full-screen image with a CanvasGroup. It is the Canvas's first child, so it is drawn
**behind** the panels: the 3D view goes black, the UI stays readable.

| Function | What it does |
|---|---|
| `FadeThrough(action)` | Coroutine: fade to black (0.2 s), run `action` (switch the camera), wait one frame, fade back in. A new click during a fade cancels the old switch and carries on from the current darkness, so you always land on the last camera you clicked. |
| `Clear()` | Stops any fade and fades back to clear. Used when you leave CCTV in the middle of a fade. |

**Why:** a Cinemachine blend moves the camera in a straight line, so going from one CCTV camera
to another flew through walls. Now `ViewManager.ShowCctv` does: *from another CCTV camera* →
fade, then a hard **cut**; *from anywhere else* → the normal smooth blend. Home, Interior and
zones still blend smoothly.

**How the cut works:** `ViewManager` sets `CinemachineCore.GetBlendOverride`, a function
Cinemachine calls before every blend. Normally it returns the usual blend; when the
`cutNextBlend` flag is set it returns `Cut` once and clears the flag.

## CameraArea.cs (ScriptableObjects in `Assets/Data/Areas`)

One asset per part of the factory: **Entrance, Assembly Floor, Warehouse, Loading Dock, Offices**.

| Field | What it is |
|---|---|
| `displayName` | The name shown in the camera list header and on the CCTV panel. |
| `sortOrder` | Lower comes first in the list. |
| `icon` | Optional, not used yet. |

**Why a ScriptableObject?** An area is shared by many cameras. With an asset, every camera
points to the *same* object: rename "Warehouse" once and every camera and button follows.
A typed string would break on one typo; an `enum` would need a code change for every new area.
To add an area: right-click in `Assets/Data/Areas` > **Create > Factory > Camera Area**, or
pick **New area...** in a camera's Area dropdown.

## DashboardUI.cs (on the `Dashboard` overlay)

A full-screen page opened by the top bar **DASHBOARD** button, the overview **DASHBOARD** button
or the zone **VIEW DETAILS** button.

| Function | What it does |
|---|---|
| `Open()` / `Close()` | Show / hide the overlay (`SetActive`). |
| `OnEnable()` | Gives the output chart the hourly numbers from `OverviewUI`, builds the camera tiles, and starts `Refresh` every 2 s. `OnDisable()` stops it. |
| `Refresh()` | Writes the 4 KPIs, then rebuilds the zone table: one copy of the hidden `ZoneRow` template per zone, with its colour, name, occupancy bar, "people" and peak hour. |
| `BuildCameraTiles()` | One tile per camera: green **LIVE**, or grey **OFFLINE** if *Show In UI* is unticked (e.g. under maintenance). Also writes "14 / 14" cameras live. |
| `Clear(parent, template)` | Deletes the old copies but keeps the template. |

**Templates:** the rows are designed in the editor once (a hidden child), and the script copies
them with `Instantiate` and finds the parts by name with `transform.Find("Bar/Fill")`.
So you can restyle a row in the Inspector without touching code.

## OverviewUI.cs (on the Overview panel)

| Function | What it does |
|---|---|
| `Awake()` | Makes a mock "units per hour" curve (busy 06:00 to 21:00, quiet at night) and draws it in the *Output today* chart. |
| `OnEnable()` / `OnDisable()` | Start / stop calling `Tick` every 2 seconds while the overview panel is visible. |
| `Tick()` | Adds 1 to 4 units to today's count (fake production line), counts the people and writes the two KPI tiles. |
| `CountPeople(out people, out capacity)` | Adds up occupancy and capacity of every zone in `FactoryRegistry.Zones`. `static` so the Dashboard can use it too. `out` means the function hands back two numbers. |
| `SetWeather(...)` | Called by `WeatherService`; writes temperature, humidity and condition into the sensor rows and the top bar weather chip. |
| `UnitsProduced`, `HourlyOutput`, `Temperature` | Read-only for other scripts (`private set`): the Dashboard shows the same numbers. |

## WeatherService.cs (on `GameManager`)

Gets real weather from **Open-Meteo** (free, no API key) with `UnityWebRequest`.

| Function | What it does |
|---|---|
| `Response` / `Current` classes | Shaped exactly like the JSON Open-Meteo returns, so `JsonUtility.FromJson` can fill them in. Field names must match the JSON names (`temperature_2m` etc.). |
| `Start()` | Starts the `FetchLoop` coroutine. |
| `FetchLoop()` | A coroutine (a function that can pause with `yield` without freezing the game). Fetches, waits `refreshMinutes`, repeats forever. |
| `Fetch()` | Builds the URL, sends the request and waits for it. On failure shows "Offline". On success parses the JSON and sends the values to `OverviewUI.SetWeather`. `CultureInfo.InvariantCulture` makes sure the URL says `12.97`, not `12,97` on PCs set to other languages. |
| `CodeToText(int)` | Open-Meteo sends a number (WMO weather code, e.g. 3 = overcast). This turns it into a word like "Cloudy". |

## CctvPoint.cs (CCTV Camera prefab, children of `CCTV`)

| Function / property | What it does |
|---|---|
| `data`, `showInUI`, `CameraId` | Same idea as on Zone: optional `CameraData` asset, the *Show In UI* box (e.g. untick while a camera is under maintenance), and the id to use. |
| `OnEnable()` / `OnDisable()` / `OnValidate()` | Join / leave `FactoryRegistry.Cameras` and tell the UI, exactly like Zone. |
| `area`, `AreaName` | Which `CameraArea` the camera belongs to. `AreaName` is its display name, or "Unassigned" when empty. |
| `OnIconClicked()` | Called by the camera's button. Moves the view to this CCTV camera. (The web stream opens from the panel's VIEW FEED button.) |

## ButtonList.cs (on `ZoneButtons` / `CameraButtons` inside the panels)

Makes the zone and camera buttons by itself, from the `MenuButton` prefab.

| Function | What it does |
|---|---|
| `source` | Which list to show: `Zones` or `Cameras`. |
| `OnEnable()` | When the panel opens: start listening to `FactoryRegistry.Changed`, and build the buttons. |
| `OnDisable()` | When the panel closes: stop listening (a hidden panel doesn't need to rebuild). |
| `Rebuild()` | Deletes the old buttons, sorts the list, and adds one button for every entry whose *Show In UI* is ticked. Zones are alphabetical. Cameras are grouped: whenever the area changes from one camera to the next, a copy of `areaHeaderPrefab` ("WAREHOUSE") goes in first. |
| `CompareCameras(a, b)` | The sort rule for cameras: area `sortOrder` first, then area name, then camera id. Cameras with no area get `int.MaxValue` (the biggest int), so **Unassigned** is always last. |
| `AddButton(label, onClick, view, target, dotColor)` | `Instantiate` copies the `MenuButton` prefab into the container, `Setup` gives it its text, the Zone/CctvPoint it belongs to and its dot colour (zone colour, or green = live camera), and `onClick.AddListener` connects the click to `Focus()` / `OnIconClicked()`. |

There is no `Update()`: buttons are only rebuilt when something actually changes.

### Adding a zone or camera (no code, no wiring)

1. Drag `Assets/Prefabs/Zone.prefab` under `Zones` (or `CCTV Camera.prefab` under `CCTV`).
2. Move it to the right place. Set the name / capacity (or camera id), then press **Create Zone Data** / **Create Camera Data** in the Inspector.
3. Zone: set pitch / yaw / distance on its child `ZoneCamera`. CCTV: set pitch / yaw on `CctvCamera`.
4. Press Play: its button is already in the menu. Untick *Show In UI* to hide it, or untick the
   whole GameObject to remove it completely.

## MenuButton.cs (on the `MenuButton` prefab and the HOME / INTERIOR tabs)

Every button has three looks: **hover**, **pressed** and **active** (the one you are on now).

- *Hover* and *pressed* are Unity's own: the Button's **Transition = Color Tint**. The Image
  stays white and the Button's colour block (Normal / Highlighted / Pressed) *is* the colour.
- *Active* is ours. A camera button is active while we look through that camera; a zone button
  while that zone is shown; the HOME / INTERIOR tab while we are in that view.

| Function | What it does |
|---|---|
| `OnEnable()` | Finds the `ViewManager`, listens to its `Changed` event and checks its state once. Zone buttons also start a 1-second refresh of their occupancy bar. |
| `OnDisable()` | Stops listening (a hidden button does nothing). |
| `Setup(text, view, target, dotColor)` | Called by `ButtonList` right after copying the prefab. |
| `UpdateZoneBar()` | Zone buttons only: the thin bar at the bottom and "29/60" show live occupancy. |
| `Refresh()` | `active = view matches && (no target, or target is the one on screen)`. Active list items get a cyan-soft fill, a cyan outline and white text; active tabs get amber. Writing `button.colors` makes Unity re-apply the state immediately. |

`selectedColor` is set equal to normal on purpose: Unity's "Selected" means *keyboard focus*,
which sticks to the last clicked button. Our own *active* state is the one that matters.

## UITheme.cs + Assets/UI/UITheme.asset

A ScriptableObject holding every colour token from the design spec (glass, text, amber, cyan,
status colours). `Soft(colour, alpha)` makes the "-soft" versions (the same colour at 14-30%).
`ZoneColor(name)` gives Assembly cyan, Packaging amber, Inspection violet, Storage green, and a
muted grey for any new zone. Change a colour in the asset and the buttons follow at runtime.

## PanelMinimizer.cs (on `Canvas/Menu`)

The **–** button in each panel's header shrinks the whole side menu down into a small **MENU**
button in the bottom-left corner. Clicking **MENU** grows it back.

| Function | What it does |
|---|---|
| `Minimize()` / `Restore()` | Start the animation towards size 0 or size 1. |
| `Play(target)` | Stops a running animation first, so clicking twice quickly just turns around smoothly. |
| `Animate(target)` | A coroutine: each frame (`yield return null`) it moves a bit closer, with `SmoothStep` easing (slow, fast, slow). It starts from the *current* size, so it never jumps. Clicks are blocked while moving. At the end it shows the MENU button (minimised) or re-enables clicks (restored). |
| `SetSize(k)` | Scales the menu and fades it with its `CanvasGroup` (`alpha` fades every child at once). |

**Why it flies into the button:** `Menu` covers the whole screen and its **pivot is (0,0)**, the
bottom-left corner where the MENU button is. Scaling always shrinks towards the pivot.
`Time.unscaledDeltaTime` keeps it working even if the game is paused.

## AreaChart.cs (the footfall / output charts)

uGUI has no chart, so this is a tiny custom **Graphic** (the base class of Image and Text).

| Function | What it does |
|---|---|
| `SetValues(float[])` | Stores the numbers and calls `SetVerticesDirty()`, which asks Unity to rebuild the mesh once before the next draw. No Update. |
| `OnPopulateMesh(VertexHelper)` | Unity calls this to get the shape. For every value we add two vertices (one on the line, one on the bottom edge) and join neighbours with two triangles: that is the filled area. The top vertices use `areaAlpha` and the bottom ones alpha 0, so the GPU blends a fade-out gradient for free. Then a thin quad between each pair of points draws the line. |
| `Point(rect, max, i)` | Where value *i* sits: x spreads the values across the width, y = value / biggest value x height. |

## ClockText.cs (top bar clock)

Writes the time ("16:08:06") on its own text and the date ("MON 14 DEC 2026") on `dateText`,
once a second with `InvokeRepeating` while visible.

## UI always on top

- The canvas is *Screen Space - Camera* at **plane distance 0.12**, just past the camera's near
  clip plane (0.1). Anything closer than 0.1 is not drawn by the camera at all, so no 3D object
  can get between the camera and the UI.
- The glass shader uses `ZTest Always`, so panels never test against the scene's depth.
- The blur keeps working because it is still the same camera drawing the UI.

## WebBridge.cs + Plugins/WebGL/WebBridge.jslib

How C# talks to the browser page.

- `[DllImport("__Internal")] extern void ON_CameraFeed_CLICK(string)` says "this function is
  written somewhere else" (in the `.jslib`). It only exists in a WebGL build, so it is wrapped
  in `#if UNITY_WEBGL && !UNITY_EDITOR`.
- `SendCameraFeedClick(id)` calls it in WebGL; in the Editor it just prints a log line, so
  nothing breaks while you test.
- In the `.jslib`, `UTF8ToString` turns Unity's string back into JavaScript text. It then calls
  `window.ON_CameraFeed_CLICK(id)` if the page defines it, and also fires a
  `ON_CameraFeed_CLICK` browser event. In the page you can use either:

```js
window.ON_CameraFeed_CLICK = id => console.log("open feed", id);
// or
window.addEventListener("ON_CameraFeed_CLICK", e => console.log("open feed", e.detail));
```

---

## UIFrostedGlass.shader (Assets/Shaders) + UIFrostedGlass.mat (Assets/Materials)

The blurred "frosted glass" background of the top bar and the 4 side panels. It is my own
shader, written for this project, so it has no licence to worry about. It is a very cheap blur:

1. **URP already has a copy of the 3D scene.** With *Opaque Texture* ticked in the URP asset,
   URP copies the rendered scene into `_CameraOpaqueTexture` before drawing transparent things.
   It is stored at half resolution (*Opaque Downsampling = 2x Bilinear*), which is already a
   free bit of blur. I ticked this on the Mobile URP asset (WebGL uses it); PC had it on already.
2. **The Canvas is "Screen Space - Camera"** (Main Camera, plane distance 0.12), so the UI is drawn
   *by the camera, after* that copy exists. A Screen Space - Overlay canvas could not see it.
3. **The fragment shader** reads the scene texture at 9 points in a 3x3 grid around each panel
   pixel and averages them (a box blur). 9 reads per pixel, only on pixels the panels cover:
   much cheaper than a full-screen blur. `Blur Size` on the material spreads the 9 points
   further apart (more blur, same cost).
4. **Tint:** the result is mixed with the Image's Color. The Color's **alpha is the tint
   strength** (0 = clear blurred glass, 1 = solid colour). The panels use 0.72.
5. The sprite's alpha is kept, so the rounded corners still work.

Note: the opaque texture only contains solid (opaque) objects, which is everything in this scene.

## 360 background (skybox)

`Assets/Textures/FactorySky_360.jpg` is a 4096x2048 **equirectangular** image (a 360 photo laid
flat: left/right edges join up, top row = straight up, bottom row = straight down, middle row =
horizon). It was generated for this project by `AgentScripts/make_skybox.py`, in the same
low-poly look as the factory: blue sky gradient, flat cartoon clouds, a sun, hazy far mountains,
green hills with a triangle tree line, a few distant warehouses and chimneys, and plain fields
below the horizon. No licence issues, ~0.5 MB.

How it is used:
- **Texture import:** no mipmaps (prevents a thin seam where the image wraps), wrap U = Repeat,
  wrap V = Clamp, compressed.
- **Material** `Assets/Materials/FactorySky.mat` uses Unity's built-in `Skybox/Panoramic`
  shader (Mapping = Latitude Longitude, 360 degrees). Set in *Window > Rendering > Lighting >
  Environment > Skybox Material*.
- **Sun:** painted where the Directional Light (rotation 50, 330) actually shines from, so
  shadows and the painted sun agree. The light was tinted slightly warm to match.
- **Ambient light:** *Gradient* (sky / horizon / ground colours picked from the image). It needs
  no lighting bake, which keeps WebGL simple.
- **Fog:** light linear fog (70-300 m) in the horizon haze colour, so distant ground fades
  towards the panorama.
- **Home camera** was lowered (pitch 16, FOV 50) so the horizon and hills are visible.

To regenerate the image (e.g. a different seed or colours): `python AgentScripts/make_skybox.py Assets/Textures/FactorySky_360.jpg`.

## UI style (from UI_SPEC.md)

- **Font:** **Inter** Regular / Medium / Bold everywhere (data values use Inter Medium), sizes
  from the approved mockup (body 15, labels 12, buttons 14, panel titles 24, big numbers 30-44).
  The `.otf` files came from the Unity Editor install (Inter is free under the SIL Open Font
  Licence). They are dynamic TextMeshPro font assets in `Assets/Fonts`: glyphs are added to the
  atlas when first used. The old Ubuntu fonts there are no longer used and can be deleted.
- **Alignment:** every text is vertically centred in its box (`MidlineLeft`), rows use layout
  groups with `childAlignment = Middle...`, so dots, labels and values line up on one middle line.
- **Sprites** (`Assets/UI`, made by `AgentScripts/make_ui_sprites.py`): small white rounded
  rectangles set up as **9-slice** sprites, tinted by `Image.color`.
  `ui_rect_r20` panels, `ui_rect_r14` cards, `ui_rect_r10` buttons, `*_stroke` the 1px outlines,
  `ui_pill` bars and chips, `ui_circle` dots, `ui_ring` the occupancy ring.
  9-slice = the sprite is cut into a 3x3 grid (the *Border* in the Sprite settings); corners never
  stretch, so one 32 px sprite makes a button of any size with perfect corners.
- **Panel stack:** glass Image (frosted shader, 85% dark tint) + 1px stroke + content.
  The spec says 62% tint; 85% was needed to keep the text readable over the bright factory floor.
  Change `panel` alpha in `UITheme.asset` (and the panel Images) if you want it lighter.
- **Buttons:** Primary = amber with dark text (main action), Secondary = 5% white with an
  outline, Ghost = transparent until hovered (the – minimise button).
- **Labels:** small amber UPPERCASE "overlines" with letter spacing above every section.

## What is in the scene (already built and connected)

```
Main Camera            Camera + Cinemachine Brain (EaseInOut blend, 1.6 s)
Factory/factory_      Animator (driven by the roof Timeline; animates child Roof_Control)
Factory/factory_/Roof_Control
                       PlayableDirector (RoofLift timeline) + RoofController
Factory/Interior Lights   4 warm point lights (no shadows), the roof's lightSwitch
Cameras/
  CM_Home              ON at start; exterior view
  CM_Interior          top-down view into the hall
Zones/
  Assembly, Inspection, Packaging, Storage   Zone prefab instances (+ ZoneData asset), child ZoneCamera
CCTV/
  CAM_01..CAM_04       CCTV Camera prefab instances (+ CameraData asset), child CctvCamera
UI Manager/
  EventSystem          Input System UI module (the project uses the new Input System)
  Canvas (1920x1080 scaler, Screen Space - Camera, plane distance 0.12)
    Menu               PanelMinimizer + CanvasGroup, pivot bottom-left; parent of the 4 panels
      OverviewPanel    OverviewUI: KPI tiles, Output today chart, environment rows, VIEW INTERIOR, DASHBOARD
      InteriorPanel    ZoneButtons + scrolling CameraButtons (ButtonList, filled automatically)
      ZonePanel        ZoneUI: ring, slider, peak hour, detail rows, footfall chart, VIEW DETAILS, BACK
      CctvPanel        CctvUI: LIVE pill, Camera stream card + VIEW FEED, detail rows, cameras grouped by area, BACK TO INTERIOR
    RestoreMenuButton  the small MENU button (hidden until the menu is minimised)
    Dashboard          DashboardUI: KPIs, output trend, zone table, camera health (hidden at start)
    TopBar             logo + FACTORY DIGITAL TWIN, HOME / INTERIOR tabs, weather chip, time + date, DASHBOARD
Lighting               Skybox = FactorySky.mat, Gradient ambient, linear fog
GameManager            ViewManager + WeatherService (all references filled in)
```

Every camera except `CM_Home` starts switched off; the ViewManager turns them on one at a time.
Every zone and CCTV camera has `ZoneCameraAngle`, so you can re-aim it by changing pitch/yaw in
the Inspector. To move a camera closer or further, move its GameObject.

The scene was wired by editor scripts in `AgentScripts/` (outside `Assets`, so they are not part
of the game). `BuildUI.cs` rebuilds only the Canvas content and the MenuButton prefab, never the
cameras. Do **not** re-run `BuildScene.All()` or `BuildScene.Upgrade()`: they would reset the
zones and CCTV cameras you placed yourself.
