using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Users.Commands;
using CleanArchitecture.Application.Users.Records;
using CleanArchitecture.Domain.Models;
using static CleanArchitecture.Application.FunctionalTests.Testing;

namespace CleanArchitecture.Application.FunctionalTests.Users.Commands;

public class UpdateUserTests : BaseTestFixture
{
    [Test]
    public async Task ShouldRequireValidUserId()
    {

        var command = new UpdateUserCommand("41b5b337-b03e-414d-831c-d85c9ee014d8", "testing@local", "6303309884", "b73c5baa-6910-42b3-895c-813fdbc18c98");
        await Should.ThrowAsync<NotFoundException>(() => SendAsync(command));
    }

    [Test]
    public async Task ShouldUpdateUser()
    {
        var userId = await RunAsDefaultUserAsync();

        var (_, newUserId) = await SendAsync(new RegisterUserCommand("testing_3@local", "Password123!"));
        var user = await FindAsync<ApplicationUser>(newUserId);

        if (user == null)
        {
            throw new Exception("User not found");
        }
        ;

        var command = new UpdateUserCommand
        (
           Id: user.Id,
           Email: "testing_3_1_local",
           PhoneNumber: "6303309884",
           ConcurrencyStamp: user.ConcurrencyStamp ?? ""
        );

        var response = await SendAsync(command);

        if (response.GetType() == typeof(Result))
        {
            var item = response.ShouldBeOfType<Result>();
            item.Succeeded.ShouldBeTrue();
            item.Errors.ShouldBeEmpty();

        }
        else if (response.GetType() == typeof(UserDto))
        {
            var item = response.ShouldBeOfType<UserDto>();
            item!.Email.ShouldBe(command.Email);
            item.ConcurrencyStamp.ShouldNotBeNull();
            item!.ConcurrencyStamp.ShouldBe(command.ConcurrencyStamp);
        }




        //item.ConcurrencyStamp.ShouldBe(userId.ConcurrencyStamp);
    }
}
