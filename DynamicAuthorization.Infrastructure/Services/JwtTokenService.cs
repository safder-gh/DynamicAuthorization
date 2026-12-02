using DynamicAuthorization.Application.Abstractions;
using DynamicAuthorization.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DynamicAuthorization.Infrastructure.Services
    {
    public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
        {
        public string GenerateToken(Guid userId, string email)
            {
            if (userId == Guid.Empty)
                {
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
                }
            if (string.IsNullOrEmpty(email))
                {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
                }
            var jwtIssuer = configuration["jwt:issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured");
            var jwtAudience = configuration["jwt:audience"] ?? throw new InvalidOperationException("JWT audience is not configured");
            var jwtKey = configuration["jwt:key"] ?? throw new InvalidOperationException("JWT key is not configured");
            var jwtExpiry = (int.TryParse(configuration["Jwt:ExpiryMinutes"] ?? "60", out var expiry) ? expiry : 60);
            if (jwtKey.Length < 32)
                {
                throw new InvalidOperationException("JWT key must be at least 32 characters long");
                }
            var keyBytes = Convert.FromBase64String(jwtKey);
            if (keyBytes.Length < 32)
                {
                throw new InvalidOperationException("JWT key must be at least 32 bytes long when decoded from Base64.");
                }
            var credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);
            var now = DateTime.UtcNow;
            var claims = new List<Claim>
                {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                notBefore: now,
                expires: now.AddMinutes(jwtExpiry),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
            }
        }
    }
