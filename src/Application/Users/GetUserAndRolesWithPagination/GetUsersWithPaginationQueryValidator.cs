using System.ComponentModel.DataAnnotations;

namespace CleanArchitecture.Application.Users.GetTodoItemsWithPagination;

public class GetUsersWithPaginationQueryValidator : AbstractValidator<GetUsersWithPaginationQuery>
{
    public GetUsersWithPaginationQueryValidator()
    {
        RuleFor(x => x.Email)
            .Must(email => string.IsNullOrEmpty(email) || new EmailAddressAttribute().IsValid(email))
            .WithMessage("A valid email address is required.")
            .MaximumLength(254)
            .WithMessage("Email local or domain part exceeds maximum length.");

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("PageSize at least greater than or equal to 1.");
    }
}
