using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using ProjectOne.Model;
using ProjectOne.Services;  
using System.Windows.Input;
using ProjectOne.View;

namespace ProjectOne.ViewModel
{
    public class WeatherViewModel : INotifyPropertyChanged
    {
        // Location service instance
        private readonly LocationService _locationService = new LocationService();

        private string query;

        public string Query
        {
            get => query;
            set
            {
                if (query == value) return;
                query = value;
                OnPropertyChanged(nameof(Query));

                if (string.IsNullOrWhiteSpace(query))
                {
                    CityCollection.Clear();
                }
                else
                {
                   MakeQuery();
                }
            }
        }



        private CurrentConditions currentConditions;

        public CurrentConditions CurrentConditions
        {
            get => currentConditions;
            set
            {
                if (currentConditions == value) return;
                currentConditions = value;
                OnPropertyChanged(nameof(CurrentConditions));
                OnPropertyChanged(nameof(WeatherText));
                OnPropertyChanged(nameof(HasPrecipitation));
                OnPropertyChanged(nameof(TemperatureValue));
            }
        }

        private City selectedCity;
        public City SelectedCity
        {
            get => selectedCity;
            set
            {
                if (selectedCity == value) return;
                selectedCity = value;
                OnPropertyChanged(nameof(SelectedCity));
                OnPropertyChanged(nameof(SelectedCityName));
                
                if (selectedCity != null)
                {
                    CityCollection.Clear();
                    Query = string.Empty;
                    _ = OnSelectedCityChangedAsync();
                }
            }
        }

        // For XAML binding
        public string SelectedCityName => SelectedCity?.LocalizedName ?? "";
        public string WeatherText => CurrentConditions?.WeatherText ?? "";
        public bool HasPrecipitation => CurrentConditions?.HasPrecipitation ?? false;
        public string TemperatureValue => CurrentConditions?.Temperature?.Metric?.Value ?? "";

        /// <summary>
        /// Changes the selected city
        /// </summary>
        /// <returns></returns>
        private async Task OnSelectedCityChangedAsync()
        {
            await GetCurrentConditions();
        }

        public ObservableCollection<City> CityCollection { get; set; }
        public SearchViewModel Search { get; set; }

        public ICommand OpenFiveDayForecast { get; }
        public ICommand UseLocationCommand { get; }
        public WeatherViewModel(LocationService locationService)
        {
            _locationService = locationService;
            OpenFiveDayForecast = new Command(async () =>
            {
                
                if (SelectedCity != null)
                {
                    await Shell.Current.GoToAsync(nameof(FiveDays), new Dictionary<string, object>
                    {
                        {"SelectedCity", SelectedCity }
                    });
                }

            });

            selectedCity = new City
            {
                LocalizedName = "--",
                Key = "--"
            };

            currentConditions = new CurrentConditions
            {
                WeatherText = "--",
                Temperature = new Temperature
                {
                    Metric = new Units
                    {
                        Value = "--"
                    }
                }
            };
            UseLocationCommand = new Command(async () => await GetLocationBasedCity());

            Search = new SearchViewModel(this);
            CityCollection = new ObservableCollection<City>();
        }

        private async Task GetLocationBasedCity()
        {
            try
            {
                var location = await _locationService.GetCurrentLocationAsync();
                if (location != null)
                {
                    var cityName = await _locationService.GetCityNameFromCoordinatesAsync(location.Latitude, location.Longitude);
                    if (!string.IsNullOrEmpty(cityName))
                    {
                        Query = cityName;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetLocationBasedCity: {ex.Message}");
            }
        }

        private async Task GetCurrentConditions()
        {
            if (SelectedCity == null || string.IsNullOrEmpty(SelectedCity.Key))
            {
                Debug.WriteLine("SelectedCity or its Key is null or empty.");
                return;
            }

            CurrentConditions = await AccuWeatherService.GetCurrentConditionsAsync(SelectedCity.Key);
        }

        public async void MakeQuery()
        {
            try
            {
                
                var cities = await AccuWeatherService.GetCities(Query);

                CityCollection.Clear();
                foreach (City city in cities)
                {
                    CityCollection.Add(city);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in MakeQuery: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
