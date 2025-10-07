using SchoolSalarySystem.EmployeeFolder;
using System.Runtime.CompilerServices;

namespace SchoolSalarySystem
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                DisplayStartMenu();
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1": AddEmploee(); break;
                    case "2":
                        Console.Write("Enter employee name: ");
                        string name = Console.ReadLine() ?? "";
                        EmployeeData.FindEmployee(name);
                        break;
                    case "0": return;
                    default: Console.WriteLine("Invalid option"); break;
                }
            }
        }

        private static void DisplayStartMenu()
        {
            Console.Clear();
            Console.WriteLine("School Salary System");
            Console.WriteLine("--------------------");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Find Employee by name");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        private static void AddEmploee()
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
                Console.Write("Invalid input. Please enter a valid past date for Hire Date (yyyy-MM-dd): ");
            }
            
            var newEmployee = new EmployeeFolder.Employee(personalNumber, name, surname, baseSalary, hireDate);
            var employeeData = new EmployeeFolder.EmployeeData();
            employeeData.AddWorker(newEmployee);
            
            Console.WriteLine($"Employee {name} {surname} added successfully!");
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }
    }
}
