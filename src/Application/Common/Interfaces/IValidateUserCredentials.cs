using System.Security.Claims;

namespace CleanArchitecture.Application.Common.Interfaces;

public interface IValidateUserCredentials
{
    Task<ClaimsPrincipal> ValidateCredentialsAsync(string email, string password);
}
