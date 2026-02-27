using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Communicator.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace Communicator.Api.Services;

/// <summary>
/// JWT token generation service.
/// 
/// SECURITY SIMPLIFICATIONS (DEMO ONLY):
/// - Simple secret key (production: use strong, rotated keys)
/// - Long expiration (production: shorter tokens + refresh tokens)
/// - Minimal claims (production: add roles, permissions, etc.)
/// 
/// Token contains:
/// - userId: For identifying user in requests
/// - username: For display purposes
/// </summary>
public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "YourSuperSecretKeyForDemoOnlyMinimum32Characters!")
        );
        
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim("userId", user.Id.ToString()),
            new Claim("username", user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "CommunicatorApi",
            audience: _configuration["Jwt:Audience"] ?? "CommunicatorClient",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24), // DEMO: 24 hours (production: much shorter)
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
