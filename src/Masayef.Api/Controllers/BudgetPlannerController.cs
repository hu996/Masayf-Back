using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
namespace Masayef.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class BudgetPlannerController : ControllerBase
{
    private readonly IBudgetPlannerService service;
    public BudgetPlannerController(IBudgetPlannerService service) { this.service = service; }
    [EnableRateLimiting("budget-planner")]
    [HttpPost("FindBestCities")]
    public async Task<IActionResult> FindBestCities(BudgetPlannerRequest request) 
    { 
        return Ok(await service.FindBestCitiesAsync(request)); 
    }

    [EnableRateLimiting("budget-planner")]
    [HttpPost("Compare")]
    public async Task<IActionResult> Compare(BudgetDestinationCompareRequest request)
    {
        return Ok(await service.CompareDestinationsAsync(request));
    }
}
