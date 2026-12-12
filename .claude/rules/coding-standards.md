---
paths:
  - "**/*.cs"
---

# Coding standards

## Naming

- Services: `IXService` / `XService` in project `Services`. Repositories: `IXRepository` / `XRepository` in project `Repository`.
- DTOs:
  - Use `XRequestDTO` for input and `XResponseDTO` for output (as in `UserRequestDTO` / `UserResponseDTO`).
  - When one shape is used in both directions, `XDTO` is acceptable; `CategoryDTO` and `ProductDTO` already do this.
  - A paged list is returned as a response record with the items and the total, e.g. `ProductPageResponseDTO(List<ProductDTO> Items, int TotalCount)`.
- Controllers: the existing ones mix singular and plural names (`CategoryController`, `UsersController`); don't rename them. For a new controller, ask the user which form to use if it isn't obvious.
- Methods:
  - Follow the style of the entity's existing interface. That means HTTP-verb names (`Post`, `Put`, `GetById`, `PostLogin`) and `GetX` for lists (`GetCategory`, `GetProducts`).
  - Service and repository methods have no `Async` suffix.
- Namespaces: `myapi.Controllers`, `Services`, `Repository`, `DTOs`. Entities are in `Repository.Models`.

## Fields

- In new classes, use `private readonly` fields named `_camelCase`, assigned in the constructor, as the controllers already do (`_mapper`, `_logger`, `_orderService`).
- In existing classes, keep the current field names (`repository`, `db`). Change them only when the user has approved a change to that class.

## Async

- Use async all the way from controller to repository: `async Task<T>`, and the EF Core async APIs (`ToListAsync`, `FindAsync`, `FirstOrDefaultAsync`, `AddAsync`, `SaveChangesAsync`).
- Never use `.Result`, `.Wait()` or `async void`, and never call an async method without awaiting it.
- A lookup that finds nothing returns `null`. The caller checks for it, and the controller turns it into a 4xx result (`NotFound()`, `BadRequest()`).

## Logging

- Use the injected `ILogger<T>`. Never use `Console.WriteLine`.
- In new code, use message templates rather than string interpolation:
  ```csharp
  _logger.LogInformation("Added order {OrderId} for user {UserId}", order.Id, order.UserId);
  ```
- Never log passwords.

## Formatting

- Follow `.editorconfig`: 4-space indentation, CRLF line endings, System usings first.
- Hand-written files use block-scoped namespaces. Only scaffolded files use file-scoped namespaces.
- Don't leave unused usings. Remove template comments such as "For more information on enabling Web API…" from new files.
- Save files as UTF-8, since some contain Hebrew.
