---
name: new-service
description: Create a service interface and implementation in the Services project and register it for DI. Use when adding a service or adding methods to an existing one.
---

# Create a service

## Before you start

- Read `Services/IUserServices.cs` and `Services/UserServices.cs`; they show the registered, public pattern.
- The repository interface it depends on must exist. If it doesn't, use the `new-repository` skill first.

## Steps

1. Create `Services/IXService.cs` with a `public interface IXService` in namespace `Services`.
   - Methods take and return entities (`Repository.Models`), never DTOs.
   - Use names in the existing style (`GetById`, `Post`, `Put`, `GetX`), with no `Async` suffix.
2. Create `Services/XService.cs` with a `public class XService : IXService`.
   - Inject `IXRepository` through the constructor into `private readonly IXRepository _xRepository`.
   - Every method is `async Task<T>` and awaits the repository.
   - Business rules (validation, calculations such as an order total) belong here, not in the controller or repository.
3. Register it in `myapi/Program.cs` next to the existing lines, e.g. `builder.Services.AddTransient<IXService, XService>();`. Register the repository too if it isn't already.
4. Run `dotnet build myapi.sln`.

## Checklist

- The class is `public` and declares `: IXService`.
- No `Microsoft.AspNetCore.Mvc`, no DTOs, no `DbContext`.
- No `.Result` and no `async void`.
- Methods that change data return the saved entity, or `null` when there was nothing to change.
