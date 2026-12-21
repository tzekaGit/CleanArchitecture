using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Mappings;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Users.Queries.Dtos;

namespace CleanArchitecture.Application.Users.GetTodoItemsWithPagination;


public record GetUserRolesWithPaginationQuery : IRequest<PaginatedList<RoleDto>>
{
    public Guid UserId { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetUserRolesWithPaginationQueryHandler : IRequestHandler<GetUserRolesWithPaginationQuery, PaginatedList<RoleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUserRolesWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<RoleDto>> Handle(GetUserRolesWithPaginationQuery request, CancellationToken cancellationToken)
    {

        var QueryValidator = new GetUserRolesWithPaginationQueryValidator();
        QueryValidator.Validate(request);

        return await _context.UserRoles
            .Where(x => x.UserId == request.UserId)
            .ProjectTo<UserRole>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
