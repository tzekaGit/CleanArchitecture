using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Common.Security;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Models;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Users.Commands;

public record UpdateUserCommand(UserDto updatedUser) : IRequest<Result>;

public sealed class UpdateUserCommandHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<UpdateUserCommand, Result>
{
    async Task<Result> IRequestHandler<UpdateUserCommand, Result>.Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Create a new ApplicationUser instance with the updated properties
        var user = new ApplicationUser
        {
            UserName = request.updatedUser.UserName,
            Email = request.updatedUser.Email,
            PhoneNumber = request.updatedUser.PhoneNumber,
            PhoneNumberConfirmed = request.updatedUser.PhoneNumberConfirmed,
            LockoutEnabled = request.updatedUser.LockoutEnabled,
            EmailConfirmed = request.updatedUser.EmailConfirmed,
            LockoutEnd = request.updatedUser.LockoutEnd,

        };

        var errors = new List<IdentityError>();

        // If there are validation errors, throw a ValidationException with the errors
        var userDto = await userManager.Users
                                       .Where(u => u.Email == user.Email)
                                       .FirstOrDefaultAsync(cancellationToken);
        // Guard.Against.NotFound(user.UserName, UserBreafDto);
        if (userDto == null)
            throw new NotFoundException($"User with Email {user.Email} not found", "Users");

        // Assign the Id of the existing user to the new user instance
        user.Id = userDto.Id;

        // whichever profile fields you expose
        userDto.PhoneNumber = user.PhoneNumber;
        userDto.PhoneNumberConfirmed = user.PhoneNumberConfirmed;

        foreach (var validator in userManager.UserValidators)
        {
            var response = await validator.ValidateAsync(userManager, user);
            if (!response.Succeeded) errors.AddRange(response.Errors);
        }

        if (errors.Count > 0)
            throw new ValidationException(errors.Select(e => new ValidationFailure("UpdateUser", e.Description)));

        //Upgrade the existing user with the new values
        //UserBreafDto.UserName = user.UserName;
        var result = await userManager.UpdateAsync(userDto);

        if (!result.Succeeded)
            throw new ValidationException(result.Errors.Select(e => new ValidationFailure("UpdateUser", e.Description)));

        return result.ToApplicationResult();

    }
}
