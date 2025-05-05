using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SafeStock.Services;
using SafeStock.ViewModels;
using SafeStock.Config;
using System.Reflection;

namespace SafeStock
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

            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton(_ =>
                new FirebaseService(settings.FireBaseDbUrl, settings.FirebaseSecret));

            builder.Services.AddTransient<AssetViewModel>();
            builder.Services.AddTransient<WarehouseViewModel>();
            return builder.Build();
        }
    }
}
