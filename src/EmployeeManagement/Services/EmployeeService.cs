using EmployeeManagement.Models;

namespace EmployeeManagement.Services;

public class EmployeeService
{
    // Requirement 1: Filter employees by salary.
    public List<Employee> GetEmployeesWithSalaryAbove(
        IEnumerable<Employee> employees,
        decimal salaryThreshold)
    {
        ArgumentNullException.ThrowIfNull(employees);

        return employees
            .Where(employee => employee.Salary > salaryThreshold)
            .ToList();
    }

    // Requirement 2: Calculate average salary by department.
    public List<DepartmentSalarySummary> GetAverageSalaryByDepartment(
        IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);

        return employees
            .GroupBy(employee => employee.Department)
            .Select(group => new DepartmentSalarySummary
            {
                Department = group.Key,
                AverageSalary = group.Average(
                    employee => employee.Salary)
            })
            .ToList();
    }

    // Requirements 3 and 5: Find the second-highest distinct salary.
    public List<Employee> GetEmployeesWithSecondHighestSalary(
        IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);

        var employeeList = employees.ToList();

        var distinctSalaries = employeeList
            .Select(employee => employee.Salary)
            .Distinct()
            .OrderByDescending(salary => salary)
            .Take(2)
            .ToList();

        if (distinctSalaries.Count < 2)
        {
            return new List<Employee>();
        }

        decimal secondHighestSalary = distinctSalaries[1];

        return employeeList
            .Where(employee => employee.Salary == secondHighestSalary)
            .ToList();
    }

    // Requirement 4: Sort employees by joining date.
    public List<Employee> SortByJoiningDate(
        IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);

        return employees
            .OrderBy(employee => employee.JoiningDate)
            .ToList();
    }
}
