
using EduPlatform.Application.DTOs.Auth;
using EduPlatform.Application.Interfaces.Services;
using EduPlatform.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduPlatform.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly TokenSettings _tokenSettings;

        public TokenService(IOptions<TokenSettings> tokenSettings)
        {
            _tokenSettings = tokenSettings.Value;
        }

        public TokenResult GenerateAccessToken(TokenUserData data)
        {
            // 1. تحديد وقت انتهاء صلاحية التوكن
            var expiresAt = DateTimeOffset.UtcNow.AddMinutes(
                _tokenSettings.ExpirationMinutes
            );

            // 2. تجهيز بيانات المستخدم (Claims)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, data.UserId.ToString()),
                new Claim(ClaimTypes.Name, data.FullName),
                new Claim(ClaimTypes.Email, data.Email)
            };

            // 3. إضافة أدوار المستخدم
            foreach (var role in data.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // 4. تحويل المفتاح السري إلى bytes
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_tokenSettings.SecretKey)
            );

            // 5. تحديد خوارزمية التوقيع والمفتاح
            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            // 6. إنشاء JWT
            var token = new JwtSecurityToken(
                issuer: _tokenSettings.Issuer,
                audience: _tokenSettings.Audience,
                claims: claims,
                expires: expiresAt.UtcDateTime,
                signingCredentials: credentials
            );

            // 7. تحويل JWT إلى نص
            var accessToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            // 8. إرجاع النتيجة
            return new TokenResult
            {
                AccessToken = accessToken,
                ExpiresAt = expiresAt
            };
        }
    }
}
