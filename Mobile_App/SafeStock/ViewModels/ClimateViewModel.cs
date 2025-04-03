using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SafeStock.Models;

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

        private bool _noiseDetected;
        public bool NoiseDetected
        {
            get => _noiseDetected;
            set
            {
                if (_noiseDetected != value)
                {
                    _noiseDetected = value;
                    _climateData.UpdateClimateData(_climateData.Temperature, _climateData.Humidity, _climateData.NoiseDetected);
                    OnPropertyChanged();
                    if (_noiseDetected)
                    {
                        ShowNoiseAlertCommand.Execute(null);
                    }
                }
            }
        }
        public ICommand ShowNoiseAlertCommand { get; }

        /// <summary>
        /// Constructor to use the model data
        /// </summary>
        /// <param name="climateData">Model data to use</param>
        public ClimateViewModel(ClimateData climateData)
        {
            _climateData = climateData;
            _temperatureThreshold = climateData.TemperatureThreshold;
            _noiseDetected = climateData.NoiseDetected;
            ShowNoiseAlertCommand = new Command(ShowNoiseAlert);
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
