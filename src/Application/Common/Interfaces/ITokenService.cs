using CleanArchitecture.Application.Users.Commands.Login;

namespace CleanArchitecture.Application.Common.Interfaces;

public interface ITokenService
{
    /// <summary>
    /// Creates an authentication token for a given user.
    /// </summary>
    /// <param name="user">User entity</param>
    /// <returns>Token result containing token string and expiration</returns>
    AuthenticationResult CreateToken(string userId, string email, List<string> roleNames, IReadOnlyList<string> scopes);
}
