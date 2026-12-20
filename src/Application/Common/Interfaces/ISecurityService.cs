namespace CleanArchitecture.Application.Common.Interfaces;

public interface ISecurityService
{
    // Task<string?> GetUserNameAsync(Guid userId);

    // Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AuthorizeAsync(string userId, string policyName);

    //  Task<Result> DeleteUserAsync(string userId);
}
