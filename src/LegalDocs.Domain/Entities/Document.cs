namespace LegalDocs.Domain.Entities;

public class Document
{
    public Guid Id { get; set; }
    public Guid MatterId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string BlobPath { get; set; } = string.Empty;   // Azure Blob Storage path
    public string? Description { get; set; }
    public string UploadedBy { get; set; } = string.Empty;  // Entra user ID
    public int Version { get; set; } = 1;
    public DocumentCategory Category { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Matter Matter { get; set; } = null!;
}
