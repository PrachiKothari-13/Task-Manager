using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskManager.API.DTOs;

namespace TaskManager.API.Services;

public interface IAuthService
{
    LoginResponseDto? Login(LoginRequestDto dto);
}

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    // Hardcoded demo users — in production replace with a proper user store / Identity
    private static readonly Dictionary<string, string> Users = new()
    {
        ["admin"] = "Admin@123",
        ["user"]  = "User@123"
    };

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public LoginResponseDto? Login(LoginRequestDto dto)
    {
        if (!Users.TryGetValue(dto.Username, out var password) || password != dto.Password)
            return null;

        var jwtSettings = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.UtcNow.AddHours(8);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, dto.Username),
            new Claim(ClaimTypes.Role, dto.Username == "admin" ? "Admin" : "User"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer:   jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims:   claims,
            expires:  expiry,
            signingCredentials: creds
        );

        return new LoginResponseDto
        {
            Token     = new JwtSecurityTokenHandler().WriteToken(token),
            Username  = dto.Username,
            ExpiresAt = expiry
        };
    }
}
