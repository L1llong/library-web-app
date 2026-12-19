using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<object> _hasher;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
        _hasher = new PasswordHasher<object>();
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Login and password are required" });
        }

        var user = _db.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Login == request.Login);

        if (user == null)
        {
            return Unauthorized(new { message = "Invalid login or password" });
        }

        var result = _hasher.VerifyHashedPassword(null!, user.PasswordHash, request.Password);

        if (result != PasswordVerificationResult.Success)
        {
            return Unauthorized(new { message = "Invalid login or password" });
        }

        var token = GenerateJwtToken(user);

        return Ok(new LoginResponse
        {
            Id = user.Id,
            Login = user.Login,
            Role = user.Role?.Code ?? string.Empty,
            Token = token
        });
    }

    private string GenerateJwtToken(User user)
    {
        var secret = _config["Jwt:Secret"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var roleCode = user.Role?.Code ?? string.Empty;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, roleCode)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
