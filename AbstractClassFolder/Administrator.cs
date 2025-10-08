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
        
        public Administrator(string personalNumber, string name, string surname, decimal baseSalary, DateTime hireDate, int numberOfDepartmentsManaged)
            : base(personalNumber, name, surname, baseSalary, hireDate)
        {
            NumberOfDepartmentsManaged = numberOfDepartmentsManaged;
            Position = "Administrator";
        }
        
        public override decimal CalculateSalary()
        {
            // Example rule: base salary + $300 per department managed
            decimal bonus = NumberOfDepartmentsManaged * 300;
            return BaseSalary + bonus;
        }
    }
}
