using System.Security.Claims;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Models;
using Microsoft.AspNetCore.Identity;


namespace CleanArchitecture.Security.Identity;


public class UserPrincipalProvider(UserManager<ApplicationUser> userManager, IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory) : IUserPrincipalProvider
{
    public async Task<ClaimsPrincipal?> GetUserPrincipalAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : await claimsFactory.CreateAsync(user);
    }
}


