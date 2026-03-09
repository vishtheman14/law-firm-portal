using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.DTOs;

public record DocumentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string? Description,
    DocumentCategory Category,
    string UploadedBy,
    int Version,
    DateTime UploadedAt);
