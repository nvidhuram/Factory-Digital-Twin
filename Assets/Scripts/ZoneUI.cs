using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The zone panel: ZoneData rows, occupancy ring + slider, peak hour and a 24h footfall chart.
// Put it on the Zone panel.
public class ZoneUI : MonoBehaviour
{
    public UITheme theme;
    public TMP_Text titleText;
    public Image colourDot;            // the zone's colour next to the title
    public TMP_Text[] rowValues;       // Supervisor, Shift, Area, Capacity, Last safety check
    public Image occupancyRing;        // Image Type = Filled, Radial 360
    public TMP_Text ringPercentText;
    public Slider occupancySlider;     // non-interactable, it only displays
    public TMP_Text occupancyText;
    public TMP_Text peakHourText;
    public AreaChart footfallChart;

    Zone zone;   // the zone we are showing

    public void SetZone(Zone newZone)
    {
        zone = newZone;
        titleText.text = zone.ZoneName;
        Color c = theme.ZoneColor(zone.ZoneName);
        colourDot.color = c;
        occupancyRing.color = c;
        footfallChart.color = c;

        ZoneData d = zone.data;
        SetRow(0, d ? d.supervisor : "-");
        SetRow(1, d ? d.shift : "-");
        SetRow(2, d ? $"{d.areaSquareMetres:0} m²" : "-");
        SetRow(3, zone.Capacity.ToString());
        SetRow(4, d ? d.lastSafetyInspection : "-");

        peakHourText.text = $"{zone.PeakHour():00}:00";

        // The chart wants floats; footfall is ints.
        float[] values = new float[24];
        for (int i = 0; i < 24; i++) values[i] = zone.HourlyFootfall[i];
        footfallChart.SetValues(values);

        RefreshOccupancy();
    }

    void SetRow(int index, string value)
    {
        if (index < rowValues.Length) rowValues[index].text = value;
    }

    // Occupancy only changes every few seconds, so once a second is plenty (no Update).
    // OnEnable/OnDisable run when the panel is shown/hidden.
    void OnEnable() => InvokeRepeating(nameof(RefreshOccupancy), 0f, 1f);
    void OnDisable() => CancelInvoke(nameof(RefreshOccupancy));

    void RefreshOccupancy()
    {
        if (zone == null) return;
        float fraction = zone.Capacity == 0 ? 0 : (float)zone.Occupancy / zone.Capacity;
        occupancyRing.fillAmount = fraction;
        ringPercentText.text = $"{fraction * 100:0}%";
        occupancySlider.maxValue = zone.Capacity;
        occupancySlider.value = zone.Occupancy;
        occupancyText.text = $"{zone.Occupancy} / {zone.Capacity} people";
    }
}
