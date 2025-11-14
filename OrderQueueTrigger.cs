using System.Threading.Tasks;
using Azure.Data.Tables;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using ABCRetailFunctionApp.Models;
using System;

namespace ABCRetailFunctionApp.Functions
{
    public class OrderQueueTrigger
    {
        [FunctionName("OrderQueueTrigger")]
        public async Task Run(
            [QueueTrigger("orders", Connection = "AzureWebJobsStorage")] string queueMessage,
            ILogger log)
        {
            log.LogInformation($"OrderQueueTrigger received: {queueMessage}");

            // Get storage connection
            string conn = Environment.GetEnvironmentVariable("AzureWebJobsStorage")
                          ?? throw new Exception("Missing AzureWebJobsStorage");

            // Table name
            string tableName = Environment.GetEnvironmentVariable("OrderLogTable") ?? "OrderLogs";

            // Create Table client
            var tableClient = new TableClient(conn, tableName);
            await tableClient.CreateIfNotExistsAsync();

            // Save message as a log
            var logEntry = new OrderLog
            {
                PartitionKey = "Order",
                RowKey = Guid.NewGuid().ToString(),
                Message = queueMessage,
                ReceivedOn = DateTime.UtcNow
            };
            await tableClient.AddEntityAsync(logEntry);

            log.LogInformation("Saved to OrderLogs table.");
        }
    }
}


