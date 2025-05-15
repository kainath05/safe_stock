using System.Text.Json;

namespace SafeStock.Interfaces
{
    /// <summary>
    /// Represents a handler for processing sensor data received in JSON format.
    /// </summary>
    public interface ISensorHandler
    {
        void HandleSensorData(JsonElement json);
    }
}
