using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SafeStock.Services;
using SafeStock.ViewModels;
using SafeStock.Config;
using System.Reflection;
using SafeStock.Views;
using SafeStock.Repos;
using Plugin.LocalNotification;

namespace SafeStock
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("SafeStock.appsettings.json");

            var config = new ConfigurationBuilder()
                .AddJsonStream(stream!)
                .Build();

            var settings = config.GetRequiredSection(nameof(Settings)).Get<Settings>();
            builder.Services.AddSingleton(settings);

            builder.Services.AddSingleton<IoTHubService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<FirebaseService>();
            builder.Services.AddSingleton<FirebaseNotificationService>();

            builder.Services.AddSingleton<AssetViewModel>();
            builder.Services.AddSingleton<WarehouseViewModel>();
            builder.Services.AddSingleton<ClimateViewModel>();
            builder.Services.AddSingleton<DashboardViewModel>();

            builder.Services.AddSingleton<AssetPage>();
            builder.Services.AddSingleton<WarehousePage>();
            builder.Services.AddSingleton<DashboardPage>();
            builder.Services.AddSingleton<ClimatePage>();

            builder.Services.AddSingleton<AssetRepositoryService>();
            builder.Services.AddSingleton<WarehouseRepositoryService>();

            return builder.Build();
        }
    }
}
