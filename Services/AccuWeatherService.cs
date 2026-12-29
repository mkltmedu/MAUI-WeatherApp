using ProjectOne.Model;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net;


namespace ProjectOne.Services
{
    public class AccuWeatherService
    {
        
        private static readonly Lazy<Task<ApiSettings>> Settings = new(LoadApiSettingsAsync);

        /// <summary>
        /// Method to get city objects asynchronously
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public static async Task<List<City>> GetCities(string query)
        {
            List<City> cities = new List<City>();
            var settings = await Settings.Value;
            string url = settings.BaseUrl + string.Format(
                settings.AutocompleteEndpoint,
                Uri.EscapeDataString(settings.ApiKey),
                Uri.EscapeDataString(query));

            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url);
                
                string json = await response.Content.ReadAsStringAsync();

                cities = JsonConvert.DeserializeObject<List<City>>(json);
            }

            return cities;
        }

        /// <summary>
        /// Fetches current conditions for a given city key asynchronously. 
        /// </summary>
        /// <param name="cityKey"></param>
        /// <returns></returns>
        public static async Task<CurrentConditions> GetCurrentConditionsAsync(string cityKey)
        {
            CurrentConditions currentConditions = new CurrentConditions();
            var settings = await Settings.Value;
            string url = settings.BaseUrl + string.Format(
                settings.CurrentConditionsEndpoint,
                Uri.EscapeDataString(cityKey),
                Uri.EscapeDataString(settings.ApiKey));

            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url);
                string json = await response.Content.ReadAsStringAsync();

                currentConditions = JsonConvert.DeserializeObject<List<CurrentConditions>>(json)?.FirstOrDefault();
            }

            return currentConditions;
        }

        public static async Task<FiveDayForecast> GetFiveDayForecastAsync(string cityKey)
        {
            FiveDayForecast fiveDayForecast = new FiveDayForecast();
            var settings = await Settings.Value;
            string url = settings.BaseUrl + string.Format(
                settings.FiveDayForecastEndpoint,
                Uri.EscapeDataString(cityKey),
                Uri.EscapeDataString(settings.ApiKey));
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url);
                string json = await response.Content.ReadAsStringAsync();
                fiveDayForecast = JsonConvert.DeserializeObject<FiveDayForecast>(json);
            }
            return fiveDayForecast;
        }

        private static async Task<ApiSettings> LoadApiSettingsAsync()
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync(".env");
            using var reader = new StreamReader(stream);
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            string? line;
            var lineNumber = 0;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                lineNumber++;
                var entry = line.Trim();
                if (entry.Length == 0 || entry.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                var separator = entry.IndexOf('=');
                if (separator <= 0)
                {
                    throw new InvalidDataException($"Invalid .env entry on line {lineNumber}.");
                }

                var name = entry[..separator].Trim();
                var value = entry[(separator + 1)..].Trim();
                if (name.Length == 0 || !values.TryAdd(name, value))
                {
                    throw new InvalidDataException($"Invalid or duplicate .env setting on line {lineNumber}.");
                }
            }

            string RequiredSetting(string name)
            {
                if (!values.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException($"The required .env setting '{name}' is missing.");
                }

                return value;
            }

            var baseUrl = RequiredSetting("ACCUWEATHER_API_URL").TrimEnd('/');
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) ||
                (baseUri.Scheme != Uri.UriSchemeHttp && baseUri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException("ACCUWEATHER_API_URL must be an absolute HTTP or HTTPS URL.");
            }
            // Return the API settings
            return new ApiSettings(
                baseUrl,
                RequiredSetting("ACCUWEATHER_API_KEY"),
                RequiredSetting("ACCUWEATHER_AUTOCOMPLETE_ENDPOINT"),
                RequiredSetting("ACCUWEATHER_CURRENT_CONDITIONS_ENDPOINT"),
                RequiredSetting("ACCUWEATHER_FIVE_DAY_FORECAST_ENDPOINT"));
        }

        private sealed record ApiSettings(
            string BaseUrl,
            string ApiKey,
            string AutocompleteEndpoint,
            string CurrentConditionsEndpoint,
            string FiveDayForecastEndpoint);
    }
}
