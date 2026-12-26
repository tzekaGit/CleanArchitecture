using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Common.Security;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace CleanArchitecture.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IAuthorizationService authorizationService,
    IUserPrincipalProvider principalProvider
    ) : IIdentityService

{
    public Task<List<RoleDto>> GetRolesAsync(CancellationToken ct) =>
                    roleManager.Roles
                        .OrderBy(r => r.Name)
                        .Select(r => new RoleDto(r.Id, r.Name!))
                        .ToListAsync(ct);   // RoleManager.Roles is IQueryable with the EF stores

    public Task<List<UserBriefDto>> GetUsersAsync(CancellationToken ct)
    {
        return userManager.Users
                        .Select(u => new UserBriefDto(u.Id, u.UserName!, u.Email, u.ConcurrencyStamp))
                        .ToListAsync(ct);
    }

    public async Task<(bool, string[])> RenameRoleAsync(string id, string newName)
    {
        var role = await roleManager.FindByIdAsync(id);
        if (role is null) return (false, ["Role not found"]);
        role.Name = newName;
        var result = await roleManager.UpdateAsync(role);   // re-normalizes the name
        return (result.Succeeded, result.Errors.Select(e => e.Description).ToArray());
    }

    // CreateRoleAsync: roleManager.CreateAsync(new IdentityRole(name))
    // AddToRoleAsync:  userManager.FindByIdAsync(id) then userManager.AddToRoleAsync(user, role)

    public async Task<string?> GetUserNameAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);

        return user?.UserName;
    }

    public async Task<string?> GetUserEmailAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);

        return user?.Email;
    }

    public async Task<(Result Result, string UserId)> CreateUserAsync(string userName, string password, string password1)
    {
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = userName,
        };

        var result = await userManager.CreateAsync(user, password);

        return (result.ToApplicationResult(), user.Id);
    }

    public async Task<bool> IsInRoleAsync(string userId, string role)
    {
        var user = await userManager.FindByIdAsync(userId);

        return user != null && await userManager.IsInRoleAsync(user, role);
    }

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
    //    var user = await userManager.FindByIdAsync(userId);

    //    return user != null ? await userManager.DeleteAsync(user) : Result.Success();
    //}

    public async Task<Result> DeleteUserAsync(ApplicationUser user)
    {
        var result = await userManager.DeleteAsync(user);

        return result.ToApplicationResult();
    }

}
