using UnityEngine;
using TMPro;

// Fills a UI container with one button per Zone or per CCTV camera in the registry.
// It rebuilds only when the registry says something changed (no Update).
// Put it on an empty object with a Vertical Layout Group (the container).
public class ButtonList : MonoBehaviour
{
    public enum Source { Zones, Cameras }
    public Source source;
    public MenuButton buttonPrefab;   // the "MenuButton" prefab
    [Tooltip("Cameras only: a small heading copied in above each area's cameras. Empty = no grouping.")]
    public TMP_Text areaHeaderPrefab;

    void OnEnable()
    {
        FactoryRegistry.Changed += Rebuild;   // listen while visible
        Rebuild();
    }

    void OnDisable()
    {
        FactoryRegistry.Changed -= Rebuild;   // stop listening while hidden
    }

    void Rebuild()
    {
        // Remove the old buttons.
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        if (source == Source.Zones)
        {
            // Alphabetical, so the order doesn't depend on which object woke up first.
            FactoryRegistry.Zones.Sort((a, b) => string.Compare(a.ZoneName, b.ZoneName));
            foreach (Zone zone in FactoryRegistry.Zones)
                if (zone.showInUI)
                    AddButton(zone.ZoneName, zone.Focus, ViewManager.View.Zone, zone, buttonPrefab.theme.ZoneColor(zone.ZoneName));
        }
        else
        {
            // Sort by area (its sort order, then name), then by camera id inside each area.
            FactoryRegistry.Cameras.Sort(CompareCameras);
            string currentArea = null;
            foreach (CctvPoint cam in FactoryRegistry.Cameras)
            {
                if (!cam.showInUI) continue;
                if (areaHeaderPrefab && cam.AreaName != currentArea)   // first camera of a new area: add its heading
                {
                    currentArea = cam.AreaName;
                    Instantiate(areaHeaderPrefab, transform).text = currentArea.ToUpper();
                }
                AddButton(cam.CameraId, cam.OnIconClicked, ViewManager.View.Cctv, cam, buttonPrefab.theme.ok);   // green dot = live
            }
        }
    }

    // Cameras without an area get int.MaxValue, so "Unassigned" always comes last.
    static int CompareCameras(CctvPoint a, CctvPoint b)
    {
        int orderA = a.area ? a.area.sortOrder : int.MaxValue;
        int orderB = b.area ? b.area.sortOrder : int.MaxValue;
        if (orderA != orderB) return orderA.CompareTo(orderB);
        int byArea = string.Compare(a.AreaName, b.AreaName);
        return byArea != 0 ? byArea : string.Compare(a.CameraId, b.CameraId);
    }

    // target = the Zone/CctvPoint, so the button can light up while we are looking at it.
    void AddButton(string label, UnityEngine.Events.UnityAction onClick, ViewManager.View view, Object target, Color dotColor)
    {
        MenuButton item = Instantiate(buttonPrefab, transform);
        item.Setup(label, view, target, dotColor);
        item.button.onClick.AddListener(onClick);
    }
}
