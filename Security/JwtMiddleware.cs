using ISeaAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ISeaAPI.Security
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public JwtMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Method == "OPTIONS")
            {
                context.Response.StatusCode = 200;
                await context.Response.CompleteAsync();
                return;
            }

            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (!string.IsNullOrEmpty(token))
            {
                var user = ValidateToken(token, out var principal);

                if (user != null && principal != null)
                {
                    context.User = principal;
                    context.Items["JWTData"] = user;
                }
            }

            await _next(context);
        }

        private AuthenticationModel? ValidateToken(string token, out ClaimsPrincipal? principal)
        {
            principal = null;

            var secretKey = SysConfig.JWTSecretKey;
            var keyId = SysConfig.JWTKeyId;
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var securityKey = new SymmetricSecurityKey(keyBytes)
            {
                KeyId = keyId
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero,

                // Custom key resolver
                IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                {
                    // Optional: match by KeyId if provided
                    if (kid == keyId || string.IsNullOrEmpty(kid))
                    {
                        return new List<SecurityKey> { securityKey };
                    }
                    return Enumerable.Empty<SecurityKey>();
                }
            };

            try
            {
                principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                var identity = principal.Identity as ClaimsIdentity;

                return new AuthenticationModel
                {
                    email = identity?.FindFirst(ClaimTypes.Email)?.Value ?? "",
                    deviceId = identity?.FindFirst(ClaimTypes.Sid)?.Value ?? "",
                    CompanyCode = identity?.FindFirst(ClaimTypes.PrimaryGroupSid)?.Value ?? "",
                    KTP = identity?.FindFirst(ClaimTypes.SerialNumber)?.Value ?? "",
                    phoneNo = identity?.FindFirst(ClaimTypes.MobilePhone)?.Value ?? "",
                    status = identity?.FindFirst(ClaimTypes.Hash)?.Value ?? "",
                    LastLoginTimestamp = identity?.FindFirst(ClaimTypes.DateOfBirth)?.Value ?? "",
                    Name = identity?.FindFirst(ClaimTypes.Name)?.Value ?? "",
                    RoleID = identity?.FindFirst(ClaimTypes.Role)?.Value ?? ""
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
