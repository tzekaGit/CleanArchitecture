using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Users.Commands.Login;

namespace CleanArchitecture.Security.Identity;

/// <summary>
/// Registered when Authentication:AuthOption is Bearer. MediatR registers LoginUserCommandHandler in every mode and
/// the handler needs an ITokenService, so without this the container fails validation at startup. In this mode
/// Identity's own /login issues the tokens and the JWT login endpoint is not mapped, so this is never called.
/// </summary>
internal sealed class DisabledTokenService : ITokenService
{
    public AuthenticationResult CreateToken(string userId, string email, List<string> roleNames, IReadOnlyList<string> scopes)
        => throw new InvalidOperationException(
            "JWT token issuing is disabled because Authentication:AuthOption is Bearer. Set it to Jwt to use LoginUserCommand.");
}
