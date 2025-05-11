using SafeStock.Interfaces;
using System.Text.Json;

namespace SafeStock.Handlers
{
    public class GpsSensorHandler : ISensorHandler
    {
        private readonly Action<double, double> _onGpsUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="GpsSensorHandler"/> class.
        /// </summary>
        /// <param name="onGpsUpdate">A callback action to be invoked when GPS data is processed.</param>
        public GpsSensorHandler(Action<double, double> onGpsUpdate)
        {
            _onGpsUpdate = onGpsUpdate;
        }


        /// <summary>
        /// Processes the sensor data contained in the provided JSON element.
        /// Extracts the GPS coordinates (latitude and longitude) from the JSON.
        /// </summary>
        /// <param name="json">
        /// The JSON element containing the GPS sensor data.
        /// </param>
        public void HandleSensorData(JsonElement json)
        {
            var coords = json.GetProperty("value");
            if (coords.GetArrayLength() == 2)
            {
                double lat = coords[0].GetDouble();
                double lon = coords[1].GetDouble();
                _onGpsUpdate?.Invoke(lat, lon);
            }
        }
    }
}
