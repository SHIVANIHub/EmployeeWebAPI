using System.ComponentModel.DataAnnotations;

namespace EmployeeWebAPI.DTOs;

//---------------Phase7: Data Transfer Objects (DTOs)----------------------

public class EmployeeDto
{
    //Input DTO for POST /api/dto  (no ID property, so clients cannot inject their own ID)
    public record CreateEmployeeDto(
        [Required(ErrorMessage = "Name is required")]
        [StringLength(60, MinimumLength = 2)]
        string Name,

        [Required(ErrorMessage = "Department is required")]
        [StringLength(40, MinimumLength = 2)]
        string Department,

        [Range(10000, 10000000, ErrorMessage = "Salary must be between the range 10000 and 10000000")]
        decimal Salary
    );

    //Input DTO for PUT /api/dto/{id}   (ID comes from URL route, never truster from JSON body)
    public record ReplaceEmployeeDto(
        [Required]
        [StringLength(60, MinimumLength = 2)]
        string Name,

        [Required]
        [StringLength(40, MinimumLength = 2)]
        string Department,

        [Range(10000, 10000000)]
        decimal Salary
    );

    //Input DTO for PATCH /api/dto/{id}/salary
    public record PatchSalaryDto(
        [Range(10000, 10000000, ErrorMessage = "Salary must be between the range 10000 and 10000000")]
        decimal Salary
    );

    //Output DTO returned to callers for GET / POST / PATCH / PUT (Salary is intentionally ommitted so it never gets leaked!)
    public record EmployeeResponseDto(int id, string Name, string Department);
}
