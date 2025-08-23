using Azure.Data.Tables;
using SearchForge.Data;
using SearchForge.Models;
using SearchForge.Service.Contracts;

namespace SearchForge.Service.Implementation
{
    public class AzureTableStorageService : IAzureTableStorageService
    {
        private readonly SearchForgeContext _context;
        private readonly IConfigurationSection _configStorage;
        public AzureTableStorageService(SearchForgeContext context, IConfiguration configuration)
        {
            _context = context;
            _configStorage = configuration.GetSection("TableStorage");
        }

        public async Task<TableClient> GetTableClient()
        {
            var storageConnectionString = _configStorage["ConnectionString"];
            var tableName = _configStorage["TableName"];
            if (string.IsNullOrEmpty(storageConnectionString) || string.IsNullOrEmpty(tableName))
            {
                throw new InvalidOperationException("Storage connection string or table name is not configured.");
            }
            TableServiceClient tableServiceClient = new TableServiceClient(storageConnectionString);
            TableClient tableClient = tableServiceClient.GetTableClient(tableName);
            await tableClient.CreateIfNotExistsAsync();
            return tableClient;
        }

        public async Task<List<AISearchConfig>> GetConfigsList(string product)
        {
            TableClient tableClient = await GetTableClient();
            List<AISearchConfig> indexes = new List<AISearchConfig>();
            string filter = TableClient.CreateQueryFilter($"Product eq {product}");
            await foreach (AISearchConfig config in tableClient.QueryAsync<AISearchConfig>(filter))
            {
                indexes.Add(config);
            }
            return indexes;
        }

        public List<AISearchConfig> GetIndexConfig(string product)
        {
            List<IndexConfig> indexConfigs = _context.IndexConfigs
                .Where(c => c.Product == product)
                .ToList();

            // Map IndexConfig to AISearchConfig
            List<AISearchConfig> configs = indexConfigs.Select(indexConfig => new AISearchConfig
            {
                AISearchEndpoint = indexConfig.AISearchEndpoint,
                QueryKey = indexConfig.QueryKey,
                Indexes = indexConfig.Indexes,
                Product = indexConfig.Product
            }).ToList();

            return configs;
        }
    }
}
