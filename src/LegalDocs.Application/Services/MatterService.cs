using LegalDocs.Application.DTOs;
using LegalDocs.Application.Interfaces;
using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.Services;

public class MatterService
{
    private readonly IMatterRepository _matterRepo;
    private readonly IUnitOfWork _unitOfWork;

    public MatterService(IMatterRepository matterRepo, IUnitOfWork unitOfWork)
    {
        _matterRepo = matterRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MatterDto>> GetAllAsync(CancellationToken ct)
    {
        var matters = await _matterRepo.GetAllAsync(ct);
        return matters.Select(m => new MatterDto(
            m.Id, m.MatterNumber, m.Title, m.ClientName, m.Description,
            m.Status, m.ResponsibleAttorney, m.OpenedDate, m.ClosedDate,
            m.Documents.Count, m.CreatedAt)).ToList();
    }

    public async Task<IReadOnlyList<MatterDto>> SearchAsync(string? searchTerm, MatterStatus? status, CancellationToken ct)
    {
        var matters = await _matterRepo.SearchAsync(searchTerm, status, ct);
        return matters.Select(m => new MatterDto(
            m.Id, m.MatterNumber, m.Title, m.ClientName, m.Description,
            m.Status, m.ResponsibleAttorney, m.OpenedDate, m.ClosedDate,
            m.Documents.Count, m.CreatedAt)).ToList();
    }

    public async Task<MatterDetailDto> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var matter = await _matterRepo.GetByIdWithDocumentsAsync(id, ct)
            ?? throw new KeyNotFoundException($"Matter {id} not found.");

        var docs = matter.Documents.Select(d => new DocumentDto(
            d.Id, d.FileName, d.ContentType, d.FileSizeBytes, d.Description,
            d.Category, d.UploadedBy, d.Version, d.UploadedAt)).ToList();

        return new MatterDetailDto(
            matter.Id, matter.MatterNumber, matter.Title, matter.ClientName,
            matter.Description, matter.Status, matter.ResponsibleAttorney,
            matter.OpenedDate, matter.ClosedDate, docs, matter.CreatedAt);
    }

    public async Task<Guid> CreateAsync(CreateMatterRequest request, CancellationToken ct)
    {
        var matter = new Matter
        {
            Id = Guid.NewGuid(),
            MatterNumber = request.MatterNumber,
            Title = request.Title,
            ClientName = request.ClientName,
            Description = request.Description,
            ResponsibleAttorney = request.ResponsibleAttorney,
            Status = MatterStatus.Active,
            OpenedDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _matterRepo.AddAsync(matter, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return matter.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateMatterRequest request, CancellationToken ct)
    {
        var matter = await _matterRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Matter {id} not found.");

        matter.Title = request.Title;
        matter.ClientName = request.ClientName;
        matter.Description = request.Description;
        matter.Status = request.Status;
        matter.ResponsibleAttorney = request.ResponsibleAttorney;
        matter.UpdatedAt = DateTime.UtcNow;

        if (request.Status == MatterStatus.Closed && matter.ClosedDate is null)
            matter.ClosedDate = DateTime.UtcNow;

        _matterRepo.Update(matter);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var matter = await _matterRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Matter {id} not found.");

        _matterRepo.Delete(matter);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
