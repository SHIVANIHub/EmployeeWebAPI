using EmployeeWebAPI.Models;

namespace EmployeeWebAPI.Services
{
    //---------------------Phase8: Async Programming-----------------------
    public interface IEmployeeServiceAsync
    {
        Task<List<Employee>> GetAllAsync(CancellationToken ct = default);

        Task<Employee?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<List<Employee>> GetByDepartmentAsync(string department, CancellationToken ct = default);

        Task<Employee> AddEmployeeAsync(Employee addEmp, CancellationToken ct = default);

        Task<bool> ReplaceEmployeeAsync(int id, Employee updateEmp, CancellationToken ct = default);

        Task<bool> PatchSalaryAsync(int id, int newSalary, CancellationToken ct = default);

        Task<bool> DeleteEmployeeAsync(int id, CancellationToken ct = default);
    }
}
