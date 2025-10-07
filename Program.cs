using SchoolSalarySystem.EmployeeFolder;
using System.Runtime.CompilerServices;

namespace SchoolSalarySystem
{
    internal class Program
    {
        // Keep one shared instance of EmployeeData
        private static EmployeeData employeeData = new EmployeeData();

        public static void Main(string[] args)
        {
            while (true)
            {
                DisplayStartMenu();
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        break;
                    case "3":
                        break;
                    case "4":
                        Console.Write("Enter employee name: ");
                        string name = Console.ReadLine() ?? "";
                        ProgramHelper.FindEmployee(employeeData, name);
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        break;
                    case "5":
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
        }

        private static void DisplayStartMenu()
        {
            Console.Clear();
            Console.WriteLine("School Salary System");
            Console.WriteLine("--------------------");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. List All Employees");
            Console.WriteLine("3. Pay salaries");
            Console.WriteLine("4. Find Employee by Name");
            Console.WriteLine("5. Remove Employee");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        private static void AddEmployee()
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

            var newEmployee = new Employee(personalNumber, name, surname, baseSalary, hireDate);
            employeeData.AddWorker(newEmployee);

            Console.WriteLine($"\nEmployee {name} {surname} added successfully!");
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }
    }
}
