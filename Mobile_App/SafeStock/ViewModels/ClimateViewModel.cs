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

        private readonly IoTHubService _service;
        private readonly ClimateData   _climateData;
        private double _temperatureThreshold;
        private bool   _isManualFanOverride;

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

            try
            {
                _service.OnClimateUpdate += HandleClimateUpdate;
                _service.OnLoudnessUpdate+= HandleLoudnessUpdate;
                _service.StartListeningAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this,$"Failed to initialize IoT Hub service: {ex.Message}");
            }
        }

        public double Temperature
        {
            get => _climateData.Temperature;
            private set
            {
                if (_climateData.Temperature != value)
                {
                    _climateData.Temperature = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Humidity
        {
            get => _climateData.Humidity;
            private set
            {
                if (_climateData.Humidity != value)
                {
                    _climateData.Humidity = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool FanStatus
        {
            get => _climateData.FanStatus;
            set
            {
                if (_climateData.FanStatus != value)
                {
                    // user took control
                    _isManualFanOverride = true;          
                    _climateData.FanStatus= value;
                    OnPropertyChanged();
                    _ = _service.InvokeDirectMethodAsync(
                            "climate","control_actuator",
                            new { action = "FAN-Toggle", value = value ? 1 : 0 });
                }
            }
        }

        public bool NoiseDetected
        {
            get => _climateData.NoiseDetected;
            private set
            {
                if (_climateData.NoiseDetected != value)
                {
                    _climateData.NoiseDetected = value;
                    OnPropertyChanged();
                }
            }
        }

        public double TemperatureThreshold
        {
            get => _temperatureThreshold;
            set
            {
                if (_temperatureThreshold != value)
                {
                    _temperatureThreshold = value;
                    _climateData.TemperatureThreshold = value;
                    _isManualFanOverride = false; 

                    // Re-evaluate the current temp against new threshold
                    EvaluateAutoFan();
                    OnPropertyChanged();
                }
            }
        }
        public event EventHandler<string>? UnknownErrorOccurred;

        /// <summary>
        /// Evaluates whether the fan should be automatically turned on or off
        /// based on the current temperature and the defined temperature threshold.
        /// </summary>
        private void EvaluateAutoFan()
        {
            if (_isManualFanOverride) return;
            bool shouldRun = _climateData.Temperature > _climateData.TemperatureThreshold;
            if (_climateData.FanStatus != shouldRun)
            {
                _climateData.FanStatus = shouldRun;
                OnPropertyChanged(nameof(FanStatus));
                _ = _service.InvokeDirectMethodAsync(
                        "climate", "control_actuator",
                        new { action = "FAN-Toggle", value = shouldRun ? 1 : 0 });
            }
        }

        /// <summary>
        /// Handles climate update events, updating temperature and humidity.
        /// </summary>
        /// <param name="measurement">String that holds measurement.</param>
        /// <param name="value">Double that holds value of which measurement.</param>
        private void HandleClimateUpdate(string measurement, double value)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (measurement == "HUMIDITY")   Humidity    = value;
                else if (measurement == "TEMPERATURE") Temperature = value;

            });
                EvaluateAutoFan();
        }

        /// <summary>
        /// Handles loudness update events, detecting noise levels.
        /// </summary>
        /// <param name="measurement">String that holds measurement.</param>
        /// <param name="value">Double that holds value of which measurement.</param>
        private void HandleLoudnessUpdate(string measurement, int value)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                NoiseDetected = value > 250;
                var req = new NotificationRequest
                {
                    NotificationId = 12345,
                    Title          = "Noise detected.",
                    Description    = "Check warehouse.",
                    BadgeNumber    = 10
                };
                LocalNotificationCenter.Current.Show(req);
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
    }
}

