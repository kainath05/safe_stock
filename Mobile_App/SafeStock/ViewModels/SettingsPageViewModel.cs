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

        public event PropertyChangedEventHandler? PropertyChanged;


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
            Preferences.Set("IsDarkMode", IsDarkMode);
            Preferences.Set("PushNotifications", PushNotifications);
        }


        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
