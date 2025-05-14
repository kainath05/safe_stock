using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Plugin.LocalNotification;
using SafeStock.Models;
using SafeStock.Services;

namespace SafeStock.ViewModels
{
    /// <summary>
    /// ViewModel for displaying and updating climate data information.
    /// Binds asset data to the UI and handles selection and state changes.
    /// </summary>
    public class ClimateViewModel : INotifyPropertyChanged
    {
        //KAB Innovations 
        //Winter 2025
        //App Dev 3
        //Description: View model for the climate data of the warehouse 

        public event EventHandler<string>? UnknownErrorOccurred;
        private IoTHubService _service;
        private ClimateData _climateData;
        public double Temperature => _climateData.Temperature;
        public double Humidity => _climateData.Humidity;
        public bool FanStatus => _climateData.FanStatus;

        public bool NoiseDetected => _climateData.NoiseDetected;

        private double _temperatureThreshold;
        public double TemperatureThreshold
        {
            get => _temperatureThreshold;
            set
            {
                if (_temperatureThreshold != value)
                {
                    _temperatureThreshold = value;
                    _climateData.TemperatureThreshold = value;
                    _climateData.UpdateClimateData(_climateData.Temperature, _climateData.Humidity, _climateData.NoiseDetected);
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FanStatus));
                }
            }
        }

        public ICommand ShowNoiseAlertCommand { get; }

        /// <summary>
        /// Initializes a new instance of the ClimateViewModel class with specified climate data and IoT service.
        /// </summary>
        /// <param name="climateData">Climate data model for tracking temperature and humidity.</param>
        /// <param name="iotHubService">IoT Hub service for receiving real-time climate updates.</param>
        public ClimateViewModel(ClimateData climateData, IoTHubService iotHubService)
        {
            _climateData = climateData;
            _service = iotHubService;
            _temperatureThreshold = climateData.TemperatureThreshold;
            ShowNoiseAlertCommand = new Command(ShowNoiseAlert);

            try
            {
                iotHubService.OnClimateUpdate += HandleClimateUpdate;
                iotHubService.OnLoudnessUpdate += HandleLoudnessUpdate;
                iotHubService.StartListeningAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"Failed to initialize IoT Hub service: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles climate update events, updating temperature and humidity.
        /// </summary>
        /// <param name="measurement">String that holds measurement.</param>
        /// <param name="value">Double that holds value of which measurement.</param>
        private async void HandleClimateUpdate(string measurement, double value)
        {
            try
            {
                if (measurement == "HUMIDITY")
                {
                    _climateData.Humidity = value;
                    OnPropertyChanged(nameof(Humidity));
                }
                else if (measurement == "TEMPERATURE")
                {
                    _climateData.Temperature = value;
                    OnPropertyChanged(nameof(Temperature));
                }

                _climateData.FanStatus = _climateData.Temperature > _climateData.TemperatureThreshold;

                if (_climateData.FanStatus == true)
                {
                    await _service.InvokeDirectMethodAsync("climate", "control_actuator", new
                    {
                        action = "FAN-Toggle",
                        value = 1.0
                    });
                }
                else
                {
                    await _service.InvokeDirectMethodAsync("climate", "control_actuator", new
                    {
                        action = "FAN-Toggle",
                        value = 0.0
                    });
                }
                OnPropertyChanged(nameof(FanStatus));
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"Error handling climate update: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles loudness update events, detecting noise levels.
        /// </summary>
        /// <param name="measurement">String that holds measurement.</param>
        /// <param name="value">Double that holds value of which measurement.</param>
        private void HandleLoudnessUpdate(string measurement, int value)
        {
            try
            {
                bool isNoiseDetected = value > 50;
                _climateData.NoiseDetected = isNoiseDetected;
                OnPropertyChanged(nameof(NoiseDetected));


                var request = new NotificationRequest
                {
                    NotificationId = 12345,
                    Title = $"Noise detected.",
                    Description = "Check warehouse.",
                    BadgeNumber = 10
                };
                LocalNotificationCenter.Current.Show(request);
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"Error handling loudness update: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows alert for when noise is detected
        /// </summary>
        private async void ShowNoiseAlert()
        {
            //TODO
            await Application.Current.MainPage.DisplayAlert("Alert", "Noise detected!", "OK");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
