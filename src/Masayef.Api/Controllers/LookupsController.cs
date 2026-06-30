using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    private readonly ILookupService service;

    public LookupsController(ILookupService service)
    {
        this.service = service;
    }

    [HttpGet("GetTypes")]
    public async Task<IActionResult> GetTypes()
    {
        return Ok(await service.GetTypesAsync());
    }

    [HttpGet("GetByType/{typeCode}")]
    public async Task<IActionResult> GetByType(string typeCode)
    {
        return Ok(await service.GetByTypeAsync(typeCode));
    }

    [HttpGet("GetMany")]
    public async Task<IActionResult> GetMany([FromQuery] string typeCodes)
    {
        return Ok(await service.GetManyAsync(typeCodes));
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }
}
