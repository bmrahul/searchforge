using Azure.Storage.Blobs;
using SearchForge.Service.Contracts;

namespace SearchForge.Service.Implementation
{
    public class AzureBlobStorageService : IAzureBlobStorageService
    {
        private readonly IConfiguration _configuration;
        private readonly IConfigurationSection _configStorage;

        public AzureBlobStorageService(IConfiguration configuration)
        {
            _configuration = configuration;
            _configStorage = _configuration.GetSection("Storage");
        }

        public List<string> GetBlobFileNames()
        {
            var blobFileNames = new List<string>();
            var storageConnectionString = _configStorage["ConnectionString"];
            var containerName = _configStorage["ContainerName"];
            if (string.IsNullOrEmpty(storageConnectionString) || string.IsNullOrEmpty(containerName))
            {
                throw new InvalidOperationException("Storage connection string or container name is not configured.");
            }
            BlobServiceClient blobServiceClient = new BlobServiceClient(storageConnectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            foreach (var blobItem in containerClient.GetBlobs())
            {
                blobFileNames.Add(blobItem.Name);
            }
            return blobFileNames;
        }
    }
}
