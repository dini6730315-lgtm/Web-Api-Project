---
name: review-code
description: Review changed or specified C# code in this project against its architecture, coding, database and security rules. Use when the user asks for a code review of a change, a file or a feature.
---

# Review code

## Scope

- If the user named files, review those.
- Otherwise run `git diff` (plus `git diff --staged`) and review the change.
- Report findings only. Don't edit code unless the user asks for fixes.

## Checklist

**Correctness**
- The build passes (`dotnet build myapi.sln`).
- Null results are checked before use, for example after `FirstOrDefaultAsync` or `FindAsync`.
- Every async call is awaited. No `.Result`, `.Wait()` or `async void`.
- Filters on non-nullable value types aren't compared with `null`.
- Every DTO ↔ entity map has matching names and types, or configures them (`ForCtorParam`, `MapFrom`). The required navigation properties are `Include`d.

**Architecture** (`.claude/rules/architecture.md`)
- Controllers use DTOs only, call services only, and never touch the `DbContext`.
- Services and repositories don't use `Microsoft.AspNetCore.Mvc` or DTOs.
- New classes are `public`, implement their interface, and are registered in `Program.cs`.
- Controllers inject `ILogger<T>`. No tuples are returned. Route ids aren't bound from the body. `CreatedAtAction` points to a valid action.
- New maps are added to `Services/Mapper.cs` only.

**Conventions** (`.claude/rules/coding-standards.md`)
- DTOs are named `XRequestDTO`/`XResponseDTO`, and methods follow the existing interface style.
- New fields are `private readonly _camelCase`, and existing fields weren't renamed without a reason.
- No unused usings, no template comments, no `Console.WriteLine`.

**Database** (`.claude/rules/database.md`)
- Scaffolded files weren't hand-edited, and no migrations were added.

**Security** (`.claude/rules/security.md`)
- No secrets or user data were added to files.
- No passwords appear in responses or logs.

## Output

1. Findings, most severe first. For each one: `file:line`, the problem, the concrete failure scenario, and a suggested fix.
2. A separate list for problems that are already in "Known issues" in `CLAUDE.md` and that the change touches, so it's clear which are pre-existing and which are new.
3. If there's nothing to report, say so plainly.
