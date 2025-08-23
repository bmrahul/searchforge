using Azure;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Models;
using SearchForge.Models;
using SearchForge.Service.Contracts;

namespace SearchForge.Service.Implementation
{
    public class AzureAISearchService : IAzureAISearchService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AzureAISearchService> _logger;

        private readonly string _azureSearchServiceEndpoint;
        private readonly string _azureSearchIndexName;
        private readonly string _azureSearchApiKey;
        private readonly string _azureQueryKey;

        public AzureAISearchService(IConfiguration configuration, ILogger<AzureAISearchService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            _azureSearchServiceEndpoint = _configuration["AISearchServiceEndpoint"] ?? throw new ArgumentNullException("Azure Search Service Endpoint is not configured.");
            _azureSearchIndexName = _configuration["AISearchIndexName"] ?? throw new ArgumentNullException("Azure Search Index Name is not configured.");
            _azureSearchApiKey = _configuration["AISearchApiKey"] ?? throw new ArgumentNullException("Azure Search API Key is not configured.");
            _azureQueryKey = _configuration["QueryKey"] ?? throw new ArgumentNullException("Azure Query Key is not configured.");
        }

        public async Task<List<AzureCustomResult>> SearchResultByAIService(string input)
        {
            List<AzureCustomResult> output = new List<AzureCustomResult>();
            AzureKeyCredential credential = new AzureKeyCredential(_azureQueryKey);
            var client = new SearchIndexClient(new Uri(_azureSearchServiceEndpoint), credential);
            var searchClient = client.GetSearchClient(_azureSearchIndexName);

            var response = await searchClient.SearchAsync<Indexes>(input);
            await foreach (SearchResult<Indexes> result in response.Value.GetResultsAsync())
            {
                AzureCustomResult res = new AzureCustomResult();
                {
                    res.name = result.Document.MetadataStorageName;
                    res.score = result.Document.SearchScore;
                    res.content = result.Document.Content;
                    res.url = result.Document.MetadataStoragePath;
                    res.contect_type = result.Document.MetadataContentType;
                }
                output.Add(res);
                _logger.LogInformation($"Found result: {result.Document.MetadataStorageName} with score {result.Document.SearchScore}");
            }
            return output;
        }
    }
}
