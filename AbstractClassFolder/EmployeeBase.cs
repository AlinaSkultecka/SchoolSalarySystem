using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.AbstractClassFolder
{
    public abstract class EmployeeBase
    {
        // Shared properties
        public string PersonalNumber { get; private set; }
        public string Name { get; private set; }
        public decimal BaseSalary { get; private set; }

        // Constructor
        public EmployeeBase(string personalNumber, string name, decimal baseSalary)
        {
            PersonalNumber = personalNumber;
            Name = name;
            BaseSalary = baseSalary;
        }

        // Abstract method - must be implemented by derived classes
        public abstract decimal CalculateSalary();
    }
}
