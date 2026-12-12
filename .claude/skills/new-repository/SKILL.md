---
name: new-repository
description: Create a repository interface and implementation in the Repository project that uses MyDataBaseContext with async EF Core. Use when adding database access for an entity.
---

# Create a repository

## Before you start

- Read `Repository/UserRepository.cs` (public, registered) and `Repository/ProductRepository.cs` (filtering and paging).
- Read `.claude/rules/database.md`.
- The entity must already exist in `Entities/` (namespace `Repository.Models`). If the table is new, it has to be scaffolded first; ask the user.

## Steps

1. Create `Repository/IXRepository.cs` with a `public interface IXRepository` in namespace `Repository`. Methods return `Task<X>` or `Task<List<X>>`.
2. Create `Repository/XRepository.cs` with a `public class XRepository : IXRepository`, and inject `MyDataBaseContext` into `private readonly MyDataBaseContext _db`.
3. Implement each method with the async EF Core APIs:
   - Read by id: `await _db.Xs.FindAsync(id)`. Use `FirstOrDefaultAsync` with `Include(...)` when the mapping needs navigation properties.
   - List: `await _db.Xs.Include(...).ToListAsync()`.
   - Insert: `await _db.Xs.AddAsync(x); await _db.SaveChangesAsync(); return x;`
   - Update: load with `FindAsync`. If it's `null`, return `null`. Otherwise call `_db.Entry(existing).CurrentValues.SetValues(x)` and `SaveChangesAsync`.
   - Filter and page: build an `IQueryable` with nullable filter parameters, count the filtered query, then `Skip((position - 1) * pageSize).Take(pageSize)`.
4. Register it in `myapi/Program.cs`, e.g. `builder.Services.AddTransient<IXRepository, XRepository>();`.
5. Run `dotnet build myapi.sln`.

## Checklist

- The class is `public` and declares `: IXRepository`.
- No `Microsoft.AspNetCore.Mvc`, no DTOs, no `Console.WriteLine`.
- Every navigation property that a mapping reads is included.
- Code never reads a property of a possibly-null query result without checking it first.
