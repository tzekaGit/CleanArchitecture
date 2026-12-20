namespace CleanArchitecture.Domain.Constants;

public abstract class Policies
{
    public const string CanPurge = nameof(CanPurge);
    public const string ViewUsers = nameof(ViewUsers);
    public const string ManageUsers = nameof(ManageUsers);
    public const string DeleteUsers = nameof(DeleteUsers);
}
