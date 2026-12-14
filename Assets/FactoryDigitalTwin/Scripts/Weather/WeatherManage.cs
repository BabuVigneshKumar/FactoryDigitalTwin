using System;
using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class WeatherManager : MonoBehaviour
{
    [Header("Location")]
    [SerializeField] private float latitude = 12.97f;
    [SerializeField] private float longitude = 77.59f;

    [Header("Refresh Settings")]
    [SerializeField] private float refreshInterval = 300f;

    [Header("UI References")]
    [SerializeField] private TMP_Text temperatureText;
    [SerializeField] private TMP_Text humidityText;
    [SerializeField] private TMP_Text conditionText;
    [SerializeField] private TMP_Text updatedText;
    [SerializeField] private Image weatherIcon;

    [Header("Weather Icons")]
    [SerializeField] private Sprite sunnyIcon;
    [SerializeField] private Sprite partlyCloudyIcon;
    [SerializeField] private Sprite cloudyIcon;
    [SerializeField] private Sprite rainIcon;
    [SerializeField] private Sprite fogIcon;
    [SerializeField] private Sprite thunderIcon;
    [SerializeField] private Sprite snowIcon;

    private bool isRequesting;

    [Serializable]
    public class WeatherResponse
    {
        public CurrentWeather current;
    }

    [Serializable]
    public class CurrentWeather
    {
        public float temperature_2m;
        public float relative_humidity_2m;
        public int weather_code;
        public string time;
    }

    private IEnumerator Start()
    {
        while (true)
        {
            yield return FetchWeather();

            yield return new WaitForSecondsRealtime(
                Mathf.Max(60f, refreshInterval));
        }
    }

    public void RefreshWeather()
    {
        if (!isRequesting)
            StartCoroutine(FetchWeather());
    }

    private IEnumerator FetchWeather()
    {
        if (isRequesting)
            yield break;

        isRequesting = true;

        string lat = latitude.ToString(
            CultureInfo.InvariantCulture);

        string lon = longitude.ToString(
            CultureInfo.InvariantCulture);

        string url =
            "https://api.open-meteo.com/v1/forecast" +
            $"?latitude={lat}&longitude={lon}" +
            "&current=temperature_2m," +
            "relative_humidity_2m,weather_code" +
            "&timezone=auto";

        using (UnityWebRequest request =
               UnityWebRequest.Get(url))
        {
            request.timeout = 15;

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                WeatherResponse response = null;

                try
                {
                    response =
                        JsonUtility.FromJson<WeatherResponse>(
                            request.downloadHandler.text);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning(exception.Message);
                }

                if (response != null &&
                    response.current != null)
                {
                    UpdateWeatherUI(response.current);
                }
                else
                {
                    updatedText.text = "Invalid weather data";
                }
            }
            else
            {
                updatedText.text = "Weather update failed";

                Debug.LogWarning(
                    "Weather API Error: " + request.error);
            }
        }

        isRequesting = false;
    }

    private void UpdateWeatherUI(CurrentWeather weather)
    {
        temperatureText.text =
            $"{weather.temperature_2m:F1}°C";

        humidityText.text =
            $"Humidity: {weather.relative_humidity_2m:F0}%";

        SetWeatherCondition(weather.weather_code);

        if (DateTime.TryParse(weather.time, out DateTime time))
        {
            updatedText.text =
                $"Data time: {time:hh:mm tt}";
        }
        else
        {
            updatedText.text = "Weather updated";
        }

        Debug.Log("Weather API updated successfully");
    }

    private void SetWeatherCondition(int code)
    {
        string condition;
        Sprite icon;

        switch (code)
        {
            case 0:
                condition = "Clear Sky";
                icon = sunnyIcon;
                break;

            case 1:
            case 2:
                condition = "Partly Cloudy";
                icon = partlyCloudyIcon;
                break;

            case 3:
                condition = "Overcast";
                icon = cloudyIcon;
                break;

            case 45:
            case 48:
                condition = "Foggy";
                icon = fogIcon;
                break;

            case 51:
            case 53:
            case 55:
            case 56:
            case 57:
                condition = "Drizzle";
                icon = rainIcon;
                break;

            case 61:
            case 63:
            case 65:
            case 66:
            case 67:
            case 80:
            case 81:
            case 82:
                condition = "Rain";
                icon = rainIcon;
                break;

            case 71:
            case 73:
            case 75:
            case 77:
            case 85:
            case 86:
                condition = "Snow";
                icon = snowIcon;
                break;

            case 95:
            case 96:
            case 99:
                condition = "Thunderstorm";
                icon = thunderIcon;
                break;

            default:
                condition = "Unknown";
                icon = cloudyIcon;
                break;
        }

        conditionText.text = condition;

        if (icon != null)
            weatherIcon.sprite = icon;
    }
}