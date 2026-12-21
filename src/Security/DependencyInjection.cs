using System.Text;
using System.Threading.RateLimiting;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Constants;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Security;
using CleanArchitecture.Security.Identity;
using CleanArchitecture.Security.Token;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Extensions.DependencyInjection;

public class AuthenticationSettings
{
    public TokenFormat AuthValue { get; set; } = TokenFormat.Bearer;   // upstream behavior if the key is missing
}

public static class DependencyInjection
{
    public static void AddSecurityServices(this IHostApplicationBuilder builder)
    {
        var authOption = builder.Configuration.GetValue<TokenFormat>("Authentication:AuthOption");
        builder.Services.AddTransient<ISecurityService, SecurityService>();
        builder.Services.AddScoped<IValidateUserCredentials, ValidateUserCredentials>();
        builder.Services.AddScoped<IUserPrincipalProvider, UserPrincipalProvider>();
        builder.Services.AddTransient<IIdentityService, IdentityService>();

        builder.Services.Configure<AuthenticationSettings>(options =>
        {
            options.AuthValue = authOption;
        });

        // policies, TokenFormat binding
        switch (authOption)
        {
            case TokenFormat.Bearer:
                builder.Services.AddAuthentication().AddBearerToken(IdentityConstants.BearerScheme);
                // LoginUserCommandHandler is registered by MediatR in every mode and needs an ITokenService.
                builder.Services.AddSingleton<ITokenService, DisabledTokenService>();
                break;
            case TokenFormat.Jwt: builder.AddJwtSecurityServices(authOption); break;
            default: throw new InvalidOperationException($"Unknown token format '{authOption}'.");
        }


        builder.Services.TryAddSingleton(TimeProvider.System);

        // Policies only read claims, so they are the same for every token format.
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.CanPurge, policy => policy.RequireRole(Roles.Administrator)); // deliberately role-only, no scope exists for this yet
            options.AddPolicy(Policies.ViewUsers, p => p.RequireClaim("scope", "read"));
            options.AddPolicy(Policies.ManageUsers, p => p.RequireClaim("scope", "write"));
            options.AddPolicy(Policies.DeleteUsers, p => p.RequireClaim("scope", "delete"));
        });

        builder.AddLoginRateLimiting();
    }

    /// <summary>
    /// Adds the middleware the security services rely on. Call it once in Program.cs, after UseExceptionHandler
    /// and before MapEndpoints. Without it, [EnableRateLimiting] is silently ignored.
    /// </summary>
    public static IApplicationBuilder UseSecurityServices(this IApplicationBuilder app)
    {
        app.UseRateLimiter();
        return app;
    }

    // Per client address. Behind a reverse proxy, enable forwarded headers first,
    // or every client shares one address (and one limit).
    private static void AddLoginRateLimiting(this IHostApplicationBuilder builder)
    {
        var permitLimit = builder.Configuration.GetValue("Authentication:RateLimit:PermitLimit", 10);
        var windowSeconds = builder.Configuration.GetValue("Authentication:RateLimit:WindowSeconds", 60);

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicies.Login, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(windowSeconds),
                        QueueLimit = 0
                    }));
        });
    }

    public static void AddJwtSecurityServices(this IHostApplicationBuilder builder, TokenFormat authOption)
    {

        builder.Services.AddSingleton<ITokenService, JwtTokenService>();

        // Validate eagerly so a missing issuer/audience/lifetime stops the app at startup, not as a silent 401 later.
        // (The secret itself is checked by GetJwtSecret below.)
        builder.Services.AddOptions<JwtSettings>()
            .Bind(builder.Configuration.GetSection("Authentication:JwtSettings"))
            .Validate(s => !string.IsNullOrWhiteSpace(s.Issuer), "Authentication:JwtSettings:Issuer is required.")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Audience), "Authentication:JwtSettings:Audience is required.")
            .Validate(s => s.ExpiryMinutes is > 0 and <= 1440, "Authentication:JwtSettings:ExpiryMinutes must be between 1 and 1440.")
            .ValidateOnStart();

        var jwtSecret = authOption == TokenFormat.Jwt ? GetJwtSecret(builder) : string.Empty;

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                // Accept only the algorithm the token service signs with.
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                // Default skew is 5 minutes, which silently lengthens every token's lifetime.
                ClockSkew = TimeSpan.FromMinutes(1),
                //coming from appsettings.json
                ValidIssuer = builder.Configuration["Authentication:JwtSettings:Issuer"],
                ValidAudience = builder.Configuration["Authentication:JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
            };

            options.IncludeErrorDetails = true;
        });

    }

    private static string GetJwtSecret(IHostApplicationBuilder builder)
    {
        var secret = builder.Configuration["Authentication:JwtSettings:Secret"];

        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException(
                "Authentication:JwtSettings:Secret must be a random value of at least 32 bytes. " +
                "Set it with 'dotnet user-secrets' or the Authentication__JwtSettings__Secret environment variable.");

        if (!builder.Environment.IsDevelopment() && secret.StartsWith("DEV-ONLY", StringComparison.Ordinal))
            throw new InvalidOperationException("The development JWT secret must not be used outside the Development environment.");

        return secret;
    }
}
