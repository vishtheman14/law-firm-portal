using LegalDocs.Application.Interfaces;
using LegalDocs.Domain.Entities;
using LegalDocs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LegalDocs.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly LegalDocsDbContext _context;

    public DocumentRepository(LegalDocsDbContext context) => _context = context;

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Documents.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Document>> GetByMatterIdAsync(Guid matterId, CancellationToken ct = default) =>
        await _context.Documents
            .Where(d => d.MatterId == matterId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync(ct);

    public async Task<Document> AddAsync(Document document, CancellationToken ct = default)
    {
        await _context.Documents.AddAsync(document, ct);
        return document;
    }

    public void Update(Document document) => _context.Documents.Update(document);

    public void Delete(Document document) => _context.Documents.Remove(document);
}
