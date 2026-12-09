namespace EmployeeWebAPI.Models
{
    //Step1: Create Employee Data Model
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Salary { get; set; }
    }
}
