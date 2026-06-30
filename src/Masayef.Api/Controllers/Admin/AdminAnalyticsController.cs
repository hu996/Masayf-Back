using Masayef.Api.Authorization;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.analytics.view")]
[Route("api/Admin/Analytics")]
public class AdminAnalyticsController : ControllerBase
{
    private readonly IAnalyticsService service;

    public AdminAnalyticsController(IAnalyticsService service)
    {
        this.service = service;
    }

    [HttpGet("Overview")]
    public async Task<IActionResult> Overview([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken cancellationToken)
    {
        var result = await service.GetOverviewAsync(fromDate, toDate, cancellationToken);
        return Ok(result);
    }

    [HttpGet("PageViews")]
    public async Task<IActionResult> PageViews([FromQuery] PageViewSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await service.GetPageViewsAsync(request, cancellationToken);
        return Ok(result);
    }
}
