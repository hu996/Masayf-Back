using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripPlannerController : ControllerBase
{
    private readonly ITripPlannerService service;

    public TripPlannerController(ITripPlannerService service)
    {
        this.service = service;
    }

    [HttpPost("Generate")]
    public async Task<IActionResult> Generate(TripPlannerGenerateRequest request)
    {
        return Ok(await service.GenerateAsync(request));
    }

    [HttpGet("GetActivityAlternatives")]
    public async Task<IActionResult> GetActivityAlternatives([FromQuery] ActivityAlternativeRequest request)
    {
        return Ok(await service.GetActivityAlternativesAsync(request));
    }
}
