using System.Text;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using FluentValidation.Results;

namespace CleanArchitecture.Application.Users.Commands;

public sealed record RegistrationResult(Result result, string UserId);
public sealed record RegisterUserResponse(string Id);
public sealed record RegisterUserCommand(string Email, string Password) : IRequest<RegistrationResult>
{
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(", Password = ").Append(Password);
        return true;
    }
};
public sealed class RegisterUserCommandHandler(IIdentityService identityService) : IRequestHandler<RegisterUserCommand, RegistrationResult>
{
    public async Task<RegistrationResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {

        var (result, userId) = await identityService.CreateUserAsync(request.Email, request.Password);

        if (!result.Succeeded)
            throw new ValidationException(result.Errors.Select(e => new ValidationFailure("Registration", e)));

        return new RegistrationResult(result, userId);

    }

}
