using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.AbstractClassFolder
{
    public class Teacher : EmployeeBase
    {
        public string Subject { get; set; }
        public int NumberOfClassesPerWeek { get; set; }

        public Teacher(string personalNumber, string name, decimal baseSalary, string subject, int numberOfClassesPerWeek)
            : base(personalNumber, name, baseSalary)
        {
            Subject = subject;
            NumberOfClassesPerWeek = numberOfClassesPerWeek;
        }
        
        public override decimal CalculateSalary()
        {
            // Example rule: base salary + $100 per class per week
            decimal bonus = NumberOfClassesPerWeek * 100;
            return BaseSalary + bonus;
        }
    }
}
