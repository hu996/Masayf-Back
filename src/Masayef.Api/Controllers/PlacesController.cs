using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Masayef.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    private readonly IPlaceService service;
    public PlacesController(IPlaceService service) { this.service = service; }
    [HttpGet("GetPlaces")]
    public async Task<IActionResult> GetPlaces([FromQuery] Guid? cityId, [FromQuery] PlaceType? type, [FromQuery] ModerationStatus? status) { return Ok(await service.GetPlacesAsync(cityId, type, status)); }
    [Authorize]
    [HttpPost("AddPlace")]
    public async Task<IActionResult> AddPlace(CreatePlaceRequest request) { return Ok(await service.CreatePlaceAsync(request)); }
    [HttpGet("{id:guid}/Reviews")]
    public async Task<IActionResult> Reviews(Guid id) => Ok(await service.GetReviewsAsync(id));
    [Authorize]
    [HttpPost("{id:guid}/Reviews")]
    public async Task<IActionResult> AddReview(Guid id, CreatePlaceReviewRequest request) => Ok(await service.AddOrUpdateReviewAsync(id, request));
    [Authorize(Roles="Admin,Moderator")]
    [HttpPost("ApprovePlace/{id:guid}")]
    public async Task<IActionResult> Approve(Guid id) { return Ok(await service.ApproveAsync(id)); }
    [Authorize(Roles="Admin,Moderator")]
    [HttpPost("RejectPlace/{id:guid}")]
    public async Task<IActionResult> Reject(Guid id, RejectRequest request) { return Ok(await service.RejectAsync(id, request.Reason)); }
    [Authorize(Roles="Admin,Moderator")]
    [HttpPost("Reviews/{reviewId:guid}/Approve")]
    public async Task<IActionResult> ApproveReview(Guid reviewId) => Ok(await service.ModerateReviewAsync(reviewId, true));
    [Authorize(Roles="Admin,Moderator")]
    [HttpPost("Reviews/{reviewId:guid}/Reject")]
    public async Task<IActionResult> RejectReview(Guid reviewId) => Ok(await service.ModerateReviewAsync(reviewId, false));
}
