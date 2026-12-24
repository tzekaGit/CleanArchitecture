using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Common.Security;
using CleanArchitecture.Domain.Models;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Users.Commands;

public sealed record UpdateUserCommand(string Id, string Email, string PhoneNumber, string ConcurrencyStamp) : IRequest<Result>;

public sealed class UpdateUserCommandHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<UpdateUserCommand, Result>
{
    async Task<Result> IRequestHandler<UpdateUserCommand, Result>.Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Create a new ApplicationUser instance with the updated properties
        var user = new ApplicationUser
        {
            Id = request.Id,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber?.Trim(),
            ConcurrencyStamp = request.ConcurrencyStamp
        };

        var errors = new List<IdentityError>();

        // If there are validation errors, throw a ValidationException with the errors
        var userDto = await userManager.FindByIdAsync(user.Id);

        // Guard.Against.NotFound(user.UserName, UserBriefDto);
        if (userDto == null)
            throw new NotFoundException($"User with Email {user.Email} not found", "Users");

        // Check if the ConcurrencyStamp matches to ensure the user has not been modified by another process

        if (userDto.ConcurrencyStamp != request.ConcurrencyStamp)
            throw new ConflictException("The user was changed by someone else.", userDto);


        // If the phone number has changed, reset the PhoneNumberConfirmed property to false
        if (user.PhoneNumber != userDto.PhoneNumber)
        {
            userDto.PhoneNumber = user.PhoneNumber;
            user.PhoneNumberConfirmed = false;
        }
        userDto.Email = user.Email;
        userDto.UserName = user.Email;
        //Upgrade the existing user with the new values
        //UserBriefDto.UserName = user.UserName;
        var result = await userManager.UpdateAsync(userDto);

        if (!result.Succeeded)
            throw new Common.Exceptions.ValidationException(result.Errors.Select(e => new ValidationFailure("UpdateUser", e.Description)));

        return result.ToApplicationResult();

    }
}
