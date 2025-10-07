using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.AbstractClassFolder
{
    public class Administrator : EmployeeBase
    {
        public int NumberOfDepartmentsManaged { get; set; }
        
        public Administrator(string personalNumber, string name, decimal baseSalary, int numberOfDepartmentsManaged)
            : base(personalNumber, name, baseSalary)
        {
            NumberOfDepartmentsManaged = numberOfDepartmentsManaged;
        }
        
        public override decimal CalculateSalary()
        {
            // Example rule: base salary + $300 per department managed
            decimal bonus = NumberOfDepartmentsManaged * 300;
            return BaseSalary + bonus;
        }
    }
}
