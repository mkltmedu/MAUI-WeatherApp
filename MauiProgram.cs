using Microsoft.Extensions.Logging;
using ProjectOne.View;

namespace ProjectOne
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {

            var builder = MauiApp.CreateBuilder();
            

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                   // fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    // fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<ViewModel.WeatherViewModel>();
            builder.Services.AddTransient<ViewModel.SearchViewModel>();
            builder.Services.AddTransient<Services.AccuWeatherService>();
            builder.Services.AddTransient<Services.LocationService>();
            builder.Services.AddTransient<FindCity>();
            builder.Services.AddTransient<FiveDays>();
            builder.Services.AddTransient<ViewModel.FiveDaysViewModel>();
            builder.Services.AddTransient<Services.SaveFileService>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
