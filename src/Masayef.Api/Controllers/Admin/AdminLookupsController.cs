using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Api.Authorization;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.lookups.view")]
[Route("api/Admin/Lookups")]
public class AdminLookupsController : ControllerBase
{
    private readonly ILookupService service;

    public AdminLookupsController(ILookupService service)
    {
        this.service = service;
    }

    [HttpGet("Types")]
    public async Task<IActionResult> SearchTypes([FromQuery] LookupTypeSearchRequest request)
    {
        return Ok(await service.SearchTypesAsync(request));
    }

    [HttpGet("Types/{id:guid}")]
    public async Task<IActionResult> GetType(Guid id)
    {
        return Ok(await service.GetTypeAsync(id));
    }

    [AdminPermissionAuthorize("admin.lookups.create")]
    [HttpPost("Types")]
    public async Task<IActionResult> CreateType(CreateLookupTypeRequest request)
    {
        return Ok(await service.CreateTypeAsync(request));
    }

    [AdminPermissionAuthorize("admin.lookups.edit")]
    [HttpPut("Types/{id:guid}")]
    public async Task<IActionResult> UpdateType(Guid id, UpdateLookupTypeRequest request)
    {
        return Ok(await service.UpdateTypeAsync(id, request));
    }

    [AdminPermissionAuthorize("admin.lookups.delete")]
    [HttpDelete("Types/{id:guid}")]
    public async Task<IActionResult> DeleteType(Guid id)
    {
        return Ok(await service.DeleteTypeAsync(id));
    }

    [HttpGet("Items")]
    public async Task<IActionResult> SearchItems([FromQuery] LookupItemSearchRequest request)
    {
        return Ok(await service.SearchItemsAsync(request));
    }

    [HttpGet("Items/{id:guid}")]
    public async Task<IActionResult> GetItem(Guid id)
    {
        return Ok(await service.GetItemAsync(id));
    }

    [AdminPermissionAuthorize("admin.lookups.create")]
    [HttpPost("Items")]
    public async Task<IActionResult> CreateItem(CreateLookupItemRequest request)
    {
        return Ok(await service.CreateItemAsync(request));
    }

    [AdminPermissionAuthorize("admin.lookups.edit")]
    [HttpPut("Items/{id:guid}")]
    public async Task<IActionResult> UpdateItem(Guid id, UpdateLookupItemRequest request)
    {
        return Ok(await service.UpdateItemAsync(id, request));
    }

    [AdminPermissionAuthorize("admin.lookups.delete")]
    [HttpDelete("Items/{id:guid}")]
    public async Task<IActionResult> DeleteItem(Guid id)
    {
        return Ok(await service.DeleteItemAsync(id));
    }
}
