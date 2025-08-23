namespace SearchForge.Service.Contracts
{
    public interface IAzureBlobStorageService
    {
        //List<string> GetBlobNames();
        //List<string> GetBlobNames(string containerName);

        List<string> GetBlobFileNames();
    }
}
