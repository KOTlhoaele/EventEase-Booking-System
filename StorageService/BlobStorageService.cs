using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using CLDV6211_POE_EventEase.StorageService;
using Microsoft.Extensions.Configuration;

/*
    Reference List:
    1. Microsoft (June 8-12, 2026). Azure Storage Blobs client library for .NET - version 12.28.0. 
       [Online]. Available at: https://learn.microsoft.com/en-us/dotnet/api/overview/azure/storage.blobs-readme 
       [Accessed: 07 May 2026]

    2. Microsoft (June 8-12, 2026). Quickstart: Azure Blob Storage client library for .NET. 
       [Online]. Available at: https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet 
       [Accessed: 07 May 2026]

    3. OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
       https://chat.openai.com/chat 
       [Accessed 07 May 2026]
*/

/* Code Attribution:
    This implementation of the blob storage service is to manage file uploads to Azure Blob Storage which makes use of
    the BlobServiceClient for container management and file streaming. 
    The logic follows Azure SDK for .NET best practices, with
    patterns for service injection and configuration retrieval helped by OpenAI's ChatGPT.
*/
public class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName = "venue-images";

    public BlobStorageService(IConfiguration configuration)
    {
        //Thus fetches from connection strings or the app settings in Azure
        string connectionString = configuration.GetConnectionString("AzureBlobStorage")
            ?? configuration["AzureBlobStorage"];

        if (string.IsNullOrEmpty(connectionString))
            throw new ArgumentNullException("AzureBlobStorage", "Connection string is missing!");

        _blobServiceClient = new BlobServiceClient(connectionString);
    }

    public async Task<string> UploadFileAsync(IFormFile file)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var blobClient = containerClient.GetBlobClient(fileName);

        using (var stream = file.OpenReadStream())
        {
            await blobClient.UploadAsync(stream, overwrite: true);
        }

        return blobClient.Uri.ToString();
    }
}