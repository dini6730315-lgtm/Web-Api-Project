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

## Clean code

Apply these to new and changed code. Don't refactor existing code that the task doesn't touch; mention problems instead (see "Working agreements" in `CLAUDE.md`).

- **One job per method.** Keep methods short and focused. If a method needs a comment to separate its steps, split it into well-named private methods.
- **One responsibility per class.** Controllers do HTTP only, services hold business logic, and repositories do database access (see `architecture.md`). Don't put logic in the wrong layer to save a file.
- **Clear names.** Use full, descriptive names (`totalSum`, `existingUser`), not abbreviations or one-letter names, except short lambda parameters (`u => u.Email`) and loop indexes.
- **No magic values.** Put repeated or meaningful numbers and strings in a named `const` or in configuration, e.g. `private const int MinPasswordScore = 2;`.
- **Early returns.** Check invalid input and "not found" first and return; avoid deep `if`/`else` nesting.
  ```csharp
  var user = await _userService.GetById(id);
  if (user == null)
      return NotFound();
  return Ok(_mapper.Map<UserResponseDTO>(user));
  ```
- **No duplication.** If the same logic appears twice, extract it into one method. Mapping belongs in `Services/Mapper.cs`, not copied between controllers.
- **No dead code.** Remove unused variables, parameters, methods and commented-out code. Git keeps the history.
- **Comments explain why, not what.** Code should read clearly without comments; add one only for a non-obvious reason, workaround or rule.
- **Small parameter lists.** More than about four parameters usually means a DTO or record should be passed instead.
- **Fail clearly.** Don't swallow exceptions with an empty `catch`. Catch only what you can handle, and log it with `ILogger<T>`.

## Formatting

- Follow `.editorconfig`: 4-space indentation, CRLF line endings, System usings first.
- Hand-written files use block-scoped namespaces. Only scaffolded files use file-scoped namespaces.
- Don't leave unused usings. Remove template comments such as "For more information on enabling Web API…" from new files.
- Save files as UTF-8, since some contain Hebrew.
