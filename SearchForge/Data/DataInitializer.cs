using Microsoft.EntityFrameworkCore;
using SearchForge.Models;

namespace SearchForge.Data
{
    public static class DataInitializer
    {
        public static void Seed(this ModelBuilder builder)
        {
            builder.Entity<IndexConfig>().HasData(
                new IndexConfig { Id = 1, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "aisearch-index", Product = "First" },
                new IndexConfig { Id = 2, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "app-first-ai-index", Product = "First" },
                new IndexConfig { Id = 3, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "appsearchzipfiles-index", Product = "First" },
                new IndexConfig { Id = 4, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "azureblob-appsearch-index", Product = "First" },
                new IndexConfig { Id = 5, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "azureblob-index", Product = "First" },
                new IndexConfig { Id = 6, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "fileserveraisearch-index", Product = "First" },
                new IndexConfig { Id = 7, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "fileserveraisearch1-index", Product = "First" },
                new IndexConfig { Id = 8, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "fileservertest-index", Product = "First" },
                new IndexConfig { Id = 9, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "firstdev-index", Product = "First" },
                new IndexConfig { Id = 10, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "firstfiletest-index", Product = "First" },
                new IndexConfig { Id = 11, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "testdataset-index", Product = "First" },
                new IndexConfig { Id = 12, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-aisearch-index", Product = "Alirts" },
                new IndexConfig { Id = 13, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "app-alirts-ai-index", Product = "Alirts" },
                new IndexConfig { Id = 14, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-appsearchzipfiles-index", Product = "Alirts" },
                new IndexConfig { Id = 15, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-azureblob-appsearch-index", Product = "Alirts" },
                new IndexConfig { Id = 16, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-azureblob-index", Product = "Alirts" },
                new IndexConfig { Id = 17, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-fileserveraisearch-index", Product = "Alirts" },
                new IndexConfig { Id = 18, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-fileserveraisearch1-index", Product = "Alirts" },
                new IndexConfig { Id = 19, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-fileservertest-index", Product = "Alirts" },
                new IndexConfig { Id = 20, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirtsdev-index", Product = "Alirts" },
                new IndexConfig { Id = 21, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirtsfiletest-index", Product = "Alirts" },
                new IndexConfig { Id = 22, AISearchEndpoint = "https://first-searchservice.search.windows.net", Indexes = "alirts-testdataset-index", Product = "Alirts" }
            );
        }
    }
}
