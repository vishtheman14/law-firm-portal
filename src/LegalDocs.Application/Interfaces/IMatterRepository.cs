using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.Interfaces;

public interface IMatterRepository
{
    Task<Matter?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Matter?> GetByIdWithDocumentsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Matter>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Matter>> SearchAsync(string? searchTerm, MatterStatus? status, CancellationToken ct = default);
    Task<Matter> AddAsync(Matter matter, CancellationToken ct = default);
    void Update(Matter matter);
    void Delete(Matter matter);
}
