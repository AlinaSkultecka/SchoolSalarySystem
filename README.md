# School Salary Management System

## Overview
A C# console application to manage school employees - teachers, administrators, and course managers. Supports adding, editing, removing employees, calculating salaries with bonuses and taxes, and tracking total payroll.

---

## Key Features
- **Employee Management:** Add, list, search, edit, and remove employees.
- **Role-Based Salaries:** Specialized classes (`Teacher`, `Administrator`, `CourseAdministrator`) with custom salary and bonus rules.
- **Polymorphism & Encapsulation:** Employees stored as `EmployeeBase`; salary protected with safe methods to update.
- **Salary Calculations:** Static `SalaryCalculator` for tax, bonuses, and total payroll.
- **Sorting & Display:** Sort employees by name or salary; display detailed role info.
- **Data Persistence:** Save and load employee data from a text file.
- **Interactive Menu:** Text-based console menu for all operations.
