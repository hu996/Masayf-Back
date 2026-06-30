using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService service;

    public FavoritesController(IFavoriteService service)
    {
        this.service = service;
    }

    [HttpPost("{placeId:guid}")]
    public async Task<IActionResult> Add(Guid placeId)
    {
        return Ok(await service.AddAsync(placeId));
    }

    [HttpDelete("{placeId:guid}")]
    public async Task<IActionResult> Remove(Guid placeId)
    {
        return Ok(await service.RemoveAsync(placeId));
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await service.GetAsync());
    }
}
