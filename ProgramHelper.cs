using SchoolSalarySystem.AbstractClassFolder;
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
        // Shared instance of EmployeeData (accessible by all helper methods)
        private static EmployeeData employeeData = new EmployeeData();
        
        public static void SalaryIncrease(Employee employee)
        {
            if (employee.ExperienceLevel == EmployeeExperienceLevel.Senior)
            {
                employee.IncreaseSalary(10); // +10%
            }
        }
        
        // Case 1: Add Employee
        public static void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("Add New Employee");
            Console.WriteLine("----------------");

            Console.Write("Personal Number: ");
            string personalNumber = Console.ReadLine() ?? "";

            Console.Write("Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Surname: ");
            string surname = Console.ReadLine() ?? "";

            Console.Write("Enter position: ");
            string position = Console.ReadLine() ?? "";

            Console.Write("Base Salary: ");
            decimal baseSalary;
            while (!decimal.TryParse(Console.ReadLine(), out baseSalary) || baseSalary <= 0)
            {
                Console.Write("Invalid input. Please enter a positive number for Base Salary: ");
            }

            Console.Write("Hire Date (yyyy-MM-dd): ");
            DateTime hireDate;
            while (!DateTime.TryParse(Console.ReadLine(), out hireDate) || hireDate > DateTime.Now)
            {
                Console.Write("Invalid input. Please enter a valid past date for Hire Date: ");
            }

            // Choose posotion
            Console.WriteLine("\nSelect Employee Role:");
            Console.WriteLine("1. Administrator");
            Console.WriteLine("2. Teacher");
            Console.WriteLine("3. CourseAdministrator");
            Console.WriteLine("4. Generic Employee");
            Console.Write("Choice: ");
            string roleChoice = Console.ReadLine() ?? "";

            EmployeeBase newEmployeeBase;

            switch (roleChoice)
            {
                case "1":
                    Console.Write("Number of departments managed: ");
                    int numberOfDepartmentsManaged;
                    while (!int.TryParse(Console.ReadLine(), out numberOfDepartmentsManaged) || numberOfDepartmentsManaged < 0)
                    {
                        Console.Write("Invalid number. Please enter again: ");
                    }

                    newEmployeeBase = new Administrator(personalNumber, name, baseSalary, numberOfDepartmentsManaged);
                    break; 

                case "2":
                    Console.Write("Subject: ");
                    string subject = Console.ReadLine() ?? "";

                    Console.Write("Number of classes per week: ");
                    int numberOfClasses;
                    while (!int.TryParse(Console.ReadLine(), out numberOfClasses) || numberOfClasses < 0)
                    {
                        Console.Write("Invalid number. Please enter again: ");
                    }

                    newEmployeeBase = new Teacher(personalNumber, name, baseSalary, subject, numberOfClasses);
                    break;

                case "3":
                    Console.Write("Number of departments managed: ");
                    int numberOfCoursesManaged;
                    while (!int.TryParse(Console.ReadLine(), out numberOfCoursesManaged) || numberOfCoursesManaged < 0)
                    {
                        Console.Write("Invalid number. Please enter again: ");
                    }

                    newEmployeeBase = new Administrator(personalNumber, name, baseSalary, numberOfCoursesManaged);
                    break;

                default:
                    newEmployeeBase = new Employee(personalNumber, name, surname, baseSalary, hireDate);
                    break;
            }

            // Store in both lists
            employeeData.employeeBases.Add(newEmployeeBase);

            if (newEmployeeBase is Employee emp)
                employeeData.EmployeesList.Add(emp);

            Console.WriteLine($"\nEmployee {name} {surname} added successfully!");
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }

        // Case 2: List All Employees
        public static void ListAllEmployees(EmployeeData employeeData)
        {
            Console.Clear();
            Console.WriteLine("All Employees");
            Console.WriteLine("-------------");
            employeeData.GetInfoEmployees();
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }

        // Case 3: Pay Salaries



        // Case 4: Find Employee by Name
        public static void FindEmployee(EmployeeData employeeData, string name)
        {
            // Search across ALL employees (generic + role-based)
            var employee = employeeData.employeeBases
                .FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (employee != null)
            {
                Console.WriteLine("\nEmployee found:");
                Console.WriteLine("----------------------");
                Console.WriteLine($"Name: {employee.Name}");
                Console.WriteLine($"Position: {employee.Position}");
                Console.WriteLine($"Salary: {employee.CalculateSalary():C}");

                string extra = "";
                // Print role-specific details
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
                // If it’s a regular Employee
                if (employee is Employee emp)
                {
                    Console.WriteLine($"Experience: {emp.ExperienceLevel}");
                    Console.WriteLine($"Hire Date: {emp.HireDate:yyyy-MM-dd}");
                }
                Console.WriteLine("----------------------");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }

        // Case 5: Remove Employee
        public static void RemoveEmployee(EmployeeData employeeData, string personalNumber)
        {
            var employeeToRemove = employeeData.employeeBases
                .FirstOrDefault(e => e.PersonalNumber.Equals(personalNumber, StringComparison.OrdinalIgnoreCase));
            if (employeeToRemove != null)
            {
                employeeData.employeeBases.Remove(employeeToRemove);
                // Also remove from EmployeesList if it’s a generic Employee
                if (employeeToRemove is Employee emp)
                {
                    employeeData.EmployeesList.Remove(emp);
                }
                Console.WriteLine($"Employee with Personal Number {personalNumber} removed successfully.");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }
    }
}
