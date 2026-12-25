using System.Text;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using FluentValidation.Results;

namespace CleanArchitecture.Application.Users.Commands;
/// <summary>
///
/// </summary>
/// <param name="result"></param>
/// <param name="UserId"></param>
public sealed record RegisterUserResponse(Result result);
public sealed record RegisterUserCommand(string Email, string Password) : IRequest<RegisterUserResponse>
{
    private bool PrintMembers(StringBuilder builder)
    {
        // Print only what is safe to log; the behaviours log the request via ToString().
        builder.Append("Email = ").Append(Email);
        return true;
    }
};
/// <summary>
/// Handles the registration of a new user using the provided IIdentityService. It processes the RegisterUserCommand and returns a RegisterUserResponse indicating the success or failure of the operation.
/// </summary>
/// <param name="identityService"></param>
public sealed class RegisterUserCommandHandler(IIdentityService identityService) : IRequestHandler<RegisterUserCommand, RegisterUserResponse>
{
    public async Task<RegisterUserResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {

        var result = await identityService.CreateUserAsync(request.Email, request.Password);

        if (!result.Result.Succeeded)
            throw new Common.Exceptions.ValidationException(result.Errors.Select(e => new ValidationFailure("Registration", e)));

    }

}
