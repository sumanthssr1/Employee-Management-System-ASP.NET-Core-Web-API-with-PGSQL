using EmployeeManagementwithPGS.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeeManagementwithPGS.DBContext
{
    public class PgDBContext : DbContext
    {
        public PgDBContext(DbContextOptions<PgDBContext> options) : base(options)
        {
        }


        public DbSet<Users> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Department> Departments { get; set; }
      
//Role = 0 → Admin

//Role = 1 → HR

//Status = 0 → Active

//Status = 1 → Inactive
    }
}
