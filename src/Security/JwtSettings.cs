namespace CleanArchitecture.Security.Identity;

public sealed class JwtSettings
{
    public string Secret { get; set; } = null!;        // Symmetric key
    public string Issuer { get; set; } = null!;        // Token issuer
    public string Audience { get; set; } = null!;      // Token audience
    public int ExpiryMinutes { get; set; }             // Token expiration
}
