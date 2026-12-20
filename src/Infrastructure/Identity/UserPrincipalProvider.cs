using System.Security.Claims;
using CleanArchitecture.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
public interface IUserPrincipalProvider
{
    Task<ClaimsPrincipal?> GetUserPrincipalAsync(Guid userId);
}
internal class UserPrincipalProvider : IUserPrincipalProvider
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserClaimsPrincipalFactory<ApplicationUser> _claimsFactory;

    public UserPrincipalProvider(UserManager<ApplicationUser> userManager, IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory)
    {
        _userManager = userManager;
        _claimsFactory = claimsFactory;
    }

    public async Task<ClaimsPrincipal?> GetUserPrincipalAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : await _claimsFactory.CreateAsync(user);
    }
}


