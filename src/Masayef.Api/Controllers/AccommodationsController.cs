using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccommodationsController : ControllerBase
{
    private readonly IPlaceService service;

    public AccommodationsController(IPlaceService service)
    {
        this.service = service;
    }

    [HttpGet("Search")]
    public async Task<IActionResult> Search([FromQuery] PlaceSearchRequest request)
    {
        return Ok(await service.SearchAsync(request, accommodationTypesOnly: true));
    }

    [HttpGet("Details/{id:guid}")]
    public async Task<IActionResult> Details(Guid id)
    {
        return Ok(await service.GetDetailsAsync(id, accommodationTypesOnly: true));
    }
}
