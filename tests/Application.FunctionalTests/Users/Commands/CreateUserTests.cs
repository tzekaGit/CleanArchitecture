using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Users.Commands;
using CleanArchitecture.Domain.Models;
using static CleanArchitecture.Application.FunctionalTests.Testing;

namespace CleanArchitecture.Application.FunctionalTests.Users.Commands;

public class RegisterUserTests : BaseTestFixture
{
    [Test]
    public async Task ShouldRequireMinimumFields()
    {
        var command = new RegisterUserCommand("test_1@example.com", "Password123!");

        await Should.ThrowAsync<ValidationException>(() => SendAsync(command));
    }

    [Test]
    public async Task ShouldRejectWeakPassword()
    {
        var command = new RegisterUserCommand("weak_1@example.com", "abc");

        // Identity's password rules must come back as the application's ValidationException (HTTP 400), not a 500.
        await Should.ThrowAsync<ValidationException>(() => SendAsync(command));
    }

    [Test]
    public async Task ShouldRegisterUser()
    {
        var userId = await RunAsDefaultUserAsync();

        var command = new RegisterUserCommand("test_1@example.com", "Password123!");

        var (_, newUserId) = await SendAsync(command);

        var item = await FindAsync<ApplicationUser>(newUserId);

        item.ShouldNotBeNull();
        item.Email.ShouldBe(command.Email);
    }
}
