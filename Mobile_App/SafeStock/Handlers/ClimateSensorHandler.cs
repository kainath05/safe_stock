using SafeStock.Interfaces;
using System.Text.Json;

namespace SafeStock.Handlers
{
    public class ClimateSensorHandler : ISensorHandler
    {
        private readonly Action<string, double> _onClimateUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClimateSensorHandler"/> class.
        /// </summary>
        /// <param name="onClimateUpdate">A callback action to be invoked when climate data is processed.</param>
        public ClimateSensorHandler(Action<string, double> onClimateUpdate)
        {
            _onClimateUpdate = onClimateUpdate;
        }

        /// <summary>
        /// Processes the sensor data contained in the provided JSON element.
        /// Extracts the climate measurement name and its associated value.
        /// </summary>
        /// <param name="json">
        /// The JSON element containing the climate sensor data.
        /// </param>
        public void HandleSensorData(JsonElement json)
        {
            var measurement = json.GetProperty("measurement").GetProperty("name").GetString();
            var value = json.GetProperty("value").GetDouble();
            _onClimateUpdate?.Invoke(measurement, value);
        }
    }
}
