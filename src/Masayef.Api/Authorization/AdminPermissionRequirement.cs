using Microsoft.AspNetCore.Authorization;

namespace Masayef.Api.Authorization;

public sealed record AdminPermissionRequirement(string PermissionKey) : IAuthorizationRequirement;
