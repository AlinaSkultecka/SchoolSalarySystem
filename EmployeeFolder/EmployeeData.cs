using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem.EmployeeFolder
{
    public class EmployeeData
    {
        public List<Employee> EmployeesList { get; private set; } = new List<Employee>();
        public EmployeeData()
        {
            EmployeesList.Add(new Employee("19890512-1001", "Alice", "Johnson", 3200m, new DateTime(2020, 9, 1), EmployeePosition.Teacher));
            EmployeesList.Add(new Employee("19811206-5698", "Bob", "Smith", 2200m, new DateTime(2018, 6, 15), EmployeePosition.Janitor));
            EmployeesList.Add(new Employee("19990519-0256", "Carol", "Brown", 4100m, new DateTime(2021, 1, 5), EmployeePosition.Administrator));
            EmployeesList.Add(new Employee("19751230-3345", "David", "Davis", 3500m, new DateTime(2015, 3, 20), EmployeePosition.Counselor));
            EmployeesList.Add(new Employee("19870722-7789", "Eva", "Miller", 3000m, new DateTime(2019, 11, 10), EmployeePosition.Librarian));
        }

        public void AddWorker(Employee employee)
        {
            EmployeesList.Add(employee);
        }

        public void GetInfoEmployees()
        {
            foreach (var employee in EmployeesList)
            {
                Console.WriteLine(
                    $"{employee.Name} {employee.Surname} | " +
                    $"Position: {employee.Position} | " +
                    $"Experience: {employee.ExperienceLevel} | " +
                    $"Salary: {employee.BaseSalary:C} | " +
                    $"Hired: {employee.HireDate:yyyy-MM-dd}");
            }
        }

        
    }
}
