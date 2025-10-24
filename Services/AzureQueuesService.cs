using Azure.Storage.Queues;
using System.Threading.Tasks;

namespace CLDV6212_POE.Services
{
    public class AzureQueueService
    {
        private readonly QueueServiceClient _queueServiceClient;
        private readonly string _queueName;

        public AzureQueueService(string connectionString, string queueName)
        {
            _queueServiceClient = new QueueServiceClient(connectionString);
            _queueName = queueName;
        }

        public async Task SendMessageAsync(string message)
        {
            var queueClient = _queueServiceClient.GetQueueClient(_queueName);
            await queueClient.CreateIfNotExistsAsync();
            await queueClient.SendMessageAsync(message);
        }
    }
}
