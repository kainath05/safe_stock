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
        public event Action<string, double>? OnClimateUpdate;
        public event Action<string, int>? OnLoudnessUpdate;

        public IoTHubService(Settings settings)
        {
            _settings = settings;

            var blobClient = new BlobContainerClient(_settings.StorageConnectionString, _settings.BlobContainerName);
            blobClient.CreateIfNotExists();

            _processor = new EventProcessorClient(
                blobClient,
                _settings.ConsumerGroup,
                _settings.EventHubsConnectionString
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
                else if (measurement == "TEMPERATURE" || measurement == "HUMIDITY")
                {
                    var valueStr = json.RootElement.GetProperty("value").GetDouble();
                    OnClimateUpdate?.Invoke(measurement, valueStr);
                }
                else if (measurement == "LOUDNESS")
                {
                    var valueStr = json.RootElement.GetProperty("value").GetString();
                    if (int.TryParse(valueStr, out int parsedInt))
                    {
                        OnLoudnessUpdate?.Invoke(measurement, parsedInt);
                    }
                    else
                    {
                        Console.WriteLine($"Unsupported value format for measurement: {measurement}");
                    }
                }
                else
                {
                    try
                    {
                        //attempt to read as boolean directly
                        bool boolValue = json.RootElement.GetProperty("value").GetBoolean();
                        OnSensorUpdate?.Invoke(measurement, boolValue);
                    }
                    catch (InvalidOperationException)
                    {
                        var valueStr = json.RootElement.GetProperty("value").GetString();
                        if (bool.TryParse(valueStr, out bool parsedBool))
                        {
                            OnSensorUpdate?.Invoke(measurement, parsedBool);
                        }
                        else
                        {
                            Console.WriteLine($"Unsupported value format for measurement: {measurement}");
                        }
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
