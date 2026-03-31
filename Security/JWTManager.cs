using Microsoft.IdentityModel.Tokens;
using ISeaAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ISeaAPI.Security
{
    public class JWTManager
    {
        public static string secretKey = SysConfig.JWTSecretKey;
        public static int lifetimeMobile = Int32.Parse(SysConfig.JWTLifetimeMobile);

        public static string GenerateToken(AuthenticationModel userData)
        {
            try
            {
                var secretKey = SysConfig.JWTSecretKey;
                var keyId = SysConfig.JWTKeyId;
                var lifetime = int.Parse(SysConfig.TokenLifetimeHours);

                var keyBytes = Encoding.UTF8.GetBytes(secretKey);
                var securityKey = new SymmetricSecurityKey(keyBytes)
                {
                    KeyId = keyId
                };

                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var now = DateTime.Now;
                var claims = new List<Claim>
                {
                   new Claim(ClaimTypes.Email, userData.email),
                    new Claim(ClaimTypes.Sid, userData.deviceId),
                    new Claim(ClaimTypes.PrimaryGroupSid, userData.CompanyCode),
                    new Claim(ClaimTypes.SerialNumber, userData.userID),
                    new Claim(ClaimTypes.MobilePhone, userData.phoneNo),
                    new Claim(ClaimTypes.Hash, userData.status),
                    new Claim(ClaimTypes.Name, userData.Name),
                    new Claim(ClaimTypes.Role, userData.RoleID),
                    new Claim(ClaimTypes.DateOfBirth, now.ToString("yyyyMMddHHmmss")) // ISO8601 format
                };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = now.AddHours(lifetime),
                    SigningCredentials = credentials
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch
            {
                throw;
            }
        }
        public static ClaimsPrincipal GetPrincipal(ref string error, string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token) || token.Split('.').Length != 3)
                {
                    error = "Token format tidak valid.";
                    return null;
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                if (jwtToken == null) return null;

                //var symmetricKey = Convert.FromBase64String(secretKey); // pastikan ini Base64
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                {
                    KeyId = SysConfig.JWTKeyId // Cocokkan dengan token yang di-generate
                };

                var validationParameters = new TokenValidationParameters()
                {
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true,
                    ValidateLifetime = false,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = securityKey
                };

                SecurityToken securityToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out securityToken);
                return principal;
            }
            catch (Exception ex)
            {
                error = $"Token validation failed: {ex.Message}";
                return null;
            }
        }
    }
}
