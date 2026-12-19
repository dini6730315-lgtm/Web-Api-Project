# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

ASP.NET Core Web API on .NET 9. SQL Server through EF Core (database-first), AutoMapper, NLog. Solution: `myapi.sln`.

## Commands

- Build: `dotnet build myapi.sln`
- Run: `dotnet run --project myapi`. In Development, Swagger UI is at `/swagger` and the static front end is at `/Home.html` (ports are in `myapi/Properties/launchSettings.json`).
- Tests (xUnit + Moq, project `Tests/`): `dotnet test`. Run one test with `dotnet test --filter "FullyQualifiedName~UserServiceTests.Post_ValidUser_ReturnsSavedUser"`. See the `write-unit-tests` skill.
- `bin/` and `obj/` of the original five projects are committed to Git, so builds modify them. A hook restores them after `dotnet` commands. If they still show as modified, run `git checkout -- DTOs/bin DTOs/obj Entities/bin Entities/obj Repository/bin Repository/obj Services/bin Services/obj myapi/bin myapi/obj`, unless the user wants them committed.

`Program.cs` picks the connection string by name: `"Home"` (current) or `"Scool"`, both in `myapi/appsettings.json`. `"Scool"` is the real key name, not a typo; don't correct it.

## Database access (MCP server `sql`)

`tools/SqlMcp` is a small MCP server (not part of `myapi.sln`), registered in `.mcp.json`. It connects to `MyDataBase` with Windows authentication.
- Build it after changing it, and before first use: `dotnet build tools/SqlMcp -c Release`.
- `list_tables`, `describe_table`, `query`: read-only. Every query runs in a transaction that is always rolled back.
- `execute`: commits changes to the real database. Use it only when the user asked for a data or schema change, and state the exact statement first.

## Layers

```
myapi (Controllers) → Services → Repository → Entities
        └──────── DTOs ────────┘
```

| Project | Role |
|---|---|
| `myapi` | Controllers, `Program.cs` (DI and pipeline), NLog config, static front end in `wwwroot/` |
| `Services` | `IXService`/`XService` per entity; the one AutoMapper profile, `Services/Mapper.cs` |
| `Repository` | `MyDataBaseContext` (scaffolded) and `IXRepository`/`XRepository` per entity |
| `Entities` | Scaffolded entity classes in namespace **`Repository.Models`**, plus `Entities.Login` |
| `DTOs` | Request and response `record`s |

A request flows like this: the controller maps the request DTO to an entity, calls the service, maps the result to a response DTO and returns it.

## Rules and skills

Rules in `.claude/rules/` (some load only when matching files are involved):
- `architecture.md`: what each layer may do, project references, AutoMapper, API surface, DI registration.
- `coding-standards.md` (`*.cs`): naming, fields, async, logging, clean code, formatting.
- `database.md` (`Repository/`, `Entities/`): database-first workflow, scaffolded files, queries and writes.
- `security.md`: secrets, passwords, and the committed SMTP password issue.

Skills in `.claude/skills/`: `new-controller`, `new-service`, `new-repository`, `write-unit-tests`, `review-code`, `debug-api`.

## Claude Code setup

- `.claude/settings.json` holds the permissions (allowed, ask-first and blocked commands and files) and the hooks.
- Hooks (`.claude/hooks/hooks.js`, requires Node.js):
  - Block shell access to secret files, block destructive Git and file commands, and block commits that contain secrets.
  - Ask before editing `myapi/Program.cs`.
  - Build-check edited C# files in the background.
  - Restore bin/obj after `dotnet` commands.
  - Log MCP `execute` statements to `.claude/logs/sql-audit.log`.
  - Run `dotnet test` at the end of a turn when C# files changed.

## Working agreements

- Fixing the known issues below is a separate step the user starts explicitly. Don't fix them in passing during other work; mention them instead.
- Don't change existing source files, project files, NuGet packages, database configuration or Git history beyond what the task needs.
- Keep existing names. Don't rename fields, methods, DTOs or controllers only for style.
- `myapi/Program.cs` is Windows-1255 encoded (it has Hebrew comments). Change it only with byte-level ASCII replacements, never by rewriting the file.

## Known issues (documented, not yet fixed)

1. Security: see `.claude/rules/security.md`. The SMTP password is committed in `myapi/nlog.config`, passwords are stored and compared as plain text (hashing needs a wider `password` column than `nvarchar(50)`), and `Repository/file.txt` and `myapi/file.txt` contain user data.
2. AutoMapper 12.0.0 has known high-severity vulnerabilities (NU1903 build warnings). Newer AutoMapper versions changed their license terms, so upgrading is the user's decision.
3. Committed `bin/`/`obj/` folders (see Commands).
4. `User.Password` carries a hand-added `[StringLength]` in a scaffolded file; re-scaffolding removes it.
