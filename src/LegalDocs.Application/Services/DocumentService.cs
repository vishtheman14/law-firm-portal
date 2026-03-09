using LegalDocs.Application.DTOs;
using LegalDocs.Application.Interfaces;
using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.Services;

public class DocumentService
{
    private readonly IDocumentRepository _docRepo;
    private readonly IMatterRepository _matterRepo;
    private readonly IBlobStorageService _blobService;
    private readonly IUnitOfWork _unitOfWork;

    public DocumentService(
        IDocumentRepository docRepo,
        IMatterRepository matterRepo,
        IBlobStorageService blobService,
        IUnitOfWork unitOfWork)
    {
        _docRepo = docRepo;
        _matterRepo = matterRepo;
        _blobService = blobService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<DocumentDto>> GetByMatterAsync(Guid matterId, CancellationToken ct)
    {
        var docs = await _docRepo.GetByMatterIdAsync(matterId, ct);
        return docs.Select(d => new DocumentDto(
            d.Id, d.FileName, d.ContentType, d.FileSizeBytes, d.Description,
            d.Category, d.UploadedBy, d.Version, d.UploadedAt)).ToList();
    }

    public async Task<Guid> UploadAsync(
        Guid matterId, string fileName, Stream content, string contentType,
        long fileSize, DocumentCategory category, string? description,
        string uploadedBy, CancellationToken ct)
    {
        // Verify matter exists
        _ = await _matterRepo.GetByIdAsync(matterId, ct)
            ?? throw new KeyNotFoundException($"Matter {matterId} not found.");

        // Upload to Azure Blob Storage
        var blobPath = await _blobService.UploadAsync(matterId, fileName, content, contentType, ct);

        var document = new Document
        {
            Id = Guid.NewGuid(),
            MatterId = matterId,
            FileName = fileName,
            ContentType = contentType,
            FileSizeBytes = fileSize,
            BlobPath = blobPath,
            Description = description,
            Category = category,
            UploadedBy = uploadedBy,
            Version = 1,
            UploadedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _docRepo.AddAsync(document, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return document.Id;
    }

    public async Task<(Stream Content, string FileName, string ContentType)> DownloadAsync(Guid documentId, CancellationToken ct)
    {
        var doc = await _docRepo.GetByIdAsync(documentId, ct)
            ?? throw new KeyNotFoundException($"Document {documentId} not found.");

        var stream = await _blobService.DownloadAsync(doc.BlobPath, ct);
        return (stream, doc.FileName, doc.ContentType);
    }

    public async Task<Uri> GetDownloadLinkAsync(Guid documentId, CancellationToken ct)
    {
        var doc = await _docRepo.GetByIdAsync(documentId, ct)
            ?? throw new KeyNotFoundException($"Document {documentId} not found.");

        return await _blobService.GetDownloadUriAsync(doc.BlobPath, TimeSpan.FromMinutes(15), ct);
    }

    public async Task DeleteAsync(Guid documentId, CancellationToken ct)
    {
        var doc = await _docRepo.GetByIdAsync(documentId, ct)
            ?? throw new KeyNotFoundException($"Document {documentId} not found.");

        await _blobService.DeleteAsync(doc.BlobPath, ct);
        _docRepo.Delete(doc);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
