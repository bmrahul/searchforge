using SearchForge.Models;

namespace SearchForge.Service.Contracts
{
    public interface IAzureAISearchService
    {
        Task<List<AzureCustomResult>> SearchResultByAIService(string input);
    }
}
