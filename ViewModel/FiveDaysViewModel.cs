using ProjectOne.Model;
using System.Diagnostics;
using System.Windows.Input;
using ProjectOne.Services;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace ProjectOne.ViewModel
{
    [QueryProperty(nameof(SelectedCity), "SelectedCity")]
    public class FiveDaysViewModel : INotifyPropertyChanged
    {
        private readonly SaveFileService _saveFileService;
        public ICommand GoBackCommand { get; }
        public ICommand SaveForecastCommand { get; }
        public bool CanSaveForecast => SelectedCity != null && !string.IsNullOrEmpty(SelectedCity?.LocalizedName) && FiveDayForecast != null;

        private City selectedCity;
        public City SelectedCity { get => selectedCity;
            set
            {
                if (selectedCity == value) return;
                selectedCity = value;
                OnPropertyChanged(nameof(SelectedCity));
                OnPropertyChanged(nameof(CanSaveForecast));
                ((Command)SaveForecastCommand).ChangeCanExecute();
                // Call GetFiveDayForecast when SelectedCity is set
                if (selectedCity != null)
                {
                    GetFiveDayForecast();
                }
            }
        }
        private FiveDayForecast fiveDayForecast;
        public FiveDayForecast FiveDayForecast
        {
            get => fiveDayForecast;
            set
            {
                if (fiveDayForecast == value) return;
                fiveDayForecast = value;
                OnPropertyChanged(nameof(FiveDayForecast));
                OnPropertyChanged(nameof(DailyForecasts));
                OnPropertyChanged(nameof(HeadlineText));
                OnPropertyChanged(nameof(CanSaveForecast));
                ((Command)SaveForecastCommand).ChangeCanExecute();
            }
        }

        private async Task SaveForecastAsync()
        {
            try
            {
                Debug.WriteLine("=== SaveForecastAsync CALLED in ViewModel ===");

                if (!CanSaveForecast)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "No forecast available to save.", "OK");
                    return;
                }

                // CALL THE SERVICE TO SAVE THE FILE
                bool success = await _saveFileService.SaveForecastToFileAsync(SelectedCity, FiveDayForecast);

                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Success",
                        $"Forecast for {SelectedCity.LocalizedName} has been saved successfully!", "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error",
                        "Failed to save the forecast. Please try again.", "OK");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in SaveForecastAsync: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error",
                    "An unexpected error occurred while saving the forecast.", "OK");
            }
        }

        public FiveDaysViewModel(SaveFileService saveFileService)
        {
            _saveFileService = saveFileService;
            GoBackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            SaveForecastCommand = new Command(async () => await SaveForecastAsync(), () => CanSaveForecast);
        }

        public string HeadlineText => FiveDayForecast?.Headline?.Text ?? "";
        /// <summary>
        /// Gets the five-day weather forecast for the selected city.
        /// </summary>
        public async void GetFiveDayForecast()
        {
            try
            {
                var forecast = await AccuWeatherService.GetFiveDayForecastAsync(SelectedCity.Key);
                FiveDayForecast = forecast;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetFiveDayForecast: {ex.Message}");
            }
        }


        public ObservableCollection<DailyForecast> DailyForecasts =>
            FiveDayForecast?.DailyForecasts != null
                ? new ObservableCollection<DailyForecast>(FiveDayForecast.DailyForecasts)
                : new ObservableCollection<DailyForecast>();

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
