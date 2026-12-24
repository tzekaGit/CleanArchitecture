using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Users.Commands;
using CleanArchitecture.Application.Users.GetTodoItemsWithPagination;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Constants;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Domain.Models;
using CleanArchitecture.Infrastructure.Validation;
using CleanArchitecture.Security.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace CleanArchitecture.Web.Endpoints;

public class Users : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        var services = ((IEndpointRouteBuilder)groupBuilder).ServiceProvider;
        var authValue = services.GetRequiredService<IOptions<AuthenticationSettings>>()
                                  .Value
                                  .AuthValue;

        if (authValue != TokenFormat.Jwt)
        {
            groupBuilder.MapIdentityApi<ApplicationUser>();

        }
        else
        {
            groupBuilder.MapPost(LoginUser, "Login").AllowAnonymous();
            groupBuilder.MapPost(RegisterUser, "Register").AllowAnonymous();
            groupBuilder.MapGet(GetUsersWithPagination)
                        .RequireAuthorization(Policies.ViewUsers)
                        .ValidateRequest<GetUsersWithPaginationQuery>();
            groupBuilder.MapPut(UpdateUser, "Update").RequireAuthorization(Policies.ManageUsers);
        }


    }

    [EnableRateLimiting(RateLimitPolicies.Login)]
    public async Task<Ok<AuthenticationResult>> LoginUser(ISender sender, LoginRequest request)
    {
        var result = await sender.Send(new LoginUserCommand(request.Email, request.Password));
        return TypedResults.Ok(result);
    }
    public async Task<Created<RegisterUserResponse>> RegisterUser(ISender sender, RegisterRequest request)
    {
        var (_, userId) = await sender.Send(new RegisterUserCommand(request.Email, request.Password));
        return TypedResults.Created($"/api/Users/{userId}", new RegisterUserResponse(userId));
    }

    public async Task<Ok<PaginatedList<UserBriefDto>>> GetUsersWithPagination(ISender sender, [AsParameters] GetUsersWithPaginationQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    public async Task<Results<NoContent, BadRequest>> UpdateUser(ISender sender, string Id, UpdateUserCommand command)
    {
        if (Id != command.Id) return TypedResults.BadRequest();
        var result = await sender.Send(command);

        return TypedResults.NoContent();
    }

    //    var adminUsers = groupBuilder.MapGroup("")
    //                                 .RequireAuthorization(policy => policy.RequireRole("Administrator"));


    //    // Get user roles
    //    adminUsers.MapGet("/{userId:guid}/roles", async (
    //                Guid userId,
    //                UserManager<ApplicationUser> userManager) =>
    //                {
    //                    var user = await userManager.FindByIdAsync(userId.ToString());
    //                    if (user is null) return Results.NotFound();

    //                    var roles = await userManager.GetRolesAsync(user);
    //                    return Results.Ok(roles);
    //                });

    //    // Assign a role
    //    adminUsers.MapPost("/{userId:guid}/roles", async (
    //                Guid userId,
    //                AssignRoleRequest request,
    //                UserManager<ApplicationUser> userManager,
    //                RoleManager<IdentityRole> roleManager) =>
    //                {
    //                    var user = await userManager.FindByIdAsync(userId.ToString());
    //                    if (user is null) return Results.NotFound();

    //                    if (!await roleManager.RoleExistsAsync(request.RoleName))
    //                        return Results.BadRequest($"Role '{request.RoleName}' does not exist.");

    //                    var result = await userManager.AddToRoleAsync(user, request.RoleName);
    //                    return result.Succeeded ? Results.NoContent() : Results.BadRequest(result.Errors);
    //                });

    //    // Remove a role
    //    adminUsers.MapDelete("/{userId:guid}/roles/{roleName}", async (
    //                Guid userId,
    //                string roleName,
    //                UserManager<ApplicationUser> userManager) =>
    //                {
    //                    var user = await userManager.FindByIdAsync(userId.ToString());
    //                    if (user is null) return Results.NotFound();

    //                    var result = await userManager.RemoveFromRoleAsync(user, roleName);
    //                    return result.Succeeded ? Results.NoContent() : Results.BadRequest(result.Errors);
    //                });

    //    // Delete user
    //    adminUsers.MapDelete("/{userId:guid}", async (
    //                Guid userId,
    //                UserManager<ApplicationUser> userManager) =>
    //                {
    //                    var user = await userManager.FindByIdAsync(userId.ToString());
    //                    if (user is null) return Results.NotFound();

    //                    var result = await userManager.DeleteAsync(user);
    //                    return result.Succeeded ? Results.NoContent() : Results.BadRequest(result.Errors);
    //                });

    public sealed record AssignRoleRequest(string RoleName);
}
