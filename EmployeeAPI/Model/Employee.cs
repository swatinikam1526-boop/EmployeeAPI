using System.ComponentModel.DataAnnotations;

namespace EmployeeAPI.Model
{
    namespace EmployeeAPI.Models
    {
        public class Employee
        {
            [Key]
            public int EmpId { get; set; }

            public string? EmpName { get; set; }

            public decimal Salary { get; set; }

            public string? Department { get; set; }
        }
    }
}
