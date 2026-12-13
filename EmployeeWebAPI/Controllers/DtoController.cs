using EmployeeWebAPI.DTOs;                  // Input and output DTO records
using EmployeeWebAPI.Filters;               // Custom [ValidatePositiveId] action filter
using EmployeeWebAPI.Models;                // Internal Employee model
using EmployeeWebAPI.Services;              // IEmployeeService interface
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
public class DtoController(IEmployeeService service) : ControllerBase
{
    // Helper mapping method converting internal Employee --> outward-facing EmployeeResponseDto
    private static EmployeeDto.EmployeeResponseDto ToResponse(Employee e) =>
        new(e.Id, e.Name, e.Department);


    // Matches GET /api/dto
    [HttpGet]
    // Built-in Action Filter: Adds Cache-Control header telling clients/proxies they may cache the response for 60 seconds
    [ResponseCache(Duration = 60)]
    public ActionResult<List<EmployeeDto.EmployeeResponseDto>> GetAllDto()
    {
        // Projects each internal Employee into EmployeeResponseDto so Salary is stripped out
        var result = service.GetAll().Select(ToResponse).ToList();

        // Returns HTTP 200 OK with the safe DTO list
        return Ok(result);
    }

    // Matches GET /api/dto/{id} only when {id} parses as an int
    [HttpGet("{id:int}")]
    // Runs Custom Action Filter before the method body to reject id <= 0 with HTTP 400
    [ValidatePositiveId]
    public ActionResult<EmployeeDto.EmployeeResponseDto> GetByIdDto([FromRoute] int id)
    {
        // Looks up the internal Employee record via the service
        var emp = service.GetById(id);

        // Returns HTTP 404 Not Found if no matching employee exists
        if (emp is null) return NotFound();
        // Else maps to EmployeeResponseDto and returns HTTP 200 OK
        return Ok(ToResponse(emp));
    }

    // Matches GET /api/dto/search?department=Software
    [HttpGet("search")]
    public ActionResult<List<EmployeeDto.EmployeeResponseDto>> SearchByDto([FromQuery] string department)
    {
        // Filters by department and converts every match to EmployeeResponseDto
        var result = service.GetByDepartment(department).Select(ToResponse).ToList();

        return Ok(result);
    }

    // Matches POST /api/dto
    [HttpPost]
    [ValidatePositiveId]
    public ActionResult<EmployeeDto.EmployeeResponseDto> CreateDto([FromBody] EmployeeDto.CreateEmployeeDto dto)
    {
        // Manually copies only allowed DTO properties onto a new Employee (blocks over-posting of ID for POST request)
        var entity = new Employee
        {
            Name = dto.Name,
            Department = dto.Department,
            Salary = (int)dto.Salary,
        };

        // Saves the entity and assigns the next sequential ID inside EmployeeService
        var created = service.AddEmployee(entity);

        // Returns HTTP 201 Created, Location header pointing to GetById, and safe DTO body
        return CreatedAtAction(nameof(GetByIdDto), new { id = created.Id }, ToResponse(created));
    }

    // Matches PUT /api/dto/{id}
    [HttpPut("{id:int}")]
    [ValidatePositiveId]
    public IActionResult PutDto([FromRoute] int id, [FromBody] EmployeeDto.ReplaceEmployeeDto dto)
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
        return service.UpdateEmployeeReplace(id, replaced) ? NoContent() : NotFound();
    }

    // Matches PATCH /api/dto/{id}/salary
    [HttpPatch("{id:int}/salary")]
    [ValidatePositiveId]
    public IActionResult PatchSalDto([FromRoute] int id, [FromBody] EmployeeDto.PatchSalaryDto dto)
    {
        // Updates/patches only Salary while leaving Name and Department unchanged
        return service.PatchSalary(id, (int)dto.Salary) ? NoContent() : NotFound();
    }

    // Matches DELETE /api/dto/{id}
    [HttpDelete("{id:int}")]
    [ValidatePositiveId]
    // Restricts deletion to JWT tokens containing ClaimTypes.Role == "Admin" (otherwise 403 Forbidden)
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteDto([FromRoute] int id)
    {
        // Returns HTTP 204 No Content when deleted, or HTTP 404 Not Found when missing
        return service.DeleteEmployee(id) ? NoContent() : NotFound();
    }
}
