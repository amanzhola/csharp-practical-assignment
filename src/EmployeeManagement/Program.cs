using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Services;

var employees = EmployeeData.GetEmployees();
var employeeService = new EmployeeService();

Console.WriteLine("========================================");
Console.WriteLine("       EMPLOYEE MANAGEMENT SYSTEM");
Console.WriteLine("========================================");

Console.WriteLine($"Total employees: {employees.Count}");

const decimal salaryThreshold = 100_000m;

// Requirement 1
PrintEmployees(
    "1. Employees with salary greater than 100,000",
    employeeService.GetEmployeesWithSalaryAbove(
        employees, salaryThreshold));

// Requirement 2
Console.WriteLine();
Console.WriteLine("2. Average salary by department");
Console.WriteLine("----------------------------------------");

var departmentSummaries =
    employeeService.GetAverageSalaryByDepartment(employees);

if (departmentSummaries.Count == 0)
{
    Console.WriteLine("No departments found.");
}
else
{
    foreach (var summary in departmentSummaries)
    {
        Console.WriteLine(
            $"{summary.Department,-15} {summary.AverageSalary:N2}");
    }
}

// Requirement 3
PrintEmployees(
    "3. Employees with the second-highest distinct salary",
    employeeService.GetEmployeesWithSecondHighestSalary(employees),
    "There is no second-highest distinct salary.");

// Requirement 4
PrintEmployees(
    "4. Employees sorted by joining date (oldest first)",
    employeeService.SortByJoiningDate(employees));

// Requirement 5
Console.WriteLine();
Console.WriteLine("5. Edge case demonstrations");
Console.WriteLine("----------------------------------------");

var emptyEmployees = new List<Employee>();

PrintEmployees(
    "5.1 Empty employee list",
    employeeService.GetEmployeesWithSalaryAbove(
        emptyEmployees, salaryThreshold));

var singleEmployee = employees.Take(1).ToList();

PrintEmployees(
    "5.2 Single employee",
    employeeService.GetEmployeesWithSecondHighestSalary(
        singleEmployee),
    "There is no second-highest distinct salary.");

var equalSalaryEmployees = employees
    .Where(employee => employee.Salary == 150_000m)
    .ToList();

PrintEmployees(
    "5.3 Employees with equal salaries",
    employeeService.GetEmployeesWithSecondHighestSalary(
        equalSalaryEmployees),
    "There is no second-highest distinct salary.");

Console.WriteLine();
Console.WriteLine("Employee management demonstration completed.");

static void PrintEmployees(
    string title,
    IReadOnlyCollection<Employee> employees,
    string emptyMessage = "No employees found.")
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine(new string('-', 65));

    if (employees.Count == 0)
    {
        Console.WriteLine(emptyMessage);
        return;
    }

    Console.WriteLine(
        $"{"ID",-5} {"Name",-12} {"Department",-12} " +
        $"{"Salary",15} {"Joining Date",12}");

    foreach (var employee in employees)
    {
        Console.WriteLine(
            $"{employee.Id,-5} " +
            $"{employee.Name,-12} " +
            $"{employee.Department,-12} " +
            $"{employee.Salary,15:N2} " +
            $"{employee.JoiningDate,12:yyyy-MM-dd}");
    }

    Console.WriteLine($"Employees found: {employees.Count}");
}
