using SchoolSalarySystem.AbstractClassFolder;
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
        public List<EmployeeBase> employeeBases = new List<EmployeeBase>();

        public EmployeeData()
        {
            // Generic Employees
            var e1 = new Employee("19890512-1001", "Alice", "Johnson", 3200m, new DateTime(2020, 9, 1));
            var e2 = new Employee("19811206-5698", "Bob", "Smith", 2200m, new DateTime(2018, 6, 15));

            // Teachers (with surname + hire date)
            var t1 = new Teacher("19990519-0256", "Carol", "Brown", 4100m, new DateTime(2021, 1, 5), "Math", 10);
            var t2 = new Teacher("19751230-3345", "David", "Davis", 3500m, new DateTime(2015, 3, 20), "Science", 8);

            // Administrator 
            var a1 = new Administrator("19870722-7789", "Eva", "Miller", 3000m, new DateTime(2019, 11, 10), 4);

            // Course Administrator
            var c1 = new CourseAdministrator("19920315-4455", "Frank", "Wilson", 3300m, new DateTime(2022, 2, 12), 3);

            // Add them to lists
            EmployeesList.AddRange(new[] { e1, e2 });
            employeeBases.AddRange(new EmployeeBase[] { e1, e2, t1, t2, a1, c1 });
        }

        public void AddWorker(Employee employee)
        {
            EmployeesList.Add(employee);
            employeeBases.Add(employee);
        }

        public void GetInfoEmployees()
        {
            Console.WriteLine("\n--- Employee List ---");
            Console.WriteLine("Name".PadRight(12) + " | Position".PadRight(15) + " | Salary".PadRight(12) + " | Extra Info");
            Console.WriteLine(new string('-', 60));

            foreach (var employee in employeeBases)
            {
                string extra = "";

                // Display role-specific details
                if (employee is Teacher teacher)
                {
                    extra = $"Subject: {teacher.Subject}, Classes/Week: {teacher.NumberOfClassesPerWeek}";
                }
                else if (employee is Administrator admin)
                {
                    extra = $"Number of departments managed: {admin.NumberOfDepartmentsManaged}";
                }
                else if (employee is CourseAdministrator courseAdmin)
                {
                    extra = $"Number of departments managed: {courseAdmin.NumberOfCoursesManaged}";
                }

                Console.WriteLine($"{employee.Name,-12} | {employee.Position,-15} | {employee.CalculateSalary(),10:C} | {extra}");
            }
        }
    }
}
