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
        var command = new RegisterUserCommand("11661F15-482F-4A2B-8102-AF2D8190725E", "test_1@example.com", "Password123!");

        await Should.ThrowAsync<ValidationException>(() => SendAsync(command));
    }

    [Test]
    public async Task ShouldRejectWeakPassword()
    {
        var command = new RegisterUserCommand("11661F15-482F-4A2B-8102-AF2D8190725E", "test_1@example.com", "abc");

        // Identity's password rules must come back as the application's ValidationException (HTTP 400), not a 500.
        await Should.ThrowAsync<ValidationException>(() => SendAsync(command));
    }

    [Test]
    public async Task ShouldRegisterUser()
    {
        var userId = await RunAsDefaultUserAsync();

        var command = new RegisterUserCommand("11661F15-482F-4A2B-8102-AF2D8190725E", "test_1@example.com", "Password123!");

        await SendAsync(command);

        var item = await FindAsync<ApplicationUser>(userId);

        item.ShouldNotBeNull();
        item.Email.ShouldBe(command.Email);
    }
}
