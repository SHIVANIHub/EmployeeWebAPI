using EmployeeWebAPI.DTOs;                  // Input and output DTO records
using EmployeeWebAPI.Filters;               // Custom [ValidatePositiveId] action filter
using EmployeeWebAPI.Models;                // Internal Employee model
using EmployeeWebAPI.Services;              // IEmployeeService interface       //Phas8: Async
using Microsoft.AspNetCore.Authorization;   // [Authorize] attribute
using Microsoft.AspNetCore.Mvc;             // [ApiController], ControllerBase, ActionResult

namespace EmployeeWebAPI.Controllers;

//---------------Phase7: DTOs----------------------

// Base route becomes /api/dto
[Route("api/[controller]")]
// Enables automatic model validation (returns 400 ProblemDetails on invalid DTOs) and binding inference
[ApiController]
// Requires a valid JWT Bearer token on every endpoint in this controller
[Authorize]
// Primary constructor injects the scoped IEmployeeService registered in Program.cs
/*
 * Why DtoController Need Not Be Written in Program.cs ?
     * Program.cs already has builder.Services.AddControllers() and app.MapControllers()
     * At startup, ASP.NET Core automatically scans the project for every class inheriting from ControllerBase and maps its [Route] attributes, so /api/dto is discovered on its own.
     * IEmployeeService is also already registered with AddScoped<IEmployeeService, EmployeeService>(), so DI injects it into DtoController automatically.
 */

//---------------------Phase8: Async Programming (via dev/shivani/async branch, just adding async / await on existing Phase7)-----------------------

////public class DtoController(IEmployeeService service) : ControllerBase
public class DtoController(IEmployeeServiceAsync service) : ControllerBase    //Phas8: Async     // <-- 1. Inject IEmployeeServiceAsync instead of IEmployeeService
{
    // Helper mapping method converting internal Employee --> outward-facing EmployeeResponseDto
    private static EmployeeDto.EmployeeResponseDto ToResponse(Employee e) =>
        new(e.Id, e.Name, e.Department);


    // Matches GET /api/dto
    [HttpGet]
    // Built-in Action Filter: Adds Cache-Control header telling clients/proxies they may cache the response for 60 seconds
    [ResponseCache(Duration = 60)]
    ////public ActionResult<List<EmployeeDto.EmployeeResponseDto>> GetAllDto()
    public async Task<ActionResult<List<EmployeeDto.EmployeeResponseDto>>> GetAllDtoAsync(CancellationToken ct)     //Phas8: Async    // <-- 2. async Task + ct
    {
        // Projects each internal Employee into EmployeeResponseDto so Salary is stripped out
        var result = await service.GetAllAsync(ct);         //Phas8: Async      // <-- 3. await

        // Returns HTTP 200 OK with the safe DTO list
        return Ok(result.Select(ToResponse).ToList());
    }

    // Matches GET /api/dto/{id} only when {id} parses as an int
    [HttpGet("{id:int}")]
    // Runs Custom Action Filter before the method body to reject id <= 0 with HTTP 400
    [ValidatePositiveId]
    public async Task<ActionResult<EmployeeDto.EmployeeResponseDto>> GetByIdDtoAsync([FromRoute] int id, CancellationToken ct)
    {
        // Looks up the internal Employee record via the service
        var emp = await service.GetByIdAsync(id, ct);

        // Returns HTTP 404 Not Found if no matching employee exists
        if (emp is null) return NotFound();
        // Else maps to EmployeeResponseDto and returns HTTP 200 OK
        return Ok(ToResponse(emp));
    }

    // Matches GET /api/dto/search?department=Software
    [HttpGet("search")]
    public async Task<ActionResult<List<EmployeeDto.EmployeeResponseDto>>> SearchByDtoAsync([FromQuery] string department, CancellationToken ct)
    {
        // Filters by department and converts every match to EmployeeResponseDto
        var result = await service.GetByDepartmentAsync(department);

        return Ok(result.Select(ToResponse).ToList());
    }

    // Matches POST /api/dto
    [HttpPost]
    [ValidatePositiveId]
    public async Task<ActionResult<EmployeeDto.EmployeeResponseDto>> CreateDtoAsync([FromBody] EmployeeDto.CreateEmployeeDto dto, CancellationToken ct)
    {
        // Manually copies only allowed DTO properties onto a new Employee (blocks over-posting of ID for POST request)
        var entity = new Employee
        {
            Name = dto.Name,
            Department = dto.Department,
            Salary = (int)dto.Salary
        };

        // Saves the entity and assigns the next sequential ID inside EmployeeService
        var created = await service.AddEmployeeAsync(entity, ct);

        // Returns HTTP 201 Created, Location header pointing to GetById, and safe DTO body
        return CreatedAtAction("GetByIdDto", new { id = created.Id }, ToResponse(created));
        /* when used nameof(GetByIdDtoAsync) instead of "GetByIdDto":
         * CreatedAtAction(nameof(GetByIdDtoAsync), ...) failed to build the Location URL because ASP.NET Core strips the Async suffix from action names by default (GetByIdDtoAsync becomes "GetByIdDto"), so nameof(GetByIdDtoAsync) did not match any route,, which explains why Sunny was added(POST) to the list right before the response crashed with 500 Internal Server Error.
        //500 Internal Server Error: System.InvalidOperationException: No route matches the supplied values at Microsoft.AspNetCore.Mvc.CreatedAtActionResult.OnFormatting(ActionContext context)
        */
    }

    // Matches PUT /api/dto/{id}
    [HttpPut("{id:int}")]
    [ValidatePositiveId]
    public async Task<IActionResult> PutDtoAsync([FromRoute] int id, [FromBody] EmployeeDto.ReplaceEmployeeDto dto, CancellationToken ct)
    {
        // Builds an Employee using the route id so a tampered body cannot overwrite another record
        var replaced = new Employee
        {
            Id = id,
            Name = dto.Name,
            Department = dto.Department,
            Salary = (int)dto.Salary
        };

        // Returns HTTP 204 No Content on success, or HTTP 404 Not Found if ID does not exist
        return await service.ReplaceEmployeeAsync(id, replaced, ct) ? NoContent() : NotFound();
    }

    // Matches PATCH /api/dto/{id}/salary
    [HttpPatch("{id:int}/salary")]
    [ValidatePositiveId]
    public async Task<IActionResult> PatchSalDtoAsync([FromRoute] int id, [FromBody] EmployeeDto.PatchSalaryDto dto, CancellationToken ct)
    {
        // Updates/patches only Salary while leaving Name and Department unchanged
        return await service.PatchSalaryAsync(id, (int)dto.Salary, ct) ? NoContent() : NotFound();
    }

    // Matches DELETE /api/dto/{id}
    [HttpDelete("{id:int}")]
    [ValidatePositiveId]
    // Restricts deletion to JWT tokens containing ClaimTypes.Role == "Admin" (otherwise 403 Forbidden)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDtoAsync([FromRoute] int id, CancellationToken ct)
    {
        // Returns HTTP 204 No Content when deleted, or HTTP 404 Not Found when missing
        return await service.DeleteEmployeeAsync(id, ct) ? NoContent() : NotFound();
    }
}
