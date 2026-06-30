using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Masayef.Api.Controllers;

[ApiController]
[AllowAnonymous]
[EnableRateLimiting("analytics")]
[Route("api/Analytics")]
public class AnalyticsController : ControllerBase
{
    private const string VisitorCookieName = "masayef_visitor_id";
    private readonly IAnalyticsService service;

    public AnalyticsController(IAnalyticsService service)
    {
        this.service = service;
    }

    [HttpPost("PageViews")]
    public async Task<IActionResult> Track([FromBody] TrackPageViewRequest request, CancellationToken cancellationToken)
    {
        var visitorKey = request.VisitorKey;
        if (string.IsNullOrWhiteSpace(visitorKey))
        {
            visitorKey = Request.Cookies.TryGetValue(VisitorCookieName, out var existing) && !string.IsNullOrWhiteSpace(existing)
                ? existing
                : Guid.NewGuid().ToString("N");

            Response.Cookies.Append(VisitorCookieName, visitorKey, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = Request.IsHttps,
                HttpOnly = false
            });
        }

        var result = await service.TrackPageViewAsync(
            visitorKey,
            request.PageKey,
            request.PageTitle,
            request.Path,
            request.Referrer,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString(),
            cancellationToken);

        if (result.Success)
        {
            result.Data = new TrackPageViewResponse(result.Data?.Id ?? Guid.Empty, visitorKey);
        }

        return Ok(result);
    }
}
