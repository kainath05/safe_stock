using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model for settings to be saved

    /// <summary>
    /// ViewModel for displaying and updating setting information
    /// Binds asset data to the UI and handles selection and state changes.
    /// </summary>
    public class SettingsPageViewModel : INotifyPropertyChanged
    {
        private bool _isDarkMode;
        private bool _pushNotifications;
        private string _userRole;

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<string> Roles { get; } = new List<string> { "Warehouse Manager", "Security Officer" };

        public string UserRole
        {
            get => _userRole;
            set
            {
                if (_userRole != value)
                {
                    _userRole = value;
                    OnPropertyChanged();
                    SaveSettings();
                }
            }
        }

        public bool IsDarkMode
        {
            get => _isDarkMode;
            set
            {
                if (_isDarkMode != value)
                {
                    _isDarkMode = value;
                    OnPropertyChanged();
                    SaveSettings();
                    App.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
                }
            }
        }

        public bool PushNotifications
        {
            get => _pushNotifications;
            set
            {
                if (_pushNotifications != value)
                {
                    _pushNotifications = value;
                    OnPropertyChanged();
                    SaveSettings();
                }
            }
        }

        /// <summary>
        /// Constructor that loads the saved preferences or the default ones 
        /// </summary>
        public SettingsPageViewModel()
        {
            LoadSettings();
        }

        /// <summary>
        /// Loads the application settings from local storage
        /// It retrieves the values for dark mode, user role, and push notifications
        /// If the settings do not exist, it initializes them with default values
        /// </summary>
        private void LoadSettings()
        {
            // Load and set the dark mode preference
            if (Preferences.ContainsKey("IsDarkMode"))
            {
                _isDarkMode = Preferences.Get("IsDarkMode", false);
            }
            else
            {
                _isDarkMode = AppInfo.Current.RequestedTheme == AppTheme.Dark;
                Preferences.Set("IsDarkMode", _isDarkMode);
            }
            OnPropertyChanged(nameof(IsDarkMode));

            // Load and set the user role preference
            if (Preferences.ContainsKey("UserRole"))
            {
                _userRole = Preferences.Get("UserRole", "Warehouse Manager");
            }
            else
            {
                _userRole = "Warehouse Manager";
                Preferences.Set("UserRole", _userRole);
            }
            OnPropertyChanged(nameof(UserRole));

            // Load and set the push notifications preference
            if (Preferences.ContainsKey("PushNotifications"))
            {
                _pushNotifications = Preferences.Get("PushNotifications", true);
            }
            else
            {
                _pushNotifications = true;
                Preferences.Set("PushNotifications", _pushNotifications);
            }
            OnPropertyChanged(nameof(PushNotifications));
        }

        /// <summary>
        /// Saves the application settings to local storage
        /// It saves the current values of the user role, dark mode setting, and push notifications
        /// </summary>
        private void SaveSettings()
        {
            Preferences.Set("UserRole", UserRole);
            Preferences.Set("IsDarkMode", IsDarkMode);
            Preferences.Set("PushNotifications", PushNotifications);
        }


        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
