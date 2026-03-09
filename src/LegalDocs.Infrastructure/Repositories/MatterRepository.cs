using LegalDocs.Application.Interfaces;
using LegalDocs.Domain.Entities;
using LegalDocs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LegalDocs.Infrastructure.Repositories;

public class MatterRepository : IMatterRepository
{
    private readonly LegalDocsDbContext _context;

    public MatterRepository(LegalDocsDbContext context) => _context = context;

    public async Task<Matter?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Matters.FindAsync(new object[] { id }, ct);

    public async Task<Matter?> GetByIdWithDocumentsAsync(Guid id, CancellationToken ct = default) =>
        await _context.Matters
            .Include(m => m.Documents)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<IReadOnlyList<Matter>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Matters
            .Include(m => m.Documents)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Matter>> SearchAsync(string? searchTerm, MatterStatus? status, CancellationToken ct = default)
    {
        var query = _context.Matters.Include(m => m.Documents).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(m =>
                m.Title.ToLower().Contains(term) ||
                m.MatterNumber.ToLower().Contains(term) ||
                m.ClientName.ToLower().Contains(term));
        }

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        return await query.OrderByDescending(m => m.CreatedAt).ToListAsync(ct);
    }

    public async Task<Matter> AddAsync(Matter matter, CancellationToken ct = default)
    {
        await _context.Matters.AddAsync(matter, ct);
        return matter;
    }

    public void Update(Matter matter) => _context.Matters.Update(matter);

    public void Delete(Matter matter) => _context.Matters.Remove(matter);
}
