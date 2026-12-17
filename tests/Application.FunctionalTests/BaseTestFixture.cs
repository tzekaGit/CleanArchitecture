
using static CleanArchitecture.Application.FunctionalTests.Testing;

namespace CleanArchitecture.Application.FunctionalTests;

[TestFixture]
public abstract class BaseTestFixture
{
    [SetUp]
    public async Task TestSetUp()
    {
        await ResetState();
    }
}
