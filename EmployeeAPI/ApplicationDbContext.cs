
using EmployeeAPI.Model;
using EmployeeAPI.Model.EmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options) { }
       
      public DbSet<Employee> EmployeeDetails { get; set; }
    }
}
