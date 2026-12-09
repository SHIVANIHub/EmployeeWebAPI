using EmployeeWebAPI.Models;

namespace EmployeeWebAPI.Services
{
    /*
     * Step2: Create IEmployeeService & EmployeeService (Business Logic):
        This layer holds all employee operations (using an in-memory list for now so we don't need SQL Server yet) and keeps our Controller completely clean.
    */
    public interface IEmployeeService
    {
        //Phase1 during initial test of these 3 methods: GetAll(), GetById(), AddEmployee()
        List<Employee> GetAll();

        Employee? GetById(int id);

        Employee AddEmployee(Employee addEmp);

        //Phase2: for Step5 & 6 i.e., Routing & ModelBinding (Adding Search & Delete)
        List<Employee> GetByDepartment(string department);

        bool DeleteEmployee(int id);

        //Phase3: PUT & PATCH
        //PUT replaces an entire employee record (requiring every field), whereas PATCH updates only the specific fields you send (leaving everything else untouched).
        bool UpdateEmployeeReplace(int id, Employee updatedEmployee);

        bool PatchSalary(int id, int newSalary);
    }
}
