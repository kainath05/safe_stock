using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Processor;
using Azure.Storage.Blobs;
using SafeStock.Config;
using SafeStock.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace SafeStock.Services
{
    public class IoTHubService
    {
        private readonly Settings _settings;
        private EventProcessorClient _processor;

        public event Action<string, bool>? OnSensorUpdate;
        public event Action<double, double>? OnGpsUpdate;

        public IoTHubService(Settings settings)
        {
            _settings = settings;

            var blobClient = new BlobContainerClient(_settings.StorageConnectionString, _settings.BlobContainerName);
            blobClient.CreateIfNotExists();

            _processor = new EventProcessorClient(
                blobClient,
                _settings.ConsumerGroup,
                _settings.EventHubsConnectionString // Removed EventHubName to prevent conflict
            );

            _processor.ProcessEventAsync += ProcessEventHandler;
            _processor.ProcessErrorAsync += ProcessErrorHandler;
        }

        public async Task StartListeningAsync(CancellationToken cancellationToken)
        {
            await _processor.StartProcessingAsync();
            try
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
            catch (TaskCanceledException)
            {

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            try
            {
                await _processor.StopProcessingAsync();
            }
            catch
            {

            }
            finally
            {
                // To prevent leaks, the handlers should be removed when processing is complete.

                _processor.ProcessEventAsync -= ProcessEventHandler;
                _processor.ProcessErrorAsync -= ProcessErrorHandler;
            }
        }

        private async Task ProcessEventHandler(ProcessEventArgs eventArgs)
        {
            var deviceId = eventArgs.Data?.SystemProperties["iothub-connection-device-id"]?.ToString();

            if (_settings.DeviceIds.Contains(deviceId))
            {
                var payload = Encoding.UTF8.GetString(eventArgs.Data.Body.ToArray());
                var json = JsonDocument.Parse(payload);
                var measurement = json.RootElement.GetProperty("measurement").GetProperty("name").GetString();

                if (measurement == "GPS")
                {
                    var coords = json.RootElement.GetProperty("value");
                    if (coords.GetArrayLength() == 2)
                    {
                        double lat = coords[0].GetDouble();
                        double lon = coords[1].GetDouble();
                        OnGpsUpdate?.Invoke(lat, lon);
                    }
                }
                else
                {
                    var valueStr = json.RootElement.GetProperty("value").GetString();
                    if (bool.TryParse(valueStr, out bool boolValue))
                    {
                        OnSensorUpdate?.Invoke(measurement, boolValue);
                    }
                }
            }

            await eventArgs.UpdateCheckpointAsync();
        }

        private Task ProcessErrorHandler(ProcessErrorEventArgs eventArgs)
        {
            Console.WriteLine($"Error in Event Processor: {eventArgs.Exception.Message}");
            return Task.CompletedTask;
        }

        public async Task StopListeningAsync()
        {
            await _processor.StopProcessingAsync();
        }
    }
}
