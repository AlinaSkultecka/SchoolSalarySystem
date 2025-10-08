using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.EmployeeFolder
{
    public enum EmployeeExperienceLevel
    {
        Junior,
        MidLevel,
        Senior
    }
    public class Employee : AbstractClassFolder.EmployeeBase
    {
        public string PersonalNumber { get; private set; }
        public string Name { get; private set; }
        public string Surname { get; private set; }
        public decimal BaseSalary { get; private set; }
        public DateTime HireDate { get; private set; }
        public EmployeeExperienceLevel ExperienceLevel
        {
            get
            {
                var yearsOfService = (DateTime.Now - HireDate).TotalDays / 365.25;
                if (yearsOfService < 2)
                    return EmployeeExperienceLevel.Junior;
                else if (yearsOfService < 5)
                    return EmployeeExperienceLevel.MidLevel;
                else
                    return EmployeeExperienceLevel.Senior;
            }
        }


        // Constructor
        public Employee (string personalNumber, string name, string surname, decimal baseSalary, DateTime hireDate) : base(personalNumber, name, baseSalary)
        {       
            PersonalNumber = personalNumber;
            Name = name;
            Surname = surname;
            BaseSalary = baseSalary;
            HireDate = hireDate;
            Position = "Generic Employee";
        }

        // Basic salary calculation (no special bonuses)
        public override decimal CalculateSalary()
        {
            // Generic employees just receive their base salary
            return BaseSalary;
        }

        public void IncreaseSalary(decimal percent)
        {
            if (percent < 0)
                throw new ArgumentException("Percent increase cannot be negative.");
            BaseSalary += BaseSalary * percent / 100;
        }

        
    }
}
