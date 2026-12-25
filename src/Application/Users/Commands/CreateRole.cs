using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Roles.Commands;


public sealed record CreateRoleCommand(string Id, string Name) : IRequest<string>;

/// <summary>
/// Handles the creation of a new role using the provided RoleManager. It processes the CreateRoleCommand and returns a CreatedRoleResponse indicating the success or failure of the operation. 
/// </summary>
/// <param name="roleManager"></param>
public sealed class CreateRoleCommandHandler(RoleManager<IdentityRole> roleManager) : IRequestHandler<CreateRoleCommand, string>
{
    async Task<string> IRequestHandler<CreateRoleCommand, string>.Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = new IdentityRole { Name = request.Name, Id = request.Id };

        var result = await roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => new ValidationFailure(e.Code, e.Description)));
        }
    }
}
