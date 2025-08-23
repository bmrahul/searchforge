using Azure;
using Azure.Data.Tables;

namespace SearchForge.Models
{
    public class AISearchConfig : ITableEntity
    {
        public string AISearchEndpoint { get; set; }
        public string QueryKey { get; set; }
        public string Indexes { get; set; }
        public string Product { get; set; }
        string ITableEntity.PartitionKey { get; set; }
        string ITableEntity.RowKey { get; set; }
        DateTimeOffset? ITableEntity.Timestamp { get; set; }
        ETag ITableEntity.ETag { get; set; }
    }
}
