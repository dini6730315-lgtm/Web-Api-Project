---
name: new-controller
description: Create a new API controller, or add endpoints to one, in myapi/Controllers using this project's request DTO → service → response DTO flow. Use when adding a controller or an endpoint.
---

# Create a controller

## Before you start

- Read `myapi/Controllers/OrderController.cs`; it is the closest to the target pattern. Also read the entity's service interface.
- If the service or repository doesn't exist yet, use the `new-repository` and `new-service` skills first.
- If it isn't clear whether the controller name should be singular or plural, ask the user.

## Steps

1. **DTOs** in `DTOs/XDTO.cs`, namespace `DTOs`, as positional records:
   - `XRequestDTO`: input, with DataAnnotations (`[Required]`, `[EmailAddress]`) where needed.
   - `XResponseDTO`: output, without `Password` or other internal fields.
2. **Maps** in `Services/Mapper.cs`: add `CreateMap<XRequestDTO, X>()` and `CreateMap<X, XResponseDTO>()`. Use `ForCtorParam` for flattened or renamed properties.
3. **Controller** in `myapi/Controllers/XController.cs`, based on the template below.
4. **DI**: check that the service and repository are registered in `myapi/Program.cs`.
5. **Verify**: run `dotnet build myapi.sln`, then start the app and call the endpoint from Swagger.

## Template

```csharp
using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

namespace myapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XController : ControllerBase
    {
        private readonly IXService _xService;
        private readonly IMapper _mapper;
        private readonly ILogger<XController> _logger;

        public XController(IXService xService, IMapper mapper, ILogger<XController> logger)
        {
            _xService = xService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<XResponseDTO>> GetById(int id)
        {
            X x = await _xService.GetById(id);
            if (x == null)
                return NotFound();
            return Ok(_mapper.Map<X, XResponseDTO>(x));
        }

        [HttpPost]
        public async Task<ActionResult<XResponseDTO>> Post([FromBody] XRequestDTO xRequestDTO)
        {
            X x = _mapper.Map<XRequestDTO, X>(xRequestDTO);
            x = await _xService.Post(x);
            if (x == null)
                return BadRequest();
            XResponseDTO response = _mapper.Map<X, XResponseDTO>(x);
            _logger.LogInformation("Added X {Id}", x.Id);
            return CreatedAtAction(nameof(GetById), new { id = x.Id }, response);
        }
    }
}
```

## Checklist

- No entity types as action parameters or return values, and no tuples.
- Ids come from the route, never from `[FromBody]` on a GET.
- `CreatedAtAction` names an action that takes `id`.
- The controller injects `ILogger<XController>`.
- Every action is async, with no `.Result`.
