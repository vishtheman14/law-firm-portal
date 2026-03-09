using LegalDocs.Application.Interfaces;

namespace LegalDocs.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly LegalDocsDbContext _context;

    public UnitOfWork(LegalDocsDbContext context) => _context = context;

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
