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
    private readonly TimeProvider _time;

    public JwtTokenService(IOptions<JwtSettings> settings, TimeProvider time)
    {
        _settings = settings.Value;
        _time = time;
    }

    public AuthenticationResult CreateToken(string userId, string email, List<string> roleNames, IReadOnlyList<string> scopes)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())   // unique id, needed if you ever add revocation
        };

        claims.AddRange(roleNames.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(scopes.Select(s => new Claim("scope", s)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var now = _time.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(_settings.ExpiryMinutes);

        var token = new JwtSecurityToken(
                                issuer: _settings.Issuer,
                                audience: _settings.Audience,
                                claims: claims,
                                notBefore: now,
                                expires: expires,
                                signingCredentials: creds);

        return new AuthenticationResult(new JwtSecurityTokenHandler().WriteToken(token), expires, roleNames, scopes);
    }
}
