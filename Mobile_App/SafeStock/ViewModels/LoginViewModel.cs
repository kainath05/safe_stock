using Firebase.Auth;
using SafeStock.Config;
using SafeStock.Services;
using System.ComponentModel;
using System.Windows.Input;

public class LoginViewModel : INotifyPropertyChanged
{
    public readonly AuthService _authService;
    public readonly Settings _settings;
    public readonly FirebaseService FirebaseService;

    private string _username;
    private string _password;
    private bool _isAuthenticated;

    public ICommand LoginCommand { get; }

    public event PropertyChangedEventHandler PropertyChanged;
    public event EventHandler? LoginSuccessful;
    public event EventHandler<string>? LoginFailed;
    public event EventHandler<string>? UnknownErrorOccurred;
    public event EventHandler<string>? InternetDisconnected;
    public event EventHandler? LogoutSuccessful;

    /// <summary>
    /// Initializes a new instance of the LoginViewModel with specified authentication and settings services.
    /// </summary>
    /// <param name="authService">Authentication service for user login.</param>
    /// <param name="settings">Application settings configuration.</param>
    public LoginViewModel(AuthService authService, Settings settings)
    {
        _authService = authService;
        _settings = settings;
        FirebaseService = new FirebaseService(settings);

        LoginCommand = new Command(async () => await OnLoginButtonClicked());
    }

    public AuthService AuthService => _authService;
    public Settings Settings => _settings;

    public string Username
    {
        get => _username;
        set
        {
            _username = value;
            OnPropertyChanged(nameof(Username));
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged(nameof(Password));
        }
    }

    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        set
        {
            _isAuthenticated = value;
            OnPropertyChanged(nameof(IsAuthenticated));
        }
    }

    /// <summary>
    /// Attempts to authenticate the user using provided credentials.
    /// </summary>
    private async Task OnLoginButtonClicked()
    {
        bool result = await AuthenticateUser(Username, Password);
        if (result)
        {
            LoginSuccessful?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Authenticates the user with the specified email and password.
    /// </summary>
    /// <param name="email">Email user entered.</param>
    /// <param name="password">Password user entered.</param>
    /// <returns></returns>
    private async Task<bool> AuthenticateUser(string email, string password)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            InternetDisconnected?.Invoke(this, "No internet connection.");
            return false;
        }

        try
        {
            var userCredential = await _authService.Client.SignInWithEmailAndPasswordAsync(email, password);
            _authService.UserCredential = userCredential;
            IsAuthenticated = true;
            return true;
        }
        catch (FirebaseAuthException ex)
        {
            IsAuthenticated = false;
            switch (ex.Reason)
            {
                case AuthErrorReason.InvalidEmailAddress:
                case AuthErrorReason.UnknownEmailAddress:
                case AuthErrorReason.WrongPassword:
                    LoginFailed?.Invoke(this, "Invalid email or password.");
                    break;
                default:
                    UnknownErrorOccurred?.Invoke(this, $"An unexpected error occurred: {ex.Message}");
                    break;
            }

            return false;
        }
        catch (Exception ex)
        {
            IsAuthenticated = false;
            UnknownErrorOccurred?.Invoke(this, $"An unknown error occurred: {ex.Message}");
            return false;
        }
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
