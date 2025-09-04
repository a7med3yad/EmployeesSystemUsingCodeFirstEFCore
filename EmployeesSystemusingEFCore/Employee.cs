using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystemusingEFCore
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Job { get; set; }
        [Required]
        [Column(TypeName ="decimal(10,2)")]
        public decimal Salary { get; set; }
        public bool isDeleted { get; set; }
        public byte[]? Photo { get; set; }
    }
}
