using LegalDocs.Application.DTOs;
using LegalDocs.Application.Services;
using LegalDocs.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LegalDocs.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MattersController : ControllerBase
{
    private readonly MatterService _matterService;

    public MattersController(MatterService matterService) => _matterService = matterService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MatterDto>>> GetAll(CancellationToken ct) =>
        Ok(await _matterService.GetAllAsync(ct));

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<MatterDto>>> Search(
        [FromQuery] string? q, [FromQuery] MatterStatus? status, CancellationToken ct) =>
        Ok(await _matterService.SearchAsync(q, status, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MatterDetailDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await _matterService.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateMatterRequest request, CancellationToken ct)
    {
        var id = await _matterService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateMatterRequest request, CancellationToken ct)
    {
        await _matterService.UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _matterService.DeleteAsync(id, ct);
        return NoContent();
    }
}
