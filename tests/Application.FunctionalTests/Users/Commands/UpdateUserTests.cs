using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Users.Commands;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Models;
using static CleanArchitecture.Application.FunctionalTests.Testing;

namespace CleanArchitecture.Application.FunctionalTests.Users.Commands;

public class UpdateUserTests : BaseTestFixture
{
    private static async Task<(string Id, string Stamp)> RegisterUserAsync(string email)
    {
        var (_, id) = await SendAsync(new RegisterUserCommand(email, "Password123!"));
        var user = await FindAsync<ApplicationUser>(id);
        return (id, user!.ConcurrencyStamp!);
    }

    [Test]
    public async Task ShouldRequireValidUserId()
    {
        var command = new UpdateUserCommand("41b5b337-b03e-414d-831c-d85c9ee014d8", "6303309884", "b73c5baa-6910-42b3-895c-813fdbc18c98");

        await Should.ThrowAsync<NotFoundException>(() => SendAsync(command));
    }

    [Test]
    public async Task ShouldUpdatePhoneNumber()
    {
        await RunAsDefaultUserAsync();
        var (id, stamp) = await RegisterUserAsync("update_1@example.com");

        var result = await SendAsync(new UpdateUserCommand(id, "6303309884", stamp));

        result.Succeeded.ShouldBeTrue();
        var updated = await FindAsync<ApplicationUser>(id);
        updated!.PhoneNumber.ShouldBe("6303309884");
        updated.ConcurrencyStamp.ShouldNotBe(stamp);
    }

    [Test]
    public async Task ShouldResetPhoneConfirmation_WhenNumberChanges()
    {
        await RunAsDefaultUserAsync();
        var (id, _) = await RegisterUserAsync("update_2@example.com");

        var user = await FindAsync<ApplicationUser>(id);
        user!.PhoneNumber = "6303309884";
        user.PhoneNumberConfirmed = true;
        await UpdateAsync(user);
        var current = await FindAsync<ApplicationUser>(id);

        await SendAsync(new UpdateUserCommand(id, "6305550000", current!.ConcurrencyStamp!));

        var updated = await FindAsync<ApplicationUser>(id);
        updated!.PhoneNumber.ShouldBe("6305550000");
        updated.PhoneNumberConfirmed.ShouldBeFalse();
    }

    [Test]
    public async Task ShouldKeepPhoneConfirmation_WhenNumberIsUnchanged()
    {
        await RunAsDefaultUserAsync();
        var (id, _) = await RegisterUserAsync("update_3@example.com");

        var user = await FindAsync<ApplicationUser>(id);
        user!.PhoneNumber = "6303309884";
        user.PhoneNumberConfirmed = true;
        await UpdateAsync(user);
        var current = await FindAsync<ApplicationUser>(id);

        await SendAsync(new UpdateUserCommand(id, "6303309884", current!.ConcurrencyStamp!));

        var updated = await FindAsync<ApplicationUser>(id);
        updated!.PhoneNumberConfirmed.ShouldBeTrue();
    }

    [Test]
    public async Task ShouldThrowConflict_WhenStampIsStale()
    {
        await RunAsDefaultUserAsync();
        var (id, staleStamp) = await RegisterUserAsync("update_4@example.com");

        // User B saves first and rotates the stamp.
        await SendAsync(new UpdateUserCommand(id, "6305550000", staleStamp));

        // User A still holds the old stamp.
        var ex = await Should.ThrowAsync<ConflictException>(
            () => SendAsync(new UpdateUserCommand(id, "6303309884", staleStamp)));

        // The conflict carries user B's stored state, as a DTO (never the entity).
        var current = ex.Current.ShouldBeOfType<UserDetailsDto>();
        current.PhoneNumber.ShouldBe("6305550000");
        current.ConcurrencyStamp.ShouldNotBe(staleStamp);

        // User A's rejected value was not saved.
        var stored = await FindAsync<ApplicationUser>(id);
        stored!.PhoneNumber.ShouldBe("6305550000");
    }
}
