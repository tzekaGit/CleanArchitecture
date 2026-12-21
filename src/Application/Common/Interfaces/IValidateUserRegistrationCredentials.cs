using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Common.Interfaces;

public interface IValidateUserRegistrationRequest
{
    Task<IdentityResult> ValidateUserRegistrationAsync(string email, string password, CancellationToken cancellationToken = default);
}
