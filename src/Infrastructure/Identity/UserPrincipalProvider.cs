using System.Security.Claims;
using CleanArchitecture.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Infrastructure.Identity;

public interface IUserPrincipalProvider
{
    Task<ClaimsPrincipal?> GetUserPrincipalAsync(string userId);
}
public class UserPrincipalProvider(UserManager<ApplicationUser> userManager, IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory) : IUserPrincipalProvider
{
    public async Task<ClaimsPrincipal?> GetUserPrincipalAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : await claimsFactory.CreateAsync(user);
    }
}


