namespace SafeStock
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.LoginPage());
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            bool isDarkMode = Preferences.Get("IsDarkMode", false);
            if (isDarkMode)
                App.Current.UserAppTheme = AppTheme.Dark;
            else
                App.Current.UserAppTheme = AppTheme.Light;
        }
    }
}
