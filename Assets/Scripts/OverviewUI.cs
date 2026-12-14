using UnityEngine;
using TMPro;

// The Home/Overview panel: production, total occupancy and environment sensors.
// Put it on the Overview panel.
public class OverviewUI : MonoBehaviour
{
    [Header("Production / occupancy")]
    public TMP_Text unitsProducedText;
    public TMP_Text occupancyText;

    [Header("Environment sensors (filled by WeatherService)")]
    public TMP_Text temperatureText;
    public TMP_Text humidityText;
    public TMP_Text conditionText;

    int unitsProduced = 1200;   // mock starting number

    // Every 2 seconds: the mock production line finishes a few units and the text refreshes.
    // (No Update() needed: the numbers only change this often.)
    // OnEnable/OnDisable run when the panel is shown/hidden, so it only ticks while visible.
    void OnEnable() => InvokeRepeating(nameof(Tick), 0.5f, 2f);
    void OnDisable() => CancelInvoke(nameof(Tick));

    void Tick()
    {
        unitsProduced += Random.Range(1, 5);

        // Add up the people in every zone.
        int people = 0, capacity = 0;
        foreach (Zone zone in FactoryRegistry.Zones)   // every zone in the scene, found automatically
        {
            people += zone.Occupancy;
            capacity += zone.Capacity;
        }

        unitsProducedText.text = $"Units today: {unitsProduced}";
        occupancyText.text = $"Occupancy: {people} / {capacity}";
    }

    // Called by WeatherService when new weather arrives.
    public void SetWeather(string temperature, string humidity, string condition)
    {
        temperatureText.text = "Temperature: " + temperature;
        humidityText.text = "Humidity: " + humidity;
        conditionText.text = "Condition: " + condition;
    }
}
