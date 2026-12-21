using CleanArchitecture.Application.Common.Models;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Common.Security;

public static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this IdentityResult result)
    {
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(e => e.Description));
    }
    public static void ThrowIfFailed(this IdentityResult result, string property)
    {
        if (!result.Succeeded)
            throw new ValidationException(result.Errors.Select(e => new ValidationFailure(property, e.Description)));
    }

}
