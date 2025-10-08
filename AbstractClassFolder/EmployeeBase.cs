using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.AbstractClassFolder
{
    public abstract class EmployeeBase
    {
        public string PersonalNumber { get; private set; }
        public string Name { get; private set; }
        public string Surname { get; private set; }  
        public DateTime HireDate { get; private set; } 
        public decimal BaseSalary { get; private set; }
        public string Position { get; protected set; }

        public EmployeeBase(string personalNumber, string name, string surname, decimal baseSalary, DateTime hireDate)
        {
            PersonalNumber = personalNumber;
            Name = name;
            Surname = surname;
            BaseSalary = baseSalary;
            HireDate = hireDate;
            Position = "Generic Employee";
        }

        public abstract decimal CalculateSalary();
    }
}
