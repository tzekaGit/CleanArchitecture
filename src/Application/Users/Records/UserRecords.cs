using CleanArchitecture.Domain.Models;

namespace CleanArchitecture.Application.Users.Records;

public record RoleDto(string Id, string Name);
public record UserBriefDto(string Id, string UserName, string? Email, string? ConcurrencyStamp)
{
    private sealed class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<ApplicationUser, UserBriefDto>();
        }
    }
};

public record UserDto : IRequest
{
    public string Id { get; set; } = null!;
    public string UserName { get; set; } = string.Empty;
    public string? ConcurrencyStamp { get; set; }
    public string? Email { get; set; }
    public string? NormalizedEmail { get; set; }
    public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
    public int AccessFailedCount { get; set; }


    private sealed class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<ApplicationUser, UserDto>();
        }
    }
}
