using CleanArchitecture.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Dotnet10.Security.Identity;

public class SecurityService : ISecurityService
{
    private readonly IApplicationDbContext _context;
    private readonly IUserPrincipalProvider _principalProvider;
    private readonly IAuthorizationService _authorizationService;

    private readonly ISender _sender;
    public SecurityService(
        IApplicationDbContext context,
        ISender sender,
        IUserPrincipalProvider principalProvider,
        IAuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
        _sender = sender;
        _context = context;
        _principalProvider = principalProvider;
    }

    public async Task<string?> GetUserNameAsync(Guid userId)
    {
        var user = _context.Users.SingleOrDefault(usr => usr.Id == userId);
        return user?.UserName;
    }

    //public async Task<bool> IsInRoleAsync(string userId, string role)
    //{
    //    var user = await _userManager.FindByIdAsync(userId);

    //    return user != null && await _userManager.IsInRoleAsync(user, role);
    //}

    public async Task<bool> AuthorizeAsync(Guid userId, string policyName)
    {
        // Get a ClaimsPrincipal for the user (could be from any auth provider)
        var principal = await _principalProvider.GetUserPrincipalAsync(userId);

        if (principal is null)
            return false;

        // Authorize using ASP.NET Core policies (or any policy system)
        var result = await _authorizationService.AuthorizeAsync(principal, policyName);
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
