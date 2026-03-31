using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ISeaAPI;


public class ApiKeyAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private const string APIKEY_HEADER_NAME = "Authorization";

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var header = context.HttpContext.Request.Headers[APIKEY_HEADER_NAME]
            .FirstOrDefault();

        if (header == null || !header.StartsWith("Bearer "))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var token = header.Substring("Bearer ".Length).Trim();

        if (token != SysConfig.KeyAuthorize)
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
