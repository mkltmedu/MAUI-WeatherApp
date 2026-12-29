using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectOne.Model;

namespace ProjectOne.Services
{
    public class SaveFileService
    {
        public async Task<bool> SaveForecastToFileAsync(City city, FiveDayForecast forecast)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== SaveForecastToFileAsync STARTED ===");

                if (city == null || string.IsNullOrEmpty(city.LocalizedName))
                {
                    System.Diagnostics.Debug.WriteLine("City is null or empty");
                    return false;
                }

                if (forecast == null || forecast.DailyForecasts == null)
                {
                    System.Diagnostics.Debug.WriteLine("Forecast is null or has no daily forecasts");
                    return false;
                }

                // Get project root directory
                string directory = AppDomain.CurrentDomain.BaseDirectory;
                while (directory != null && !Directory.GetFiles(directory, "*.csproj").Any())
                {
                    directory = Directory.GetParent(directory)?.FullName;
                }

                // Create filename with city name and timestamp
                string fileName = $"Forecast_{city.LocalizedName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = Path.Combine(directory ?? AppDomain.CurrentDomain.BaseDirectory, fileName);

                System.Diagnostics.Debug.WriteLine($"Attempting to save to: {filePath}");

                // Build the forecast content
                StringBuilder content = new StringBuilder();
                content.AppendLine("========================================");
                content.AppendLine($"5-Day Forecast for {city.LocalizedName}");
                content.AppendLine($"Generated: {DateTime.Now:F}");
                content.AppendLine("========================================");
                content.AppendLine();

                if (forecast.Headline != null && !string.IsNullOrEmpty(forecast.Headline?.Text))
                {
                    content.AppendLine($"Headline: {forecast.Headline.Text}");
                    content.AppendLine();
                }

                foreach (var daily in forecast.DailyForecasts)
                {
                    content.AppendLine($"Date: {daily.Date:dddd, MMMM dd, yyyy}");
                    content.AppendLine("----------------------------------------");

                    if (daily.Temperature?.Maximum != null && daily.Temperature?.Minimum != null)
                    {
                        content.AppendLine($"High: {daily.Temperature.Maximum.Value:F0}°C");
                        content.AppendLine($"Low: {daily.Temperature.Minimum.Value:F0}°C");
                    }

                    if (daily.Day != null && !string.IsNullOrEmpty(daily.Day.IconPhrase))
                    {
                        content.AppendLine($"Day: {daily.Day.IconPhrase}");
                        if (daily.Day.PrecipitationProbability.HasValue)
                        {
                            content.AppendLine($"Precipitation: {daily.Day.PrecipitationProbability}%");
                        }
                    }

                    if (daily.Night != null && !string.IsNullOrEmpty(daily.Night.IconPhrase))
                    {
                        content.AppendLine($"Night: {daily.Night.IconPhrase}");
                    }

                    content.AppendLine();
                }

                content.AppendLine("========================================");
                content.AppendLine($"File saved to: {filePath}");

                System.Diagnostics.Debug.WriteLine($"Content built, length: {content.Length} characters");

                // Save to file
                await File.WriteAllTextAsync(filePath, content.ToString());

                System.Diagnostics.Debug.WriteLine("File.WriteAllTextAsync completed");

                // Verify file exists
                if (File.Exists(filePath))
                {
                    System.Diagnostics.Debug.WriteLine($"SUCCESS! File exists at: {filePath}");
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: File.WriteAllTextAsync returned but file doesn't exist!");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EXCEPTION in SaveForecastToFileAsync:");
                System.Diagnostics.Debug.WriteLine($"Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }
    }
}