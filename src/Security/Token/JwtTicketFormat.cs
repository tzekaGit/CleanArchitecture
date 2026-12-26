using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace CleanArchitecture.Security.Token;

/// <summary>Writes and validates the access token of Identity's bearer scheme as a JWT.</summary>
internal sealed class JwtTicketFormat(JwtSettings settings, string secret, TimeProvider time)
    : ISecureDataFormat<AuthenticationTicket>
{
    private const string SecurityStampClaim = "AspNet.Identity.SecurityStamp";

    private readonly SymmetricSecurityKey _key = new(Encoding.UTF8.GetBytes(secret));

    public string Protect(AuthenticationTicket data) => Protect(data, null);

    public string Protect(AuthenticationTicket data, string? purpose)
    {
        // A JWT is readable by its holder, so the security stamp stays out.
        var claims = data.Principal.Claims
            .Where(c => c.Type != SecurityStampClaim)
            .ToList();

        var userId = data.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is not null)
            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, userId));

        var now = time.GetUtcNow().UtcDateTime;
        var expires = data.Properties.ExpiresUtc?.UtcDateTime ?? now.AddMinutes(settings.ExpiryMinutes);

        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            claims,
            now,
            expires,
            new SigningCredentials(_key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public AuthenticationTicket? Unprotect(string? protectedText) => Unprotect(protectedText, null);

    public AuthenticationTicket? Unprotect(string? protectedText, string? purpose)
    {
        if (string.IsNullOrEmpty(protectedText))
            return null;

        var parameters = new TokenValidationParameters
        {
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = _key,
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromMinutes(1),
            AuthenticationType = IdentityConstants.BearerScheme,
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };

        try
        {
            var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
            var principal = handler.ValidateToken(protectedText, parameters, out var token);

            // The bearer handler rejects a ticket without an expiry.
            var properties = new AuthenticationProperties { ExpiresUtc = token.ValidTo };

            return new AuthenticationTicket(principal, properties, IdentityConstants.BearerScheme);
        }
        catch (Exception ex) when (ex is SecurityTokenException or ArgumentException)
        {
            return null;
        }
    }
}
