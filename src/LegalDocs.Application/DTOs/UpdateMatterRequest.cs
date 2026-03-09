using LegalDocs.Domain.Entities;

namespace LegalDocs.Application.DTOs;

public record UpdateMatterRequest(
    string Title,
    string ClientName,
    string? Description,
    MatterStatus Status,
    string ResponsibleAttorney);
