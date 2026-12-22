using System.Security.Claims;
using System.Text;
using CleanArchitecture.Application.Common.Interfaces;

namespace CleanArchitecture.Application.Users.Commands;

public sealed record AuthenticationResult(string AccessToken, DateTime ExpiresAt, IReadOnlyList<string> Roles, IReadOnlyList<string> Scopes);
public sealed record LoginUserCommand(string Email, string Password) : IRequest<AuthenticationResult>
{
    // Records print every property in ToString(), and the behaviours log the request.
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Email = ").Append(Email);
        return true;
    }
}

/// <summary>
/// Handles the login process for a user, validating their credentials and generating an authentication token upon successful validation.
/// </summary>
/// <param name="validateUserCredentials"></param>
/// <param name="tokenService"></param>
public sealed class LoginUserCommandHandler(IValidateUserCredentials validateUserCredentials, ITokenService tokenService) : IRequestHandler<LoginUserCommand, AuthenticationResult>
{
    // Lockout thresholds live in IdentityOptions.Lockout (Infrastructure registration).

    /// <summary>
    /// Handles the login request by validating user credentials and generating an authentication token if the credentials are valid.   
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<AuthenticationResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var principal = await validateUserCredentials.ValidateCredentialsAsync(request.Email, request.Password);
        var scopes = principal.FindAll("scope").Select(c => c.Value).Distinct().ToList();
        var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
        // Use the stored address, not what was typed (casing may differ).
        var email = principal.FindFirstValue(ClaimTypes.Email) ?? request.Email;
        return tokenService.CreateToken(userId, email, roles, scopes);
    }
}
