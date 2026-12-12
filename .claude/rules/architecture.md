# Architecture rules

## What each layer does

- **Controllers (`myapi/Controllers`)**: HTTP only. Accept a request DTO, map it to an entity with `IMapper`, call a service, map the result to a response DTO, log, and return an `ActionResult<T>`. Controllers never use `MyDataBaseContext` or repositories, and hold no business logic.
- **Services**: business logic and orchestration. They work with entities (`Repository.Models`), not DTOs, and depend only on repository interfaces.
- **Repository**: all database access through `MyDataBaseContext`. Returns entities. No HTTP types, no DTOs.
- **Entities**: scaffolded entity classes, plus small non-database models such as `Entities.Login`. No logic.
- **DTOs**: request and response `record`s. They reference no other project.

## Project references

The current references are listed below. Don't add new project references or NuGet packages without the user's approval.

- myapi → Services, DTOs, Entities
- Services → Repository, Entities, DTOs
- Repository → Entities
- DTOs, Entities → none

Don't use `Microsoft.AspNetCore.Mvc` below the controller layer.

## Mapping (AutoMapper)

- There is one profile: `Mapper : Profile` in `Services/Mapper.cs`. Add every new map there and don't create other profiles.
- Mapping happens in controllers only.
- DTOs are positional records. When a DTO property comes from a navigation property or has a different name than the entity property, configure it with `.ForCtorParam("Name", opt => opt.MapFrom(src => ...))`. The repository must `Include` any navigation property the map reads.
- Names and types must match, or the map must configure them. Examples: `OrderSum` vs `TotalSum`, `DateOnly` vs `DateTime`.

## API surface

- Controller actions never accept or return entity types. Use `XRequestDTO`/`XResponseDTO`.
- Response DTOs never include `Password`.
- Return `ActionResult<TResponseDTO>`. Never return a tuple, because System.Text.Json serializes it as `{}`. For paged data, return a response record with the items and the total.
- `CreatedAtAction(nameof(...), new { id = ... }, ...)` must name an action that takes `id`.
- Route values come from the route, as in `[HttpGet("{id}")] ... GetById(int id)`. Never use `[FromBody]` on a GET.

## Dependency injection

For every new service or repository:
1. The implementation class is `public`. `Program.cs` is in a different assembly, so `internal` classes can't be registered.
2. The class actually implements its interface.
3. It is registered in `myapi/Program.cs` next to the existing registrations, using the same style: `builder.Services.AddTransient<IXService, XService>();`.
4. Controllers inject `ILogger<TController>`, not `ILogger`.

See "Known issues" in `CLAUDE.md` for existing code that doesn't follow these rules yet. Don't copy those patterns.
