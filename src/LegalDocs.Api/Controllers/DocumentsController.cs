using LegalDocs.Application.DTOs;
using LegalDocs.Application.Services;
using LegalDocs.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LegalDocs.Api.Controllers;

[ApiController]
[Route("api/matters/{matterId:guid}/documents")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly DocumentService _documentService;

    public DocumentsController(DocumentService documentService) => _documentService = documentService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DocumentDto>>> GetByMatter(Guid matterId, CancellationToken ct) =>
        Ok(await _documentService.GetByMatterAsync(matterId, ct));

    [HttpPost]
    public async Task<ActionResult<Guid>> Upload(
        Guid matterId,
        IFormFile file,
        [FromForm] DocumentCategory category,
        [FromForm] string? description,
        CancellationToken ct)
    {
        var userId = User.FindFirst("oid")?.Value ?? "anonymous";

        using var stream = file.OpenReadStream();
        var id = await _documentService.UploadAsync(
            matterId, file.FileName, stream, file.ContentType,
            file.Length, category, description, userId, ct);

        return CreatedAtAction(nameof(GetByMatter), new { matterId }, id);
    }

    [HttpGet("{documentId:guid}/download")]
    public async Task<IActionResult> Download(Guid matterId, Guid documentId, CancellationToken ct)
    {
        var (content, fileName, contentType) = await _documentService.DownloadAsync(documentId, ct);
        return File(content, contentType, fileName);
    }

    [HttpGet("{documentId:guid}/link")]
    public async Task<ActionResult<string>> GetDownloadLink(Guid matterId, Guid documentId, CancellationToken ct)
    {
        var uri = await _documentService.GetDownloadLinkAsync(documentId, ct);
        return Ok(new { downloadUrl = uri.ToString() });
    }

    [HttpDelete("{documentId:guid}")]
    public async Task<IActionResult> Delete(Guid matterId, Guid documentId, CancellationToken ct)
    {
        await _documentService.DeleteAsync(documentId, ct);
        return NoContent();
    }
}
