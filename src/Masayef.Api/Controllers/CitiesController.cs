using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Masayef.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    private readonly ICityService service;
    public CitiesController(ICityService service) { this.service = service; }
    [HttpGet("GetGovernorates")]
    public async Task<IActionResult> GetGovernorates() { return Ok(await service.GetGovernoratesAsync()); }
    [Authorize(Roles="Admin")]
    [HttpPost("AddGovernorate")]
    public async Task<IActionResult> AddGovernorate(CreateGovernorateRequest request) { return Ok(await service.CreateGovernorateAsync(request)); }
    [HttpGet("GetCities")]
    public async Task<IActionResult> GetCities() { return Ok(await service.GetCitiesAsync()); }
    [HttpGet("GetAllCities")]
    public async Task<IActionResult> GetAllCities() { return Ok(await service.GetCitiesAsync()); }
    [HttpGet("GetCityById/{id:guid}")]
    public async Task<IActionResult> GetCityById(Guid id) { return Ok(await service.GetCityByIdAsync(id)); }
    [HttpGet("GetCityDetails/{id:guid}")]
    public async Task<IActionResult> GetCityDetails(Guid id) { return Ok(await service.GetCityDetailsAsync(id)); }
    [HttpGet("SearchCities")]
    public async Task<IActionResult> SearchCities([FromQuery] PaginationRequest request) { return Ok(await service.SearchCitiesAsync(request)); }
    [Authorize(Roles="Admin")]
    [HttpPost("AddCity")]
    public async Task<IActionResult> AddCity(CreateCityRequest request) { return Ok(await service.CreateCityAsync(request)); }
    [HttpGet("GetAreasByCity/{cityId:guid}")]
    public async Task<IActionResult> GetAreas(Guid cityId) { return Ok(await service.GetAreasByCityAsync(cityId)); }
    [Authorize(Roles="Admin,Moderator")]
    [HttpPost("AddArea")]
    public async Task<IActionResult> AddArea(CreateCityAreaRequest request) { return Ok(await service.CreateAreaAsync(request)); }
}
