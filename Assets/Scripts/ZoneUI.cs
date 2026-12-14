using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The zone panel: name, occupancy slider, peak hour and a bar graph of footfall.
// Put it on the Zone panel.
public class ZoneUI : MonoBehaviour
{
    public TMP_Text titleText;
    public Slider occupancySlider;     // set it non-interactable, it only displays
    public TMP_Text occupancyText;
    public TMP_Text peakHourText;
    public Image[] graphBars;          // 24 Images, Image Type = Filled, Fill Method = Vertical

    Zone zone;   // the zone we are showing

    public void SetZone(Zone newZone)
    {
        zone = newZone;
        titleText.text = zone.ZoneName;
        peakHourText.text = $"Peak hour: {zone.PeakHour():00}:00";
        DrawGraph();
        RefreshOccupancy();
    }

    // Occupancy only changes every few seconds, so refreshing once a second is plenty
    // (much cheaper than every frame in Update). OnEnable/OnDisable run when the panel is shown/hidden.
    void OnEnable() => InvokeRepeating(nameof(RefreshOccupancy), 0f, 1f);
    void OnDisable() => CancelInvoke(nameof(RefreshOccupancy));

    void RefreshOccupancy()
    {
        if (zone == null) return;
        occupancySlider.maxValue = zone.Capacity;
        occupancySlider.value = zone.Occupancy;
        occupancyText.text = $"{zone.Occupancy} / {zone.Capacity}";
    }

    // Each bar's height = that hour's footfall compared to the busiest hour.
    void DrawGraph()
    {
        int max = zone.HourlyFootfall[zone.PeakHour()];
        for (int i = 0; i < graphBars.Length && i < 24; i++)
            graphBars[i].fillAmount = max == 0 ? 0 : (float)zone.HourlyFootfall[i] / max;
    }
}
