using System.Globalization;
using System.Text.Json;
using NatureWiki.ViewModels;

namespace NatureWiki
{
    public partial class MainPage : ContentPage
    {
        private readonly ArticleViewModel _viewModel;
        private static readonly HttpClient _httpClient = new();

        public MainPage(ArticleViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
            WeatherCard.IsVisible = false;
            Loaded += OnPageLoaded;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadArticlesCommand.ExecuteAsync(null);
        }

        private async void OnPageLoaded(object? sender, EventArgs e)
        {
            await LoadWeatherAsync();
        }

        private async Task LoadWeatherAsync()
        {
            double lat = 50.0647; // Domyślna lokalizacja (Kraków), gdy brak GPS
            double lon = 19.9450;
            bool usedGps = false;

            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status == PermissionStatus.Granted)
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(5));
                    var location = await Geolocation.GetLocationAsync(request);
                    if (location != null)
                    {
                        lat = location.Latitude;
                        lon = location.Longitude;
                        usedGps = true;
                    }
                }
            }
            catch
            {
                // Ignorujemy błąd lokalizacji i korzystamy z domyślnych współrzędnych
            }

            LocationLabel.Text = usedGps ? "Twoja lokalizacja" : "Kraków (domyślna)";
            await ApiConnection(lat, lon);
        }

        private async Task ApiConnection(double latitude, double longitude)
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,weather_code";

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    JsonElement root = doc.RootElement.GetProperty("current");

                    double temperature = root.GetProperty("temperature_2m").GetDouble();
                    int weatherCode = root.GetProperty("weather_code").GetInt32();

                    var weather = GetWeatherInfo(weatherCode);
                    ApiInfoLabel.Text = $"{temperature:0.#}°C";
                    WeatherInfoLabel.Text = weather.Kind;
                    ApiImage.Source = weather.Icon;
                    WeatherCard.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Błąd API pogody: {ex.Message}");
                WeatherCard.IsVisible = false;
            }
        }

        private (string Kind, string Icon) GetWeatherInfo(int code) => code switch
        {
            0 => ("Bezchmurnie", "sun.png"),
            1 => ("Głównie słonecznie", "sun.png"),
            2 => ("Częściowe zachmurzenie", "cloud.png"),
            3 => ("Pochmurno", "cloud.png"),
            45 or 48 => ("Mgła", "wind.png"),
            51 or 53 or 55 => ("Mżawka", "drizzle.png"),
            56 or 57 => ("Marznąca mżawka", "drizzle.png"),
            61 or 63 or 65 => ("Deszcz", "rain.png"),
            66 or 67 => ("Marznący deszcz", "rain.png"),
            71 or 73 or 75 or 77 => ("Śnieg", "snow.png"),
            80 or 81 or 82 => ("Przelotny deszcz", "rain.png"),
            85 or 86 => ("Przelotny śnieg", "snow.png"),
            95 or 96 or 99 => ("Burza", "thunder.png"),
            _ => ("Nieznana", "cloud.png")
        };
    }
}
