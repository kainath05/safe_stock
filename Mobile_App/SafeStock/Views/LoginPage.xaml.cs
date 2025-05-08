using Microsoft.Extensions.Configuration;
using SafeStock.Config;
using SafeStock.Services;
using System.Reflection;
namespace SafeStock.Views;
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

        var viewModel = new LoginViewModel(authService, settings); 
        viewModel.LoginSuccessful += OnLoginSuccessful;
        viewModel.LoginFailed += OnLoginFailed;
        viewModel.UnknownErrorOccurred += OnUnknownError;
        viewModel.InternetDisconnected += OnInternetDisconnected;

        BindingContext = viewModel;
    }

    private async void OnLoginSuccessful(object? sender, EventArgs e)
    {
        var viewModel = (LoginViewModel)BindingContext;
        string uid = viewModel.AuthService.UserCredential.User.Uid;
        string role = await viewModel.FirebaseService.GetUserRoleAsync(uid) ?? "";
        viewModel.FirebaseService.CurrentUser = new FirebaseService.UserData { Role = role };


        if (role == "manager")
        {
            Application.Current.MainPage = new ManagerShell();
        }
        else if (role == "security")
        {
            Application.Current.MainPage = new SecurityShell();
        }
        else
        {
            await DisplayAlert("Error", "Unrecognized role", "OK");
        }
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
