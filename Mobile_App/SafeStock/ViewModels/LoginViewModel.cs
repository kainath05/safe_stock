using System.ComponentModel;
using System.Windows.Input;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model for the login logic
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;
        private bool _isAuthenticated;
        public ICommand LoginCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginViewModel"/> class.
        /// </summary>
        public LoginViewModel()
        {
            LoginCommand = new Command(OnLoginButtonClicked);
        }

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
        /// Handles the login button click event.
        /// </summary>
        private async void OnLoginButtonClicked()
        {
            IsAuthenticated = AuthenticateUser(Username, Password);

            if (IsAuthenticated)
            {
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Login Failed", "Invalid username or password.", "OK");
            }
        }

        /// <summary>
        /// Validates the user credentials.
        /// </summary>
        /// <param name="username">The entered username.</param>
        /// <param name="password">The entered password.</param>
        /// <returns>True if credentials are valid, otherwise false.</returns>
        private bool AuthenticateUser(string username, string password)
        {
            //TODO
            return username == "admin" && password == "password"; 
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
