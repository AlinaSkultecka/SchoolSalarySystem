using SchoolSalarySystem.EmployeeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public class ProgramHelper
    {
        public static void SalaryIncrease(Employee employee)
        {
            if (employee.ExperienceLevel == EmployeeExperienceLevel.Senior)
            {
                employee.IncreaseSalary(10); // +10%
            }
        }

        public static void FindEmployee(EmployeeData employeeData, string name)
        {
            var employee = employeeData.EmployeesList
                .FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (employee != null)
            {
                Console.WriteLine($"\nEmployee found:");
                Console.WriteLine($"Name: {employee.Name} {employee.Surname}");
                Console.WriteLine($"Experience: {employee.ExperienceLevel}");
                Console.WriteLine($"Salary: ${employee.BaseSalary}");
                Console.WriteLine($"Hire Date: {employee.HireDate:yyyy-MM-dd}");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }
    }
}
