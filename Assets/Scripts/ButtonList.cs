using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Fills a UI container with one button per Zone or per CCTV camera in the registry.
// It rebuilds only when the registry says something changed (no Update).
// Put it on an empty object with a Vertical Layout Group (the container).
public class ButtonList : MonoBehaviour
{
    public enum Source { Zones, Cameras }
    public Source source;
    public Button buttonPrefab;   // the rounded "MenuButton" prefab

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
                if (zone.showInUI) AddButton(zone.ZoneName.ToUpper(), zone.Focus);
        }
        else
        {
            FactoryRegistry.Cameras.Sort((a, b) => string.Compare(a.CameraId, b.CameraId));
            foreach (CctvPoint cam in FactoryRegistry.Cameras)
                if (cam.showInUI) AddButton(cam.CameraId, cam.OnIconClicked);
        }
    }

    void AddButton(string label, UnityEngine.Events.UnityAction onClick)
    {
        Button button = Instantiate(buttonPrefab, transform);
        button.GetComponentInChildren<TMP_Text>().text = label;
        button.onClick.AddListener(onClick);
    }
}
