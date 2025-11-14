using Azure;
using Azure.Data.Tables;
using System;

namespace ABCRetailFunctionApp.Models
{
    public class OrderLog : ITableEntity
    {
        public string PartitionKey { get; set; } = "Order";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime ReceivedOn { get; set; } = DateTime.UtcNow;
    }
}

