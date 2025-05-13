using System.Net.Http.Headers;
using System.Text.Json;
using SafeStock.Config;

namespace SafeStock.Services
{
    public class FirebaseNotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _fcmServerKey;

        public FirebaseNotificationService(Settings settings)
        {
            _httpClient = new HttpClient();
            _fcmServerKey = settings.FireBaseFcmServerKey;
        }

        /// <summary>
        /// Sends a push notification using Firebase Cloud Messaging (FCM).
        /// </summary>
        /// <param name="deviceToken">The FCM device token to which the notification is sent.</param>
        /// <param name="title">The title of the notification.</param>
        /// <param name="message">The body of the notification.</param>
        public async Task SendPushNotificationAsync(string deviceToken, string title, string message)
        {
            if (string.IsNullOrEmpty(_fcmServerKey))
                throw new InvalidOperationException("FCM Server Key is not set.");

            var notification = new
            {
                to = deviceToken,
                notification = new
                {
                    title = title,
                    body = message
                },
                data = new
                {
                    type = "MOVEMENT_ALERT",
                    asset = title,
                    message = message
                }
            };

            var requestContent = new StringContent(JsonSerializer.Serialize(notification), System.Text.Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("key", "=" + _fcmServerKey);
            var response = await _httpClient.PostAsync("https://fcm.googleapis.com/fcm/send", requestContent);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Failed to send push notification: {response.StatusCode} - {response.ReasonPhrase}");
            }
        }
    }
}
