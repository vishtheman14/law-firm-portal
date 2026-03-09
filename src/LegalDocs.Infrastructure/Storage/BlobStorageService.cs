using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using LegalDocs.Application.Interfaces;

namespace LegalDocs.Infrastructure.Storage;

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobContainerClient _containerClient;

    public BlobStorageService(BlobServiceClient blobServiceClient)
    {
        _containerClient = blobServiceClient.GetBlobContainerClient("legal-documents");
    }

    public async Task<string> UploadAsync(Guid matterId, string fileName, Stream content, string contentType, CancellationToken ct = default)
    {
        // Organize blobs by matter: {matterId}/{timestamp}_{fileName}
        var blobPath = $"{matterId}/{DateTime.UtcNow:yyyyMMddHHmmss}_{fileName}";
        var blobClient = _containerClient.GetBlobClient(blobPath);

        var headers = new BlobHttpHeaders { ContentType = contentType };
        await blobClient.UploadAsync(content, new BlobUploadOptions { HttpHeaders = headers }, ct);

        return blobPath;
    }

    public async Task<Stream> DownloadAsync(string blobPath, CancellationToken ct = default)
    {
        var blobClient = _containerClient.GetBlobClient(blobPath);
        var response = await blobClient.DownloadStreamingAsync(cancellationToken: ct);
        return response.Value.Content;
    }

    public async Task DeleteAsync(string blobPath, CancellationToken ct = default)
    {
        var blobClient = _containerClient.GetBlobClient(blobPath);
        await blobClient.DeleteIfExistsAsync(cancellationToken: ct);
    }

    public Task<Uri> GetDownloadUriAsync(string blobPath, TimeSpan expiry, CancellationToken ct = default)
    {
        var blobClient = _containerClient.GetBlobClient(blobPath);

        // Generate SAS token for time-limited download
        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _containerClient.Name,
            BlobName = blobPath,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.Add(expiry)
        };
        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        var sasUri = blobClient.GenerateSasUri(sasBuilder);
        return Task.FromResult(sasUri);
    }
}
