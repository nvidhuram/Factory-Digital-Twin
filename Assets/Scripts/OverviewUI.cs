using UnityEngine;
using TMPro;

// The Home/Overview panel: production KPIs, total occupancy, environment sensors
// and the "Output today" chart. The Dashboard reads its numbers from here too.
// Put it on the Overview panel.
public class OverviewUI : MonoBehaviour
{
    [Header("KPIs")]
    public TMP_Text unitsProducedText;
    public TMP_Text occupancyText;
    public AreaChart outputChart;

    [Header("Environment sensors (filled by WeatherService)")]
    public TMP_Text temperatureText;
    public TMP_Text humidityText;
    public TMP_Text conditionText;
    public TMP_Text topBarWeatherText;   // the small weather chip in the top bar

    // Read by the Dashboard.
    public int UnitsProduced { get; private set; } = 1200;   // mock starting number
    public float[] HourlyOutput { get; } = new float[24];    // mock units per hour
    public string Temperature { get; private set; } = "--";

    void Awake()
    {
        // Mock production curve: busy during the day shifts, quiet at night.
        for (int hour = 0; hour < 24; hour++)
            HourlyOutput[hour] = (hour >= 6 && hour <= 21 ? 90 : 25) + Random.Range(0, 40);
        outputChart.SetValues(HourlyOutput);
    }

    // Every 2 seconds: the mock production line finishes a few units and the text refreshes.
    // OnEnable/OnDisable run when the panel is shown/hidden, so it only ticks while visible.
    void OnEnable() => InvokeRepeating(nameof(Tick), 0.5f, 2f);
    void OnDisable() => CancelInvoke(nameof(Tick));

    void Tick()
    {
        UnitsProduced += Random.Range(1, 5);
        CountPeople(out int people, out int capacity);
        unitsProducedText.text = UnitsProduced.ToString("N0");
        occupancyText.text = $"{people}<size=60%><color=#9AA8BC> / {capacity}</color></size>";
    }

    // Add up the people in every zone in the scene.
    public static void CountPeople(out int people, out int capacity)
    {
        people = 0; capacity = 0;
        foreach (Zone zone in FactoryRegistry.Zones)
        {
            people += zone.Occupancy;
            capacity += zone.Capacity;
        }
    }

    // Called by WeatherService when new weather arrives.
    public void SetWeather(string temperature, string humidity, string condition)
    {
        Temperature = temperature;
        temperatureText.text = temperature;
        humidityText.text = humidity;
        conditionText.text = condition;
        topBarWeatherText.text = $"{temperature}   <size=87%><color=#9AA8BC>{condition} · {humidity} RH</color></size>";
    }
}
