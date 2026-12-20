using System.Security.Claims;
using Microsoft.AspNetCore.Identity.Data;

namespace CleanArchitecture.Application.Common.Interfaces;

public interface IValidateUserCredentials
{
    Task<ClaimsPrincipal> ValidateCredentialsAsync(LoginRequest request);
}
