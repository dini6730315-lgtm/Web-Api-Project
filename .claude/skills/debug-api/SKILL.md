---
name: debug-api
description: Diagnose failing API requests in this project (500 errors, DI resolution errors, 400/404/415 responses, empty or wrong JSON, mapping exceptions, database errors). Use when an endpoint misbehaves or the app won't start.
---

# Debug an API issue

## 1. Reproduce and collect evidence

- Run `dotnet run --project myapi` and watch the console output.
- Reproduce the request with Swagger (`/swagger`), the front end, or `curl`. Note the status code and the response body.
- Check the NLog file at `c:\temp\logger-<date>.json`, and `c:\temp\internal-nlog-AspNetCore.txt` if logging itself fails.
- Check `CLAUDE.md` → "Known issues". Many symptoms are already documented there.

## 2. Match the symptom to likely causes

| Symptom | Check |
|---|---|
| `Unable to resolve service for type ...` | Is the service or repository registered in `Program.cs`? Is the class `public`? Does it implement the interface? Does the controller inject `ILogger<T>` and not `ILogger`? |
| 415 Unsupported Media Type | The `Content-Type` header must be exactly `application/json` (check `wwwroot/*.js`). A GET action that binds a complex type from the body causes this too. |
| 400 with validation errors | DataAnnotations on the request DTO; JSON property names compared with the record parameter names. |
| 404 | The route is `api/[controller]` with the class name minus `Controller`. Check the HTTP verb and route template. |
| `{}` or missing fields in the response | Is a tuple being returned? Is the property missing from the response DTO? Is a navigation property not `Include`d? |
| AutoMapper exception | Is the map missing from `Services/Mapper.cs`? Do the names or types match (e.g. `OrderSum` vs `TotalSum`, `DateOnly` vs `DateTime`)? Is a positional record constructor parameter unresolved? |
| `NullReferenceException` | A database lookup returned `null` and was used without a check. |
| `SqlException` / connection failure | Which connection string name is used in `Program.cs` (`Home` or `Scool`)? Is the server reachable from this machine? |
| Wrong filter or paging results | `ProductRepository`: optional filters must be nullable; `position` is the 1-based page number and `skip` is the page size. |

## 3. Report

- State the root cause with `file:line` and the evidence (log line, exception, response).
- Propose the smallest fix. If the cause is a documented known issue, say so, and fix it only if the user approves; fixes are a separate step.
- Don't change connection strings, credentials or `nlog.config` while debugging.
