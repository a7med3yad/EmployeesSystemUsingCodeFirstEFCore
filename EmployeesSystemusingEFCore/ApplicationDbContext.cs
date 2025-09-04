using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystemusingEFCore
{
    public class ApplicationDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder option) =>
            option.UseSqlServer("Data Source=Memo;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Initial Catalog = CodeFirstDB");


        public DbSet<Employee> Employees { get; set; } 
    }
}
