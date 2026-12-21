using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Infrastructure.Validation;

public class ValidateUserRegistrationRequest : IValidateUserRegistrationRequest
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory;
    public ValidateUserRegistrationRequest(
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
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    /// <exception cref="UnauthorizedAccessException"></exception>
    public async Task<IdentityResult> ValidateUserRegistrationAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user != null)
            throw new Exception("The user name is already taken.");

        var newUser = new ApplicationUser { UserName = email, Email = email };

        var errors = new List<IdentityError>();
        foreach (var validator in userManager.PasswordValidators)
        {
            var result = await validator.ValidateAsync(userManager, new ApplicationUser(), password);
            if (!result.Succeeded) errors.AddRange(result.Errors);
        }
        foreach (var validator in userManager.UserValidators)
        {
            var result = await validator.ValidateAsync(userManager, newUser);
            if (!result.Succeeded) errors.AddRange(result.Errors);
        }

        return errors.Count == 0 ? IdentityResult.Success : IdentityResult.Failed(errors.ToArray());
    }

}
