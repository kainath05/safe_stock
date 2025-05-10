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

        /// <summary>
        /// Initializes a new instance of the IoTHubService class with specified settings.
        /// Configures the EventProcessorClient for receiving data from Azure IoT Hub.
        /// </summary>
        /// <param name="settings">Configuration settings for Azure IoT Hub and Blob Storage.</param>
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

        /// <summary>
        /// Starts listening for events from Azure IoT Hub using the EventProcessorClient.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the listening operation.</param>
        /// <returns>A Task representing the asynchronous operation.</returns>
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
                _processor.ProcessEventAsync -= ProcessEventHandler;
                _processor.ProcessErrorAsync -= ProcessErrorHandler;
            }
        }

        /// <summary>
        /// Handles incoming events from Azure IoT Hub, processes the data, and triggers relevant events.
        /// </summary>
        /// <param name="eventArgs">Event arguments containing the event data.</param>
        /// <returns>A Task representing the asynchronous operation.</returns>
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

        /// <summary>
        /// Handles any errors encountered during event processing.
        /// </summary>
        /// <param name="eventArgs">Error arguments containing details about the error.</param>
        /// <returns>A Task representing the completion of error handling.</returns>
        private Task ProcessErrorHandler(ProcessErrorEventArgs eventArgs)
        {
            Console.WriteLine($"Error in Event Processor: {eventArgs.Exception.Message}");
            return Task.CompletedTask;
        }

        /// <summary>
        /// Stops listening for events from Azure IoT Hub.
        /// </summary>
        /// <returns>A Task representing the asynchronous operation.</returns>
        public async Task StopListeningAsync()
        {
            await _processor.StopProcessingAsync();
        }
    }
}
