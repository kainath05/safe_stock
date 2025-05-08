using SafeStock.Services;

namespace SafeStock
{
    public partial class App : Application
    {
        private readonly IoTHubService _ioTHubService;

        public App(IoTHubService ioTHubService)
        {
            InitializeComponent();

            _ioTHubService = ioTHubService;

            MainPage = new NavigationPage(new Views.LoginPage());
            ApplyTheme();

            ////Start listening for sensor updates
            //_ioTHubService.StartListeningAsync(CancellationToken.None);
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
