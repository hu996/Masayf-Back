using Microsoft.AspNetCore.Authorization;

namespace Masayef.Api.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class AdminPermissionAuthorizeAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "AdminPermission:";

    public AdminPermissionAuthorizeAttribute(string permissionKey)
    {
        Policy = $"{PolicyPrefix}{permissionKey}";
    }
}
