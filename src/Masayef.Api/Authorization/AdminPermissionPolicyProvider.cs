using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Masayef.Api.Authorization;

public sealed class AdminPermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public AdminPermissionPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(AdminPermissionAuthorizeAttribute.PolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var permissionKey = policyName[AdminPermissionAuthorizeAttribute.PolicyPrefix.Length..];
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new AdminPermissionRequirement(permissionKey))
                .Build();
            return policy;
        }

        return await base.GetPolicyAsync(policyName);
    }
}
