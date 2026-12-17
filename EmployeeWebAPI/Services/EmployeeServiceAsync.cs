using EmployeeWebAPI.Models;

namespace EmployeeWebAPI.Services;

//---------------------Phase8: Async Programming-----------------------

public class EmployeeServiceAsync : IEmployeeServiceAsync
{
    private static readonly List<Employee> _employees = new List<Employee>()
    {
        new Employee { Id = 101, Name = "Rolex", Department = "HR", Salary = 200000 },
        new Employee { Id = 102, Name = "SHIVANI", Department = "Software", Salary = 300000 }
    };

    public async Task<List<Employee>> GetAllAsync(CancellationToken ct = default)
    {
        // Task.Delay() simulates non-blocking database I/O and honors CancellationToken
        await Task.Delay(1000, ct);
        return _employees;
    }

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(1000, ct);
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public async Task<List<Employee>> GetByDepartmentAsync(string department, CancellationToken ct = default)
    {
        await Task.Delay(1000, ct);
        return _employees
            .Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<Employee> AddEmployeeAsync(Employee addEmp, CancellationToken ct = default)
    {
        await Task.Delay(1000, ct);

        addEmp.Id = _employees.Count > 0 ? _employees.Max(x => x.Id) + 1 : 1;

        _employees.Add(addEmp);
        return addEmp;
    }

    public async Task<bool> ReplaceEmployeeAsync(int id, Employee updateEmp, CancellationToken ct = default)
    {
        await Task.Delay(1000, ct);

        var existing = await GetByIdAsync(id);
        if (existing == null) return false;

        existing.Name = updateEmp.Name;
        existing.Department = updateEmp.Department;
        existing.Salary = updateEmp.Salary;

        return true;
    }

    public async Task<bool> PatchSalaryAsync(int id, int newSalary, CancellationToken ct = default)
    {
        await Task.Delay(1000, ct);

        var existing = await GetByIdAsync(id);
        if (existing == null) return false;

        existing.Salary = newSalary;

        return true;
    }

    public async Task<bool> DeleteEmployeeAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(1000, ct);

        //if you used var emp = GetByIdAsync(id, ct).Result; then it will block the thread and will not honor the cancellation token. Deadlock can occur if the calling thread is blocked waiting for the result of an async operation that is also waiting for the calling thread to be free.
        var emp = await GetByIdAsync(id, ct);

        if (emp == null) return false;

        _employees.Remove(emp);
        return true;
    }
}
