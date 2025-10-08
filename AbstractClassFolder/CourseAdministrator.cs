using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.AbstractClassFolder
{
    public class CourseAdministrator : EmployeeBase
    {
        public int NumberOfCoursesManaged { get; set; }
        
        public CourseAdministrator(string personalNumber, string name, string surname, decimal baseSalary, DateTime hireDate, int numberOfCoursesManaged)
            : base(personalNumber, name, surname, baseSalary, hireDate)
        {
            NumberOfCoursesManaged = numberOfCoursesManaged;
            Position = "CourseAdministrator";
        }
        
        public override decimal CalculateSalary()
        {
            // Example rule: base salary + $200 per course managed
            decimal bonus = NumberOfCoursesManaged * 200;
            return BaseSalary + bonus;
        }
    }
}
