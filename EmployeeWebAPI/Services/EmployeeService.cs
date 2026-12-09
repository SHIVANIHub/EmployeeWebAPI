using EmployeeWebAPI.Models;

namespace EmployeeWebAPI.Services
{
    //Step2.1: Implement the Interface
    public class EmployeeService : IEmployeeService
    {
        private static readonly List<Employee> _employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Rolex", Department = "HR", Salary = 90000 },
            new Employee { Id = 102, Name = "SHIVANI", Department = "Software", Salary = 128000 }
        };    


        //-------------------Phase1----------------------
        public List<Employee> GetAll()
        {
            return _employees;
        }

        public Employee? GetById(int id)
        {
            foreach (var employee in _employees) 
            { 
                if(employee.Id == id)
                    return employee;
            }

            return null;
        }

        public Employee AddEmployee(Employee addEmp)
        {
            addEmp.Id = _employees.Count > 0 
                ? _employees.Max(x => x.Id) + 1 
                : 1;

            _employees.Add(addEmp);
            return addEmp;
        }

        //--------------------------------------------------

        //-----------------Phase2-----------------
        public List<Employee> GetByDepartment(string department)
        {
            List<Employee> list = new List<Employee>();

            foreach(var employee in _employees)
            {
                if (employee.Department == department)
                    list.Add(employee);
            }

            return list;
        }

        //Using LINQ
        //public List<Employee> GetByDepartment(string department) =>
        //                          _employees.Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase)).ToList();


        public bool DeleteEmployee(int id)
        {
            var emp = GetById(id);

            if (emp == null) return false;

            _employees.Remove(emp);

            return true;
        }

        //-------------------------------------------------------------------------------------------------


        //-----------------------Phase3-----------------------------------------
        // PUT: Full replacement of all fields
        public bool UpdateEmployeeReplace(int id, Employee updateEmp)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Name = updateEmp.Name;
            existing.Department = updateEmp.Department;
            existing.Salary = updateEmp.Salary;

            return true;
        }

        // PATCH: Partial update (changes ONLY Salary, leaves Name & Department untouched!)
        public bool PatchSalary(int id, int newSalary)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Salary = newSalary;

            return true;
        }

    }
}
