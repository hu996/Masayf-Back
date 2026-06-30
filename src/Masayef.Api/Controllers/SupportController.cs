using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupportController : ControllerBase
{
    private readonly ISupportTicketService service;

    public SupportController(ISupportTicketService service)
    {
        this.service = service;
    }

    [HttpGet("Metadata")]
    public IActionResult Metadata()
        => Ok(ApiResponse<object>.Ok(new
        {
            Types = Enum.GetValues<SupportTicketType>().Select(x => new { Key = x.ToString(), Name = x.ToString() }).ToList(),
            Priorities = Enum.GetValues<SupportTicketPriority>().Select(x => new { Key = x.ToString(), Name = x.ToString() }).ToList()
        }));

    [HttpPost("Tickets")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(52_428_800)]
    public async Task<IActionResult> Create([FromForm] CreateSupportTicketFormRequest request, CancellationToken cancellationToken)
    {
        var attachments = (request.Attachments ?? new List<IFormFile>())
            .Select(file => new UploadedFileInput(file.OpenReadStream(), file.FileName, file.ContentType ?? "application/octet-stream", file.Length))
            .ToList();

        return Ok(await service.CreateAsync(
            new CreateSupportTicketRequest(
                request.Type,
                request.Subject,
                request.Message,
                request.Category,
                request.FullName,
                request.Email,
                request.Phone,
                request.Priority,
                request.AllowContactBack,
                request.IsAnonymous),
            attachments,
            cancellationToken));
    }
}

public sealed record CreateSupportTicketFormRequest(
    SupportTicketType Type,
    string Subject,
    string Message,
    string? Category,
    string? FullName,
    string? Email,
    string? Phone,
    SupportTicketPriority Priority,
    bool AllowContactBack,
    bool IsAnonymous,
    List<IFormFile>? Attachments);
