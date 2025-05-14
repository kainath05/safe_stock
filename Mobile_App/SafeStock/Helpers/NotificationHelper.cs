//using Plugin.LocalNotification;

//namespace SafeStock.Helpers
//{
//    public static class NotificationHelper
//    {
//        /// <summary>
//        /// Sends a local push notification with the specified title and message.
//        /// </summary>
//        /// <param name="title">Title of the notification.</param>
//        /// <param name="message">Message of the notification.</param>
//        public static void SendLocalNotification(string title, string message)
//        {
//            var notification = new NotificationRequest
//            {
//                NotificationId = 1000, 
//                Title = title,
//                Description = message,
//                Schedule = new NotificationRequestSchedule
//                {
//                    NotifyTime = DateTime.Now.AddSeconds(1)
//                }
//            };

//            LocalNotificationCenter.Current.Show(notification);
//        }
//    }
//}
