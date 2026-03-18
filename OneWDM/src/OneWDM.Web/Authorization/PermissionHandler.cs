using Microsoft.AspNetCore.Authorization;
using OneWDM.Web.Authorization;

namespace OneWDM.Web.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string[] PermissionCodes { get; }
    public PermissionRequirement(params string[] codes) => PermissionCodes = codes;
}

public class PermissionRequirementHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var userPermissions = context.User.Claims
            .Where(c => c.Type == "permission")
            .Select(c => c.Value)
            .ToHashSet();

        if (requirement.PermissionCodes.Any(code => userPermissions.Contains(code)))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
