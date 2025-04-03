using System.ComponentModel.DataAnnotations;


namespace SafeStock.Models
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Model for climate data

    /// <summary>
    /// Represents climate data collected from a warehouse.
    /// </summary>
    public class ClimateData
    {
        [Key]
        public int DataId { get; set; }
        [Required]
        public double Temperature { get; set; }
        [Required]
        public double Humidity { get; set; }
        public bool FanStatus { get; set; }
        public bool NoiseDetected { get; set; }
        public DateTime RecordedAt { get; set; }
        public double TemperatureThreshold { get; set; } = 25.0; 

        //foreign key 
        public int WarehouseId { get; set; }

        /// <summary>
        /// Updates the climate data including temperature, humidity, and noise detection status
        /// Also updates the fan status based on the temperature threshold and records the current time
        /// </summary>
        /// <param name="temperature">The current temperature value to update</param>
        /// <param name="humidity">The current humidity value to update</param>
        /// <param name="noiseDetected">Indicates whether noise has been detected (true or false)</param>
        public void UpdateClimateData(double temperature, double humidity, bool noiseDetected)
        {
            Temperature = temperature;
            Humidity = humidity;
            NoiseDetected = noiseDetected;
            FanStatus = Temperature > TemperatureThreshold;
            RecordedAt = DateTime.Now;
        }
    }
}
