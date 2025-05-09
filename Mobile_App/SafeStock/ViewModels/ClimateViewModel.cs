using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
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
        /// Constructor to use the model data
        /// </summary>
        /// <param name="climateData">Model data to use</param>
        public ClimateViewModel(ClimateData climateData, IoTHubService iotHubService)
        {
            _climateData = climateData;
            _temperatureThreshold = climateData.TemperatureThreshold;
            ShowNoiseAlertCommand = new Command(ShowNoiseAlert);
            iotHubService.OnClimateUpdate += HandleClimateUpdate;
            iotHubService.OnLoudnessUpdate += HandleLoudnessUpdate;
            iotHubService.StartListeningAsync(CancellationToken.None);
        }

        private void HandleClimateUpdate(string measurement, double value)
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
            OnPropertyChanged(nameof(FanStatus));
        }

        private void HandleLoudnessUpdate(string measurement, int value)
        {
            bool isNoiseDetected = value > 50;
            _climateData.NoiseDetected = isNoiseDetected;
            OnPropertyChanged(nameof(NoiseDetected));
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
