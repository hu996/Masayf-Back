using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SavedDestinationsController : ControllerBase
{
    private readonly ISavedDestinationService service;

    public SavedDestinationsController(ISavedDestinationService service)
    {
        this.service = service;
    }

    [HttpPost("{cityId:guid}")]
    public async Task<IActionResult> Save(Guid cityId, SaveDestinationRequest request)
    {
        return Ok(await service.SaveAsync(cityId, request));
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? clientId)
    {
        return Ok(await service.GetAsync(clientId));
    }

    [HttpDelete("{cityId:guid}")]
    public async Task<IActionResult> Delete(Guid cityId, [FromQuery] string? clientId)
    {
        return Ok(await service.DeleteAsync(cityId, clientId));
    }
}
