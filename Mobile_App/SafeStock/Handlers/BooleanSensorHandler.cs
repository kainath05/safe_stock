using LiteDB;
using SafeStock.Interfaces;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace SafeStock.Handlers
{
    public class BooleanSensorHandler : ISensorHandler
    {
        private readonly Action<string, bool> _onSensorUpdate;


        /// <summary>
        /// Initializes a new instance of the <see cref="BooleanSensorHandler"/> class.
        /// </summary>
        /// <param name="onSensorUpdate">A callback action to be invoked when a valid boolean sensor value is processed.</param>
        public BooleanSensorHandler(Action<string, bool> onSensorUpdate)
        {
            _onSensorUpdate = onSensorUpdate;
        }

        /// <summary>
        /// Processes the sensor data contained in the provided JSON element.
        /// Attempts to read the sensor measurement name and its boolean value.
        /// If the boolean value cannot be directly parsed, a secondary attempt is made using string parsing.
        /// </summary>
        /// <param name="json">
        /// The JSON element containing sensor data.
        /// </param>
        public void HandleSensorData(JsonElement json)
        {

            try
            {
                var measurement = json.GetProperty("measurement").GetProperty("name").GetString();
                bool boolValue = json.GetProperty("value").GetBoolean();
                _onSensorUpdate?.Invoke(measurement, boolValue);
            }
            catch (InvalidOperationException)
            {
                var measurement = json.GetProperty("measurement").GetProperty("name").GetString();
                var valueStr = json.GetProperty("value").GetString();
                if (bool.TryParse(valueStr, out bool parsedBool))
                {
                    _onSensorUpdate?.Invoke(measurement, parsedBool);
                }
            }
        }
    }
}
