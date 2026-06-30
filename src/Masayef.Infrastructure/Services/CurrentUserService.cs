using System.Security.Claims;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Http;
namespace Masayef.Infrastructure.Services;
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor accessor;
    public CurrentUserService(IHttpContextAccessor accessor) { this.accessor = accessor; }
    public Guid? UserId
    {
        get
        {
            var value = accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }
    public bool IsAuthenticated => accessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
}
