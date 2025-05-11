using SafeStock.Interfaces;
using System.Text.Json;

namespace SafeStock.Handlers
{
    public class LoudnessSensorHandler : ISensorHandler
    {
        private readonly Action<string, int> _onLoudnessUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoudnessSensorHandler"/> class.
        /// </summary>
        /// <param name="onLoudnessUpdate">A callback action to be invoked when loudness data is processed.</param>
        public LoudnessSensorHandler(Action<string, int> onLoudnessUpdate)
        {
            _onLoudnessUpdate = onLoudnessUpdate;
        }

        /// <summary>
        /// Processes the sensor data contained in the provided JSON element.
        /// Extracts the loudness value from the JSON and invokes the callback.
        /// </summary>
        /// <param name="json">
        /// The JSON element containing the loudness sensor data.
        /// </param>
        public void HandleSensorData(JsonElement json)
        {
            var valueStr = json.GetProperty("value").GetString();
            if (int.TryParse(valueStr, out int parsedInt))
            {
                _onLoudnessUpdate?.Invoke("LOUDNESS", parsedInt);
            }
        }
    }
}
