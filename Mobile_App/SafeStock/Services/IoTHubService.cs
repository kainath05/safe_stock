using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Processor;
using Azure.Storage.Blobs;
using SafeStock.Config;
using SafeStock.Handlers;
using SafeStock.Interfaces;
using System.Text;
using System.Text.Json;
using Microsoft.Azure.Devices;
using Microsoft.Azure.Devices.Shared;

namespace SafeStock.Services
{
    public class IoTHubService
    {
        private readonly Settings _settings;
        private readonly Dictionary<string, ISensorHandler> _sensorHandlers;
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
            _sensorHandlers = InitializeSensorHandlers();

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
        /// Initializes a dictionary of sensor handlers, mapping measurement types (such as "GPS", "TEMPERATURE", etc.) to corresponding sensor handler objects.
        /// This dictionary is used to route sensor data to the correct handler based on the measurement type in the event payload.
        /// </summary>
        /// <returns>A dictionary where the keys are measurement types (e.g., "GPS", "TEMPERATURE"), and the values are instances of the respective sensor handlers.</returns>
        private Dictionary<string, ISensorHandler> InitializeSensorHandlers()
        {
            return new Dictionary<string, ISensorHandler>
            {
                { "GPS", new GpsSensorHandler((lat, lon) => OnGpsUpdate?.Invoke(lat, lon)) },
                { "TEMPERATURE", new ClimateSensorHandler((measurement, value) => OnClimateUpdate?.Invoke(measurement, value)) },
                { "HUMIDITY", new ClimateSensorHandler((measurement, value) => OnClimateUpdate?.Invoke(measurement, value)) },
                { "LOUDNESS", new LoudnessSensorHandler((measurement, value) => OnLoudnessUpdate?.Invoke(measurement, value)) },
                { "MOTION", new BooleanSensorHandler((measurement, value) => OnSensorUpdate?.Invoke(measurement, value)) },
                { "DOOR", new BooleanSensorHandler((measurement, value) => OnSensorUpdate?.Invoke(measurement, value)) },
                {"MOVEMENT", new BooleanSensorHandler((measurement, value) => OnSensorUpdate?.Invoke(measurement, value)) }
            };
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
        /// Asynchronously processes an event when new sensor data is received. The event is expected to contain JSON data, which is parsed and handled based on the measurement type.
        /// The method identifies the device by its ID and invokes the appropriate sensor handler based on the measurement type in the payload.
        /// </summary>
        /// <param name="eventArgs">The event arguments containing the event data to be processed.</param>
        /// <returns>The task completes when the event has been processed and the checkpoint is updated.</returns>
        private async Task ProcessEventHandler(ProcessEventArgs eventArgs)
        {
            var deviceId = eventArgs.Data?.SystemProperties["iothub-connection-device-id"]?.ToString();
            if (_settings.DeviceIds.Contains(deviceId))
            {
                var payload = Encoding.UTF8.GetString(eventArgs.Data.Body.ToArray());
                var json = JsonDocument.Parse(payload).RootElement;

                var measurement = json.GetProperty("measurement").GetProperty("name").GetString();
                if (measurement != null && _sensorHandlers.ContainsKey(measurement))
                {
                    _sensorHandlers[measurement].HandleSensorData(json);
                }
                else
                {
                    Console.WriteLine($"Unsupported measurement: {measurement}");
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
            if (_processor != null)
            {
                await _processor.StopProcessingAsync();
                _processor.ProcessEventAsync -= ProcessEventHandler;
                _processor.ProcessErrorAsync -= ProcessErrorHandler;
                Console.WriteLine("Stopped listening to IoT Hub.");
            }
        }


        public async Task InvokeDirectMethodAsync(string deviceId, string methodName, object payload)
        {
            using var serviceClient = ServiceClient.CreateFromConnectionString(_settings.IoTHubConnectionString);
            var methodInvocation = new CloudToDeviceMethod(methodName)
            {
                ResponseTimeout = TimeSpan.FromSeconds(10)
            };
            methodInvocation.SetPayloadJson(JsonSerializer.Serialize(payload));

            var response = await serviceClient.InvokeDeviceMethodAsync(deviceId, methodInvocation);
            Console.WriteLine($"Response from device: {response.Status}, payload: {response.GetPayloadAsJson()}");
        }

        public async Task<Twin> GetDeviceTwinAsync(string deviceId)
        {
            using var registryManager = RegistryManager.CreateFromConnectionString(_settings.IoTHubConnectionString);
            return await registryManager.GetTwinAsync(deviceId);
        }

        public async Task UpdateDeviceTwinAsync(string deviceId, Dictionary<string, object> desiredProperties)
        {
            using var registryManager = RegistryManager.CreateFromConnectionString(_settings.IoTHubConnectionString);
            var twin = await registryManager.GetTwinAsync(deviceId);

            var patch = new
            {
                properties = new
                {
                    desired = desiredProperties
                }
            };

            var patchJson = JsonSerializer.Serialize(patch);
            await registryManager.UpdateTwinAsync(deviceId, patchJson, twin.ETag);
        }
    }
}
