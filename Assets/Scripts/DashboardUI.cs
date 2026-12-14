using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The full-screen data dashboard (opened from the top bar "Dashboard" or the zone "View details").
// KPI row, output trend, a table of zones and a grid of camera health tiles.
// Rows are copies of a hidden "template" row, so the layout is designed in the editor.
// Put it on the Dashboard overlay.
public class DashboardUI : MonoBehaviour
{
    public UITheme theme;
    public OverviewUI overview;   // where the production numbers live

    [Header("KPIs")]
    public TMP_Text unitsText;
    public TMP_Text occupancyText;
    public TMP_Text temperatureText;
    public TMP_Text camerasText;
    public AreaChart outputChart;

    [Header("Tables (templates are hidden rows that get copied)")]
    public Transform zoneTable;
    public GameObject zoneRowTemplate;      // children: Dot, Name, Bar/Fill, Count, Peak
    public Transform cameraGrid;
    public GameObject cameraTileTemplate;   // children: Dot, Id, Status

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);

    void OnEnable()
    {
        outputChart.SetValues(overview.HourlyOutput);
        BuildCameraTiles();
        InvokeRepeating(nameof(Refresh), 0f, 2f);   // numbers move every few seconds, not every frame
    }

    void OnDisable() => CancelInvoke(nameof(Refresh));

    void Refresh()
    {
        OverviewUI.CountPeople(out int people, out int capacity);
        unitsText.text = overview.UnitsProduced.ToString("N0");
        occupancyText.text = $"{people} / {capacity}";
        temperatureText.text = overview.Temperature;

        Clear(zoneTable, zoneRowTemplate);
        foreach (Zone zone in FactoryRegistry.Zones)
        {
            Transform row = Instantiate(zoneRowTemplate, zoneTable).transform;
            row.gameObject.SetActive(true);
            row.Find("Dot").GetComponent<Image>().color = theme.ZoneColor(zone.ZoneName);
            row.Find("Name").GetComponent<TMP_Text>().text = zone.ZoneName;
            Image fill = row.Find("Bar/Fill").GetComponent<Image>();
            fill.fillAmount = zone.Capacity == 0 ? 0 : (float)zone.Occupancy / zone.Capacity;
            fill.color = theme.ZoneColor(zone.ZoneName);
            row.Find("Count").GetComponent<TMP_Text>().text = $"{zone.Occupancy} / {zone.Capacity}";
            row.Find("Peak").GetComponent<TMP_Text>().text = $"{zone.PeakHour():00}:00";
        }
    }

    // A camera hidden from the UI (showInUI off) counts as offline, e.g. under maintenance.
    void BuildCameraTiles()
    {
        Clear(cameraGrid, cameraTileTemplate);
        int live = 0;
        foreach (CctvPoint cam in FactoryRegistry.Cameras)
        {
            Transform tile = Instantiate(cameraTileTemplate, cameraGrid).transform;
            tile.gameObject.SetActive(true);
            Color status = cam.showInUI ? theme.ok : theme.offline;
            tile.Find("Dot").GetComponent<Image>().color = status;
            tile.Find("Id").GetComponent<TMP_Text>().text = cam.CameraId;
            TMP_Text statusText = tile.Find("Status").GetComponent<TMP_Text>();
            statusText.text = cam.showInUI ? "LIVE" : "OFFLINE";
            statusText.color = status;
            if (cam.showInUI) live++;
        }
        camerasText.text = $"{live} / {FactoryRegistry.Cameras.Count}";
    }

    // Remove the old copies, keep the template.
    static void Clear(Transform parent, GameObject template)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
            if (parent.GetChild(i).gameObject != template) Destroy(parent.GetChild(i).gameObject);
    }
}
