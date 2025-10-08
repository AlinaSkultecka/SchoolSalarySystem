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

        public Teacher(string personalNumber, string name, string surname, decimal baseSalary, DateTime hireDate, string subject, int numberOfClassesPerWeek)
            : base(personalNumber, name, surname, baseSalary, hireDate)
        {
            Subject = subject;
            NumberOfClassesPerWeek = numberOfClassesPerWeek;
            Position = "Teacher";
        }

        public override decimal CalculateSalary()
        {
            decimal bonus = NumberOfClassesPerWeek * 100;
            return BaseSalary + bonus;
        }
    }
}
