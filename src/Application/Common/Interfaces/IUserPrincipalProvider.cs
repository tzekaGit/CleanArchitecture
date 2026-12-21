using System.Security.Claims;

namespace CleanArchitecture.Application.Common.Interfaces;

public interface IUserPrincipalProvider
{
    Task<ClaimsPrincipal?> GetUserPrincipalAsync(string userId);
}
