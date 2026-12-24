using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Models;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Users.Commands;

// Email is intentionally not part of this command: changing it needs its own flow (verification,
// UserName kept in sync, security stamp rotated). Phone number is the only plain profile field for now.
public sealed record UpdateUserCommand(string Id, string? PhoneNumber, string ConcurrencyStamp) : IRequest<Result>;

public sealed class UpdateUserCommandHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<UpdateUserCommand, Result>
{
    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id)
                   ?? throw new NotFoundException("Users", request.Id);

        // The entity was just loaded, so it holds what is stored now. If the stamp differs, someone else saved
        // after the client loaded its form. Return the stored state (as a DTO, never the entity) so the client can merge.
        if (user.ConcurrencyStamp != request.ConcurrencyStamp)
            throw new ConflictException("The user was changed by someone else.", ToDetails(user));

        var phoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        if (user.PhoneNumber != phoneNumber)
        {
            user.PhoneNumber = phoneNumber;
            user.PhoneNumberConfirmed = false;   // a changed number has to be verified again
        }

        // One write: Identity runs the user validators first, so a validation failure leaves nothing stored.
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            // The narrow race: someone saved between the comparison above and this save.
            if (result.Errors.Any(e => e.Code == "ConcurrencyFailure"))
            {
                var latest = await userManager.Users.AsNoTracking()
                                              .FirstAsync(u => u.Id == request.Id, cancellationToken);
                throw new ConflictException("The user was changed by someone else.", ToDetails(latest));
            }

            throw new Common.Exceptions.ValidationException(result.Errors.Select(e => new ValidationFailure("UpdateUser", e.Description)));
        }

        return Result.Success();
    }

    private static UserDetailsDto ToDetails(ApplicationUser user) =>
        new(user.Id, user.UserName, user.Email, user.PhoneNumber, user.PhoneNumberConfirmed, user.ConcurrencyStamp);
}
