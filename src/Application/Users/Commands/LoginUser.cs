using System.Security.Claims;
using CleanArchitecture.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity.Data;

namespace CleanArchitecture.Application.Users.Commands.Login;

public sealed record AuthenticationResult(string AccessToken, DateTime ExpiresAt, IReadOnlyList<string> Roles, IReadOnlyList<string> Scopes);
public sealed record LoginUserCommand(LoginRequest LoginRequest) : IRequest<AuthenticationResult>;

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
        var principal = await validateUserCredentials.ValidateCredentialsAsync(request.LoginRequest);
        var scopes = principal.FindAll("scope").Select(c => c.Value).Distinct().ToList();
        var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
        // Use the stored address, not what was typed (casing may differ).
        var email = principal.FindFirstValue(ClaimTypes.Email) ?? request.LoginRequest.Email;
        return tokenService.CreateToken(userId, email, roles, scopes);
    }
}
