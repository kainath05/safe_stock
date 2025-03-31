using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Storage;

namespace SafeStock.ViewModels
{
    public class SettingsPageViewModel : INotifyPropertyChanged
    {
        private bool _isDarkMode;
        private bool _pushNotifications;
        private string _userRole;

        public event PropertyChangedEventHandler PropertyChanged;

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

        public SettingsPageViewModel()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            UserRole = Preferences.Get("UserRole", "Warehouse Manager");
            IsDarkMode = Preferences.Get("IsDarkMode", false);
            PushNotifications = Preferences.Get("PushNotifications", true);
        }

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
