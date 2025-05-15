using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Config
{
    public class Settings
    {
        public string FireBaseApiKey { get; set; }
        public string FireBaseAuthDomain { get; set; }
        public string FireBaseDbUrl { get; set; }
        public string EventHubsConnectionString { get; set; }
        public string ConsumerGroup { get; set; }
        public List<string> DeviceIds { get; set; }
        public string StorageConnectionString { get; set; }
        public string BlobContainerName { get; set; }
        public string IoTHubConnectionString { get; set; }
    }
}
