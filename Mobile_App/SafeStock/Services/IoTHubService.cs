using System.Text;
using Azure.Messaging.EventHubs.Consumer;
using Microsoft.Extensions.Logging;
using SafeStock.Config;
using System.Text.Json;

namespace SafeStock.Services
{

    public class IoTHubService
    {
        private readonly Settings _settings;
        private EventHubConsumerClient _consumer;

        public event Action<string, bool>? OnSensorUpdate;

        /// <summary>
        /// Initializes the IoTHubService with the provided settings.
        /// Sets up the EventHubConsumerClient to connect to Event Hub and listen for events.
        /// </summary>
        /// <param name="settings">Configuration settings containing Event Hub connection string and device IDs.</param>
        public IoTHubService(Settings settings)
        {
            _settings = settings;

            _consumer = new EventHubConsumerClient(
                _settings.ConsumerGroup,
                _settings.EventHubsConnectionString);
        }

        /// <summary>
        /// Starts listening for events from the Azure Event Hub.
        /// Processes the incoming events and triggers the OnSensorUpdate event when relevant data is received.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token to allow for the operation to be canceled.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task StartListeningAsync(CancellationToken cancellationToken)
        {
            await foreach (PartitionEvent partitionEvent in _consumer.ReadEventsAsync(cancellationToken))
            {
                var deviceId = partitionEvent.Data?.SystemProperties["iothub-connection-device-id"]?.ToString();

                if (_settings.DeviceIds.Contains(deviceId))
                {
                    var payload = Encoding.UTF8.GetString(partitionEvent.Data.Body.ToArray()); //convert the event payload to a UTF-8 string.

                    var json = JsonDocument.Parse(payload);
                    var measurement = json.RootElement.GetProperty("measurement").GetProperty("name").GetString();
                    var value = json.RootElement.GetProperty("value").GetString();

                    bool parsed = bool.TryParse(value, out bool boolValue);
                    if (parsed && measurement != null)
                    {
                        OnSensorUpdate?.Invoke(measurement, boolValue);
                    }
                }
            }
        }
    }
}
