using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.Interfaces;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Document>> GetByMatterIdAsync(Guid matterId, CancellationToken ct = default);
    Task<Document> AddAsync(Document document, CancellationToken ct = default);
    void Update(Document document);
    void Delete(Document document);
}
