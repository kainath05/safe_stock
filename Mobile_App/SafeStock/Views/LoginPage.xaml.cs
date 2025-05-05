using Microsoft.Extensions.Configuration;
using SafeStock.Config;
using SafeStock.Services;
using SafeStock.ViewModels;
using System.Reflection;

namespace SafeStock.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();

            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("SafeStock.appsettings.json");

            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();

            var settings = config.GetRequiredSection(nameof(Settings)).Get<Settings>();
            var authService = new AuthService(settings);

            var viewModel = new LoginViewModel(authService);
            viewModel.LoginSuccessful += OnLoginSuccessful;
            viewModel.LoginFailed += OnLoginFailed;
            viewModel.UnknownErrorOccurred += OnUnknownError;
            viewModel.InternetDisconnected += OnInternetDisconnected;

            BindingContext = viewModel;
        }

        private void OnLoginSuccessful(object? sender, EventArgs e)
        {
            Application.Current.MainPage = new AppShell();
        }

        private async void OnLoginFailed(object? sender, string message)
        {
            await DisplayAlert("Login Failed", message, "OK");
        }

        private async void OnUnknownError(object? sender, string message)
        {
            await DisplayAlert("Unexpected Error", message, "OK");
        }

        private async void OnInternetDisconnected(object? sender, string message)
        {
            await DisplayAlert("Connection Error", message, "OK");
        }
    }
}
