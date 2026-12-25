using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Services;

namespace CSharpPracticalAssignment.Tests.EmployeeManagement;

public class EmployeeServiceTests
{
    private readonly EmployeeService _service = new();

    [Fact]
    public void SeedData_ContainsTenEmployeesAcrossThreeDepartments()
    {
        var employees = EmployeeData.GetEmployees();

        Assert.Equal(10, employees.Count);

        Assert.Equal(
            3,
            employees.Select(e => e.Department).Distinct().Count());
    }

    [Fact]
    public void GetEmployeesWithSalaryAbove_ReturnsSevenEmployees()
    {
        var employees = EmployeeData.GetEmployees();

        var result = _service.GetEmployeesWithSalaryAbove(
            employees, 100_000m);

        Assert.Equal(7, result.Count);

        Assert.All(result,
            employee => Assert.True(employee.Salary > 100_000m));
    }

    [Fact]
    public void GetEmployeesWithSalaryAbove_ExcludesEqualSalary()
    {
        var employees = EmployeeData.GetEmployees();

        var result = _service.GetEmployeesWithSalaryAbove(
            employees, 100_000m);

        Assert.DoesNotContain(
            result, employee => employee.Salary == 100_000m);
    }

    [Fact]
    public void GetAverageSalaryByDepartment_ReturnsCorrectAverages()
    {
        var employees = EmployeeData.GetEmployees();

        var result = _service.GetAverageSalaryByDepartment(employees);

        Assert.Equal(3, result.Count);

        Assert.Equal(
            155_000m,
            result.Single(x => x.Department == "IT").AverageSalary);

        Assert.Equal(
            100_000m,
            result.Single(x => x.Department == "HR").AverageSalary);

        Assert.Equal(
            410_000m / 3m,
            result.Single(x => x.Department == "Finance").AverageSalary);
    }

    [Fact]
    public void GetEmployeesWithSecondHighestSalary_ReturnsAllMatches()
    {
        var employees = EmployeeData.GetEmployees();

        var result =
            _service.GetEmployeesWithSecondHighestSalary(employees);

        Assert.Equal(2, result.Count);

        Assert.All(result,
            employee => Assert.Equal(150_000m, employee.Salary));

        Assert.Contains(result, employee => employee.Name == "Aman");

        Assert.Contains(result, employee => employee.Name == "Alice");
    }

    [Fact]
    public void GetEmployeesWithSecondHighestSalary_EqualSalaries_ReturnsEmpty()
    {
        var employees = new List<Employee>
        {
            new() { Id = 1, Salary = 100_000m },
            new() { Id = 2, Salary = 100_000m }
        };

        var result =
            _service.GetEmployeesWithSecondHighestSalary(employees);

        Assert.Empty(result);
    }

    [Fact]
    public void GetEmployeesWithSecondHighestSalary_SingleEmployee_ReturnsEmpty()
    {
        var employees = new List<Employee>
        {
            new() { Id = 1, Salary = 100_000m }
        };

        var result =
            _service.GetEmployeesWithSecondHighestSalary(employees);

        Assert.Empty(result);
    }

    [Fact]
    public void SortByJoiningDate_ReturnsEmployeesInAscendingOrder()
    {
        var employees = EmployeeData.GetEmployees();

        var result = _service.SortByJoiningDate(employees);

        int[] expectedIds = { 9, 2, 8, 1, 5, 3, 6, 4, 10, 7 };

        Assert.Equal(
            expectedIds,
            result.Select(employee => employee.Id).ToArray());
    }

    [Fact]
    public void AllOperations_EmptyCollection_ReturnEmptyResults()
    {
        var employees = new List<Employee>();

        Assert.Empty(
            _service.GetEmployeesWithSalaryAbove(
                employees, 100_000m));

        Assert.Empty(
            _service.GetAverageSalaryByDepartment(employees));

        Assert.Empty(
            _service.GetEmployeesWithSecondHighestSalary(employees));

        Assert.Empty(
            _service.SortByJoiningDate(employees));
    }

    [Fact]
    public void GetEmployeesWithSalaryAbove_NoMatches_ReturnsEmpty()
    {
        var employees = EmployeeData.GetEmployees();

        var result = _service.GetEmployeesWithSalaryAbove(
            employees, 500_000m);

        Assert.Empty(result);
    }

    [Fact]
    public void AllOperations_NullCollection_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.GetEmployeesWithSalaryAbove(null!, 100_000m));

        Assert.Throws<ArgumentNullException>(() =>
            _service.GetAverageSalaryByDepartment(null!));

        Assert.Throws<ArgumentNullException>(() =>
            _service.GetEmployeesWithSecondHighestSalary(null!));

        Assert.Throws<ArgumentNullException>(() =>
            _service.SortByJoiningDate(null!));
    }

    [Fact]
    public void GetAverageSalaryByDepartment_WithHighSalary_ReturnsArithmeticMean()
    {
        // Arrange
        var employees = new List<Employee>
    {
        new() { Id = 1, Department = "IT", Salary = 100_000m },
        new() { Id = 2, Department = "IT", Salary = 100_000m },
        new() { Id = 3, Department = "IT", Salary = 1_000_000m }
    };

        // Act
        var result = _service.GetAverageSalaryByDepartment(employees);

        // Assert
        var summary = Assert.Single(result);

        Assert.Equal("IT", summary.Department);
        Assert.Equal(400_000m, summary.AverageSalary);
    }

    [Fact]
    public void GetEmployees_ReturnsIndependentCollectionsWithStableData()
    {
        // Arrange & Act
        var first = EmployeeData.GetEmployees();
        var second = EmployeeData.GetEmployees();

        // Assert
        Assert.NotSame(first, second);

        Assert.Equal(
            first.Select(e => new
            {
                e.Id,
                e.Name,
                e.Department,
                e.Salary,
                e.JoiningDate
            }).ToArray(),
            second.Select(e => new
            {
                e.Id,
                e.Name,
                e.Department,
                e.Salary,
                e.JoiningDate
            }).ToArray());

        first.Clear();

        Assert.Empty(first);
        Assert.Equal(10, second.Count);
    }
}
