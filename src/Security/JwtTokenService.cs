using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Users.Commands.Login;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace CleanArchitecture.Security.Identity;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;
    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public AuthenticationResult CreateToken(string userId, string email, List<string> roleNames, IReadOnlyList<string> scopes)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim("auth_scheme", "Bearer")
        };

        claims.AddRange(roleNames.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(scopes.Select(s => new Claim("scope", s)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);

        var token = new JwtSecurityToken(
                                issuer: _settings.Issuer,
                                audience: _settings.Audience,
                                claims: claims,
                                expires: expires,
                                signingCredentials: creds);

        return new AuthenticationResult(new JwtSecurityTokenHandler().WriteToken(token), expires, roleNames, scopes);
    }
}
