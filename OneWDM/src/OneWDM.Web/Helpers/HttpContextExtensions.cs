using Microsoft.AspNetCore.Http;

namespace OneWDM.Web.Helpers;

public static class HttpContextExtensions
{
    public static bool HasPermissionCode(this HttpContext context, string permissionCode)
    {
        return context.User?.Claims
            .Any(c => c.Type == "permission" && c.Value == permissionCode) == true;
    }
}
