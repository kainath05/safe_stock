using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;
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

        /// <summary>
        /// Constructor that loads the saved preferences or the default ones 
        /// </summary>
        public SettingsPageViewModel()
        {
            LoadSettings();
        }

        /// <summary>
        /// Loads the application settings from local storage
        /// </summary>
        private void LoadSettings()
        {
            _isDarkMode = Preferences.Get("IsDarkMode", AppInfo.Current.RequestedTheme == AppTheme.Dark);
            OnPropertyChanged(nameof(IsDarkMode));
        }

        /// <summary>
        /// Saves the application settings to local storage
        /// </summary>
        private void SaveSettings()
        {
            Preferences.Set("IsDarkMode", IsDarkMode);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
