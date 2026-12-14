using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

// Downloads the current weather from Open-Meteo (free, no API key)
// and writes it into the overview UI.
// Put it on the GameManager (or UI Manager).
public class WeatherService : MonoBehaviour
{
    public float latitude = 12.97f;    // change to the factory's location
    public float longitude = 77.59f;
    public float refreshMinutes = 15f;
    public OverviewUI overviewUI;

    // These classes match the JSON that Open-Meteo sends back,
    // so JsonUtility can fill them in for us.
    [System.Serializable] class Response { public Current current; }
    [System.Serializable] class Current
    {
        public float temperature_2m;
        public float relative_humidity_2m;
        public int weather_code;
    }

    void Start()
    {
        StartCoroutine(FetchLoop());
    }

    // A coroutine can "wait" without freezing the game.
    IEnumerator FetchLoop()
    {
        while (true)
        {
            yield return Fetch();
            yield return new WaitForSeconds(refreshMinutes * 60f);
        }
    }

    IEnumerator Fetch()
    {
        string url = "https://api.open-meteo.com/v1/forecast" +
                     "?latitude=" + latitude.ToString(CultureInfo.InvariantCulture) +    // always "12.97", never "12,97"
                     "&longitude=" + longitude.ToString(CultureInfo.InvariantCulture) +
                     "&current=temperature_2m,relative_humidity_2m,weather_code";

        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();   // wait for the answer

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning("Weather request failed: " + request.error);
            overviewUI.SetWeather("--", "--", "Offline");
            yield break;
        }

        Current c = JsonUtility.FromJson<Response>(request.downloadHandler.text).current;
        overviewUI.SetWeather($"{c.temperature_2m:0.0} °C", $"{c.relative_humidity_2m:0} %", CodeToText(c.weather_code));
    }

    // Open-Meteo sends a number (WMO weather code). Turn it into words.
    static string CodeToText(int code)
    {
        if (code == 0) return "Clear";
        if (code <= 3) return "Cloudy";
        if (code <= 48) return "Fog";
        if (code <= 67) return "Rain";
        if (code <= 77) return "Snow";
        if (code <= 82) return "Showers";
        return "Thunderstorm";
    }
}
