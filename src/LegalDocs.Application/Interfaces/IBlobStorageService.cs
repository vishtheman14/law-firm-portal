namespace LegalDocs.Application.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadAsync(Guid matterId, string fileName, Stream content, string contentType, CancellationToken ct = default);
    Task<Stream> DownloadAsync(string blobPath, CancellationToken ct = default);
    Task DeleteAsync(string blobPath, CancellationToken ct = default);
    Task<Uri> GetDownloadUriAsync(string blobPath, TimeSpan expiry, CancellationToken ct = default);
}
