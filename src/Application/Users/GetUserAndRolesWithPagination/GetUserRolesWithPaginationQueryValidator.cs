using Dotnet10.Application.Common.Validation.Rules;

namespace CleanArchitecture.Application.Users.GetTodoItemsWithPagination;

public class GetUserRolesWithPaginationQueryValidator : AbstractValidator<GetUserRolesWithPaginationQuery>
{
    public GetUserRolesWithPaginationQueryValidator()
    {
        RuleFor(x => x.UserId)
           .ValidGuid()
           .NotEqual(Guid.Empty).WithMessage("UserId must not be an empty GUID.");

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("PageSize at least greater than or equal to 1.");
    }
}
