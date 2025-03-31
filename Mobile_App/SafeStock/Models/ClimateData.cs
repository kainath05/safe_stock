using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Models
{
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
        public double TemperatureThreshold { get; set; } = 25.0; // Default threshold

        //foreign key 
        public int WarehouseId { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="temperature"></param>
        /// <param name="humidity"></param>
        /// <param name="noiseDetected"></param>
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
