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
                        ProgramHelper.AddEmployee();
                        break;
                    case "2":
                        ProgramHelper.ListAllEmployees(employeeData);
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
                        Console.Write("Enter employee name: ");
                        name = Console.ReadLine() ?? "";
                        ProgramHelper.RemoveEmployee(employeeData, name);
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
            Console.WriteLine("1. Add employee");
            Console.WriteLine("2. List all employees");
            Console.WriteLine("3. Pay salaries");
            Console.WriteLine("4. Find employee by name");
            Console.WriteLine("5. Remove employee");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        
    }
}
