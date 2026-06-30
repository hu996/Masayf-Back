using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SavedTripPlansController : ControllerBase
{
    private readonly ISavedTripPlanService service;

    public SavedTripPlansController(ISavedTripPlanService service)
    {
        this.service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Save(SaveTripPlanRequest request)
    {
        return Ok(await service.SaveAsync(request));
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? clientId)
    {
        return Ok(await service.GetAsync(clientId));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] string? clientId)
    {
        return Ok(await service.GetByIdAsync(id, clientId));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, [FromQuery] string? clientId)
    {
        return Ok(await service.DeleteAsync(id, clientId));
    }
}
