
using System.Security.Claims;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;

namespace CleanArchitecture.Application.Users.Validation;

public class ValidateUserCredentials : IValidateUserCredentials
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory;
    public ValidateUserCredentials(
        UserManager<ApplicationUser> userManager,
        IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory)
    {
        this.userManager = userManager;
        this.claimsFactory = claimsFactory;
    }
    /// <summary>
    /// Validates the user credentials provided in the LoginRequest. If the credentials are valid, it returns a ClaimsPrincipal representing the authenticated user. 
    /// If the credentials are invalid or the account is locked, it throws an UnauthorizedAccessException.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    /// <exception cref="UnauthorizedAccessException"></exception>
    public async Task<ClaimsPrincipal> ValidateCredentialsAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            // Spend about the same time as a real password check, so the response time
            // does not reveal which emails are registered.
            userManager.PasswordHasher.HashPassword(new ApplicationUser(), request.Password);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (await userManager.IsLockedOutAsync(user))
            throw new UnauthorizedAccessException("Account is temporarily locked. Please try again later.");

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user);   // increments the counter, and locks out at the configured limit
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        await userManager.ResetAccessFailedCountAsync(user);

        var principal = await claimsFactory.CreateAsync(user);
        return principal;
    }
}
