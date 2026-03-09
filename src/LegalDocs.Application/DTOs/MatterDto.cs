using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.DTOs;

public record MatterDto(
    Guid Id,
    string MatterNumber,
    string Title,
    string ClientName,
    string? Description,
    MatterStatus Status,
    string ResponsibleAttorney,
    DateTime OpenedDate,
    DateTime? ClosedDate,
    int DocumentCount,
    DateTime CreatedAt);
