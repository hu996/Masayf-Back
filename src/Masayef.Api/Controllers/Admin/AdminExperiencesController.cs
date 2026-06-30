using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Api.Authorization;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.experiences.view")]
[Route("api/Admin/Experiences")]
public class AdminExperiencesController : ControllerBase
{
    private readonly ITripExperienceService service;

    public AdminExperiencesController(ITripExperienceService service)
    {
        this.service = service;
    }

    [HttpGet("Pending")]
    public async Task<IActionResult> Pending()
    {
        return Ok(await service.GetPendingAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await service.GetForReviewAsync(id, cancellationToken));
    }

    [AdminPermissionAuthorize("admin.experiences.approve")]
    [HttpPost("Publish/{id:guid}")]
    public async Task<IActionResult> Publish(Guid id)
    {
        return Ok(await service.ApproveAsync(id));
    }

    [AdminPermissionAuthorize("admin.experiences.approve")]
    [HttpPost("Approve/{id:guid}")]
    public async Task<IActionResult> Approve(Guid id)
    {
        return Ok(await service.ApproveAsync(id));
    }

    [AdminPermissionAuthorize("admin.experiences.reject")]
    [HttpPost("Reject/{id:guid}")]
    public async Task<IActionResult> Reject(Guid id, RejectRequest request)
    {
        return Ok(await service.RejectAsync(id, request.Reason));
    }
}
