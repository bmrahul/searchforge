using Azure.Data.Tables;
using SearchForge.Models;

namespace SearchForge.Service.Contracts
{
    public interface IAzureTableStorageService
    {
        Task<TableClient> GetTableClient();
        Task<List<AISearchConfig>> GetConfigsList(string product);
        List<AISearchConfig> GetIndexConfig(string product);
    }
}
