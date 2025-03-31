using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SafeStock.Models;

namespace SafeStock.ViewModels
{
    public class ClimateViewModel : INotifyPropertyChanged
    {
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
                        OnNoiseDetected?.Invoke(this, new EventArgs());
                    }
                }
            }
        }

        public event EventHandler OnNoiseDetected;

        public ClimateViewModel(ClimateData climateData)
        {
            _climateData = climateData;
            _temperatureThreshold = climateData.TemperatureThreshold;
            _noiseDetected = climateData.NoiseDetected;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
