---
name: write-unit-tests
description: Write xUnit + Moq unit tests for services, controllers and AutoMapper mappings in this project. Use when the user asks for unit tests.
---

# Write unit tests (xUnit + Moq)

## Check first

- There may be no test project yet. Look for one with `*Tests*.csproj`, or check whether `myapi.sln` lists a test project.
- If none exists, stop and tell the user. Don't create the project, add packages or change the solution without explicit approval.
- When the user approves, the agreed setup is a `Tests/Tests.csproj` (net9.0) referencing `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` and `Moq`, with project references to Services, Repository, Entities, DTOs and myapi. Add it with `dotnet sln myapi.sln add Tests/Tests.csproj`.
- Test only `public` classes. Don't add `InternalsVisibleTo` as a workaround without asking.

## What to test

| Target | How |
|---|---|
| Services | `new XService(mockRepo.Object)` with `Mock<IXRepository>`. Check the returned values and `mockRepo.Verify(...)`. |
| Controllers | A mocked `IXService`, a real `IMapper` built from the project's profile, and `NullLogger<XController>.Instance`. Check the `ActionResult` type (`OkObjectResult`, `NotFoundResult`, `CreatedAtActionResult`) and the DTO it contains. |
| Mapping | A single test that validates the whole profile. |

Repositories aren't unit-tested with mocks. Testing them would need a database (integration tests), which is out of scope unless the user asks.

## Conventions

- One test class per tested class: `XServiceTests`, `XControllerTests`, `MapperTests`.
- Method names: `Method_Scenario_ExpectedResult`, e.g. `GetById_UserNotFound_ReturnsNotFound`.
- Use Arrange / Act / Assert. Write tests as `async Task`, never with `.Result`.
- Cover the null and not-found paths, not only the success path.

## Examples

```csharp
public class UserServiceTests
{
    [Fact]
    public async Task Post_ValidUser_ReturnsSavedUser()
    {
        var repo = new Mock<IUserRepository>();
        var user = new User { Id = 1, Email = "a@b.com" };
        repo.Setup(r => r.Post(user)).ReturnsAsync(user);
        var service = new UserService(repo.Object);

        User result = await service.Post(user);

        Assert.Equal(1, result.Id);
        repo.Verify(r => r.Post(user), Times.Once);
    }
}

public class MapperTests
{
    [Fact]
    public void MapperProfile_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<global::Mapper>());
        config.AssertConfigurationIsValid();
    }
}
```

The profile class is named `Mapper` and sits in the global namespace, so refer to it as `global::Mapper` to avoid confusing it with `AutoMapper.Mapper`. `MapperProfile_IsValid` must keep passing: when you add a map, configure or ignore every destination member.

## Run

- All tests: `dotnet test`
- One test: `dotnet test --filter "FullyQualifiedName~UserServiceTests.Post_ValidUser_ReturnsSavedUser"`
