using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Enums;
using Masayef.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripExperiencesController : ControllerBase
{
    private readonly ITripExperienceService service;

    public TripExperiencesController(ITripExperienceService service)
    {
        this.service = service;
    }

    [Authorize]
    [HttpPost("Drafts")]
    [HttpPost("CreateExperienceDraft")]
    public async Task<IActionResult> CreateDraft(SaveExperienceDraftRequest request, CancellationToken cancellationToken)
    {
        var result = await service.CreateDraftAsync(request, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPut("Drafts/{id:guid}")]
    [HttpPut("UpdateExperienceDraft/{id:guid}")]
    public async Task<IActionResult> UpdateDraft(Guid id, SaveExperienceDraftRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateDraftAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("{id:guid}/Submit")]
    [HttpPost("SubmitExperienceForReview/{id:guid}")]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.SubmitForReviewAsync(id, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("My")]
    [HttpGet("GetMyExperiences")]
    public async Task<IActionResult> My(CancellationToken cancellationToken)
    {
        var result = await service.GetMyExperiencesAsync(cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("My/{id:guid}")]
    public async Task<IActionResult> MyDetails(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.GetMyExperienceAsync(id, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("Drafts/{id:guid}")]
    [HttpDelete("DeleteDraft/{id:guid}")]
    public async Task<IActionResult> DeleteDraft(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteDraftAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpGet("Published/{id:guid}")]
    [HttpGet("GetExperienceById/{id:guid}")]
    public async Task<IActionResult> Published(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.GetPublishedExperienceAsync(id, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("AddTripExperience")]
    public async Task<IActionResult> Add(CreateTripExperienceRequest request)
    {
        var result = await service.CreateAsync(request);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("{id:guid}/Photos")]
    [HttpPost("UploadExperiencePhoto/{id:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(52_428_800)]
    public async Task<IActionResult> AddPhotos(
        Guid id,
        [FromForm] List<IFormFile> files,
        [FromForm] int? coverImageIndex,
        CancellationToken cancellationToken)
    {
        var streams = files.Select(x => x.OpenReadStream()).ToList();

        try
        {
            var uploads = files
                .Select((file, index) => new ImageUploadFile(
                    streams[index],
                    file.FileName,
                    file.ContentType,
                    file.Length))
                .ToList();

            var result = await service.AddPhotosAsync(id, uploads, coverImageIndex, cancellationToken);
            return Ok(result);
        }
        finally
        {
            foreach (var stream in streams)
            {
                await stream.DisposeAsync();
            }
        }
    }

    [Authorize]
    [HttpDelete("{experienceId:guid}/Photos/{photoId:guid}")]
    [HttpDelete("DeleteExperiencePhoto/{experienceId:guid}/{photoId:guid}")]
    public async Task<IActionResult> DeletePhoto(Guid experienceId, Guid photoId, CancellationToken cancellationToken)
    {
        var result = await service.DeletePhotoAsync(experienceId, photoId, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("{id:guid}/Photos")]
    public async Task<IActionResult> GetPhotos(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.GetPhotosAsync(id, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPut("{experienceId:guid}/Photos/{photoId:guid}")]
    public async Task<IActionResult> UpdatePhoto(Guid experienceId, Guid photoId, UpdateTripExperiencePhotoRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdatePhotoAsync(experienceId, photoId, request, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPut("{experienceId:guid}/Photos/Reorder")]
    public async Task<IActionResult> ReorderPhotos(Guid experienceId, ImageOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await service.ReorderPhotosAsync(experienceId, request.ImageIds, cancellationToken);
        return Ok(result);
    }

    [HttpGet("GetTripExperiences")]
    public async Task<IActionResult> Get([FromQuery] Guid? cityId, [FromQuery] ModerationStatus? status)
    {
        var result = await service.GetAsync(cityId, status);
        return Ok(result);
    }

    [HttpGet("Search")]
    public async Task<IActionResult> Search([FromQuery] TripExperienceSearchRequest request)
    {
        var result = await service.SearchAsync(request);
        return Ok(result);
    }

    [HttpGet("Details/{id:guid}")]
    public async Task<IActionResult> Details(Guid id)
    {
        var result = await service.GetDetailsAsync(id);
        return Ok(result);
    }

    [HttpGet("GetTripExperienceById/{id:guid}")]
    public async Task<IActionResult> GetTripExperienceById(Guid id)
    {
        var result = await service.GetDetailsAsync(id);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.experiences.view")]
    [HttpGet("GetPending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await service.GetPendingAsync();
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.experiences.approve")]
    [HttpPost("ApproveTripExperience/{id:guid}")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var result = await service.ApproveAsync(id);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.experiences.approve")]
    [HttpPost("Approve/{id:guid}")]
    public async Task<IActionResult> ApproveAlias(Guid id)
    {
        var result = await service.ApproveAsync(id);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.experiences.approve")]
    [HttpPost("Publish/{id:guid}")]
    public async Task<IActionResult> Publish(Guid id)
    {
        var result = await service.ApproveAsync(id);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.experiences.reject")]
    [HttpPost("RejectTripExperience/{id:guid}")]
    public async Task<IActionResult> Reject(Guid id, RejectRequest request)
    {
        var result = await service.RejectAsync(id, request.Reason);
        return Ok(result);
    }

    [AdminPermissionAuthorize("admin.experiences.reject")]
    [HttpPost("Reject/{id:guid}")]
    public async Task<IActionResult> RejectAlias(Guid id, RejectRequest request)
    {
        var result = await service.RejectAsync(id, request.Reason);
        return Ok(result);
    }
}
