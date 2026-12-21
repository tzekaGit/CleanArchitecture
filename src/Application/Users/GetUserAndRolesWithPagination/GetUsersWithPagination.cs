using CleanArchitecture.Application.Common.Mappings;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Users.GetTodoItemsWithPagination;

public record GetUsersWithPaginationQuery : IRequest<PaginatedList<UserBreafDto>>
{
    public string? Email { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetUsersWithPaginationQueryHandler(UserManager<ApplicationUser> userManager, IMapper mapper) : IRequestHandler<GetUsersWithPaginationQuery, PaginatedList<UserBreafDto>>
{
    public async Task<PaginatedList<UserBreafDto>> Handle(GetUsersWithPaginationQuery request, CancellationToken cancellationToken)
    {

        var QueryValidator = new GetUsersWithPaginationQueryValidator();
        QueryValidator.Validate(request);

        return await userManager.Users
                             .Where(u => u.Email == request.Email || request.Email == null)
                             .OrderBy(x => x.UserName)
                             .ProjectTo<UserBreafDto>(mapper.ConfigurationProvider)
                             .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);


    }

}
