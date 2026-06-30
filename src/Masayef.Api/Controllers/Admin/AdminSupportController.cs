using Masayef.Api.Authorization;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.support.view")]
[Route("api/Admin/SupportTickets")]
public class AdminSupportController : ControllerBase
{
    private readonly ISupportTicketService service;

    public AdminSupportController(ISupportTicketService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] SupportTicketSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("Stats")]
    public async Task<IActionResult> Stats(CancellationToken cancellationToken)
    {
        var result = await service.GetStatsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.support.reply")]
    [HttpPost("{id:guid}/Replies")]
    public async Task<IActionResult> Reply(Guid id, ReplyToSupportTicketRequest request, CancellationToken cancellationToken)
    {
        var result = await service.ReplyAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.support.close")]
    [HttpPut("{id:guid}/Status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateSupportTicketStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateStatusAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.support.assign")]
    [HttpPut("{id:guid}/Assign")]
    public async Task<IActionResult> Assign(Guid id, UpdateSupportTicketAssignmentRequest request, CancellationToken cancellationToken)
    {
        var result = await service.AssignAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.support.delete")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(id, cancellationToken);
        return Ok(result);
    }
}
