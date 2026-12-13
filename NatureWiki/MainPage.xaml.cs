using System.Text.Json;

namespace NatureWiki
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            WeatherCard.IsVisible = false;
            Loaded += OnPageLoaded;
            GetLocation();
        }

        private async void OnPageLoaded(object sender, EventArgs e)
        {
            await GetLocation();
        }

        private async Task GetLocation()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status == PermissionStatus.Granted)
            {
                var location = await Geolocation.GetLocationAsync();
                ApiConnection(location.Latitude, location.Longitude);
            }
        }

        private async void ApiConnection(double latitude, double longitude)
        {
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m&current=weather_code";

            try
            {
                HttpClient client = new HttpClient();
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    JsonElement root = doc.RootElement.GetProperty("current");
                    JsonElement temperatureElement = root.GetProperty("temperature_2m");
                    JsonElement weatherCodeElement = root.GetProperty("weather_code");

                    WeatherCard.IsVisible = true;

                    int weatherCode = weatherCodeElement.GetInt32();
                    double temperature = double.Parse(temperatureElement.ToString());

                    ApiInfoLabel.Text = $"{temperature}°C";

                    WeatherInfoLabel.Text = GetWeatherInfo(weatherCode).Kind;
                    ApiImage.Source = GetWeatherInfo(weatherCode).Icon;
                }
                else 
                {
                    throw new Exception("API request failed");
                }
            }
            catch (Exception ex)
            {
                WeatherCard.IsVisible = false;
            }

        }

        private (string Kind, string Icon) GetWeatherInfo(int code) => code switch
        {
            0 => ("Clear", "sun.png"),
            1 => ("Mainly clear", "sun.png"),
            2 => ("Partly cloudy", "cloud.png"),
            3 => ("Overcast", "cloud.png"),
            45 or 48 => ("Fog", "wind.png"),
            51 or 53 or 55 => ("Drizzle", "drizzle.png"),
            56 or 57 => ("Freezing drizzle", "drizzle.png"),
            61 or 63 or 65 => ("Rain", "rain.png"),
            66 or 67 => ("Freezing rain", "rain.png"),
            71 or 73 or 75 or 77 => ("Snow", "snow.png"),
            80 or 81 or 82 => ("Rain", "rain.png"),
            85 or 86 => ("Snow", "snow.png"),
            95 or 96 or 99 => ("Thunderstorm", "thunder.png"),
            _ => ("Unknown", "cloud.png")
        };

    }
}
