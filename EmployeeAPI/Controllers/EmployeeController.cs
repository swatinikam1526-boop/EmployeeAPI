using EmployeeAPI.Model;
using EmployeeAPI.Model.EmployeeAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }
        //Get All Employess
        [HttpGet]
        public async Task<IActionResult> GetEmployee()
        {

            var employee = await _context.EmployeeDetails.ToListAsync();
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> InsertEmployee(Employee employee)
        {

            var parameters = new[]
            {
                new SqlParameter("@EmpName", employee.EmpName),
                new SqlParameter("@Salary", employee.Salary),
                new SqlParameter("@Department", employee.Department)

            };

            await _context.Database.ExecuteSqlRawAsync("EXEC Sp_EmpInsert @EmpName, @Salary, @Department", parameters);
            return Ok("Employee Inserted Successfully");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(Employee employee)
        {
            var parameters = new[]
            {
          new SqlParameter("@EmpId", employee.EmpId),
          new SqlParameter("@EmpName", employee.EmpName),
          new SqlParameter("@Salary", employee.Salary),
           new SqlParameter("@Department", employee.Department)

         };
            // emplyee
            await _context.Database.ExecuteSqlRawAsync("EXEC Sp_UpdateEmployee @EmpId,@EmpName, @Salary, @Department", parameters);
            return Ok("Updated Successfully");



        }
    }
}
