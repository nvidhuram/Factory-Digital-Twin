using UnityEngine;

// One factory zone (Assembly, Packaging, Inspection, Storage).
// Drop the "Zone" prefab in the scene and a button for it appears in the UI by itself.
public class Zone : MonoBehaviour
{
    [Tooltip("Optional. If set, the name and capacity come from this asset.")]
    public ZoneData data;
    public string zoneName = "Assembly";
    public int capacity = 40;             // max people allowed

    [Tooltip("Untick to hide this zone's button. The zone keeps working.")]
    public bool showInUI = true;

    public GameObject zoneCamera;         // Cinemachine camera that looks at this zone

    // Read these instead of the fields: they pick the asset's value when there is one.
    public string ZoneName => data ? data.zoneName : zoneName;
    public int Capacity => data ? data.capacity : capacity;

    // Live mock values that the UI reads.
    public int Occupancy { get; private set; }
    public int[] HourlyFootfall { get; private set; } = new int[24];   // people per hour, 0:00..23:00

    // Switched on: join the registry so the UI makes a button for us.
    void OnEnable()
    {
        FactoryRegistry.Zones.Add(this);
        FactoryRegistry.NotifyChanged();
    }

    // Switched off (or deleted): leave the registry so the button goes away.
    void OnDisable()
    {
        FactoryRegistry.Zones.Remove(this);
        FactoryRegistry.NotifyChanged();
    }

    // Runs when you change a value in the Inspector. In Play mode this refreshes the buttons,
    // so ticking/unticking "Show In UI" takes effect straight away.
    void OnValidate()
    {
        if (Application.isPlaying) FactoryRegistry.NotifyChanged();
    }

    void Start()
    {
        // Fake a day of footfall: busy during work hours (8-18), quiet at night.
        for (int hour = 0; hour < 24; hour++)
        {
            bool workHours = hour >= 8 && hour <= 18;
            HourlyFootfall[hour] = workHours ? Random.Range(Capacity / 2, Capacity * 2)
                                             : Random.Range(0, Capacity / 4);
        }

        Occupancy = Random.Range(Capacity / 3, Capacity * 2 / 3);   // start somewhere in the middle

        // Every 3 seconds, nudge the occupancy so the dashboard feels "live".
        InvokeRepeating(nameof(UpdateOccupancy), 0f, 3f);
    }

    void UpdateOccupancy()
    {
        Occupancy = Mathf.Clamp(Occupancy + Random.Range(-3, 4), 0, Capacity);
    }

    // The hour with the most footfall.
    public int PeakHour()
    {
        int peak = 0;
        for (int hour = 1; hour < 24; hour++)
            if (HourlyFootfall[hour] > HourlyFootfall[peak]) peak = hour;
        return peak;
    }

    // Called by this zone's button: fly the camera here.
    public void Focus()
    {
        FindAnyObjectByType<ViewManager>().ShowZone(this);
    }
}
