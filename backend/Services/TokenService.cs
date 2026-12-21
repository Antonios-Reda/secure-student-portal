using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SecureStudentPortal.Api.Models;

namespace SecureStudentPortal.Api.Services;

/// <summary>
/// Creates the JWT that the React app sends back in the "Authorization: Bearer ..." header.
/// The role inside the token is what [Authorize(Roles = "Admin")] checks.
/// </summary>
public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAtUtc) CreateToken(User user, Student? student)
    {
        var section = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(section["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(int.TryParse(section["ExpiryMinutes"], out var minutes) ? minutes : 60);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        if (student is not null)
        {
            claims.Add(new Claim("studentId", student.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, student.FullName));
        }
        else
        {
            claims.Add(new Claim(ClaimTypes.Name, user.Role));
        }

        var token = new JwtSecurityToken(
            issuer: section["Issuer"],
            audience: section["Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
