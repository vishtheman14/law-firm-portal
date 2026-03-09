namespace LegalDocs.Application.DTOs;

public record CreateMatterRequest(
    string MatterNumber,
    string Title,
    string ClientName,
    string? Description,
    string ResponsibleAttorney);
