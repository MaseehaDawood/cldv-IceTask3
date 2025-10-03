using System;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MyFunctions
{
    public class QueueToTableFunction
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly ILogger _logger;

        public QueueToTableFunction(TableServiceClient tableServiceClient, ILoggerFactory loggerFactory)
        {
            _tableServiceClient = tableServiceClient;
            _logger = loggerFactory.CreateLogger<QueueToTableFunction>();
        }

        [Function("QueueToTable")]
        public async Task RunAsync(
            [QueueTrigger("my-queue", Connection = "AzureWebJobsStorage")] string queueMessage,
            FunctionContext context)
        {
            _logger.LogInformation($"Received queue message: {queueMessage}");

            var tableClient = _tableServiceClient.GetTableClient("MyTable");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity
            {
                PartitionKey = "queue",
                RowKey = Guid.NewGuid().ToString(),
            };
            entity["Message"] = queueMessage;
            entity["CreatedOn"] = DateTimeOffset.UtcNow;

            await tableClient.AddEntityAsync(entity);

            _logger.LogInformation($"Wrote entity to table: PartitionKey={entity.PartitionKey}, RowKey={entity.RowKey}");
        }
    }
}
