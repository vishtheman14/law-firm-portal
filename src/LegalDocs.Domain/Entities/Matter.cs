namespace LegalDocs.Domain.Entities;

public class Matter
{
    public Guid Id { get; set; }
    public string MatterNumber { get; set; } = string.Empty;  // e.g., "2024-001234"
    public string Title { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MatterStatus Status { get; set; } = MatterStatus.Active;
    public string ResponsibleAttorney { get; set; } = string.Empty;
    public DateTime OpenedDate { get; set; }
    public DateTime? ClosedDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
