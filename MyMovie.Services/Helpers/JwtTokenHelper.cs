using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для работы с JWT токенами
    /// </summary>
    public static class JwtTokenHelper
    {
        private static string _secretKey = "your-secret-key-at-least-32-characters-long-for-security";
        private static string _issuer = "MyMovie";
        private static string _audience = "MyMovieUsers";
        private static int _expiryDays = 7;

        /// <summary>
        /// Инициализация настроек JWT (вызывать при старте приложения)
        /// </summary>
        public static void Initialize(string secretKey, string issuer, string audience, int expiryDays = 7)
        {
            _secretKey = secretKey;
            _issuer = issuer;
            _audience = audience;
            _expiryDays = expiryDays;
        }

        /// <summary>
        /// Генерация JWT токена для пользователя
        /// </summary>
        public static string GenerateToken(int userId, string username, string email, string subscriptionType)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Email, email),
                new Claim("SubscriptionType", subscriptionType),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(_expiryDays),
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Валидация токена и получение ClaimsPrincipal
        /// </summary>
        public static ClaimsPrincipal? ValidateToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out _);

                return principal;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Получение UserId из токена
        /// </summary>
        public static int? GetUserIdFromToken(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null) return null;

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                return userId;

            return null;
        }

        /// <summary>
        /// Получение email из токена
        /// </summary>
        public static string? GetEmailFromToken(string token)
        {
            var principal = ValidateToken(token);
            return principal?.FindFirst(ClaimTypes.Email)?.Value;
        }
    }
}