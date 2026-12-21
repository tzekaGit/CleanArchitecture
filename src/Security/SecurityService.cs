using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Security.Identity;
using Microsoft.AspNetCore.Authorization;

namespace CleanArchitecture.Security;

public class SecurityService(IUserPrincipalProvider principalProvider, IAuthorizationService authorizationService) : ISecurityService
{


    //public async Task<string?> GetUserNameAsync(Guid userId)
    //{
    //    var user = userManager.Users.Find(usr => usr.Id == userId.ToString);
    //    return user?.UserName;
    //}

    //public async Task<bool> IsInRoleAsync(string userId, string role)
    //{
    //    var user = await _userManager.FindByIdAsync(userId);

    //    return user != null && await _userManager.IsInRoleAsync(user, role);
    //}

    public async Task<bool> AuthorizeAsync(string userId, string policyName)
    {
        // Get a ClaimsPrincipal for the user (could be from any auth provider)
        var principal = await principalProvider.GetUserPrincipalAsync(userId);

        if (principal is null)
            return false;

        // Authorize using ASP.NET Core policies (or any policy system)
        var result = await authorizationService.AuthorizeAsync(principal, policyName);
        return result.Succeeded;
    }

    //public async Task<Result> DeleteUserAsync(string userId)
    //{
    //    var user = await _userManager.FindByIdAsync(userId);

    //    return user != null ? await DeleteUserAsync(user) : Result.Success();
    //}

    //public async Task<Result> DeleteUserAsync(ApplicationUser user)
    //{
    //    var result = await _userManager.DeleteAsync(user);

    //    return result.ToApplicationResult();
    //}
}
