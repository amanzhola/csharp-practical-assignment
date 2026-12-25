using EmployeeManagement.Models;

namespace EmployeeManagement.Data;

public static class EmployeeData
{
    public static List<Employee> GetEmployees()
    {
        return new List<Employee>
        {
            new()
            {
                Id = 1,
                Name = "Aman",
                Department = "IT",
                Salary = 150_000m,
                JoiningDate = new DateTime(2021, 1, 10)
            },
            new()
            {
                Id = 2,
                Name = "John",
                Department = "IT",
                Salary = 200_000m,
                JoiningDate = new DateTime(2020, 3, 15)
            },
            new()
            {
                Id = 3,
                Name = "Alice",
                Department = "IT",
                Salary = 150_000m,
                JoiningDate = new DateTime(2022, 5, 20)
            },
            new()
            {
                Id = 4,
                Name = "Bob",
                Department = "IT",
                Salary = 120_000m,
                JoiningDate = new DateTime(2023, 2, 12)
            },
            new()
            {
                Id = 5,
                Name = "Diana",
                Department = "HR",
                Salary = 90_000m,
                JoiningDate = new DateTime(2021, 6, 1)
            },
            new()
            {
                Id = 6,
                Name = "Emma",
                Department = "HR",
                Salary = 110_000m,
                JoiningDate = new DateTime(2022, 7, 14)
            },
            new()
            {
                Id = 7,
                Name = "David",
                Department = "HR",
                Salary = 100_000m,
                JoiningDate = new DateTime(2024, 1, 15)
            },
            new()
            {
                Id = 8,
                Name = "Mike",
                Department = "Finance",
                Salary = 130_000m,
                JoiningDate = new DateTime(2020, 9, 10)
            },
            new()
            {
                Id = 9,
                Name = "Sarah",
                Department = "Finance",
                Salary = 200_000m,
                JoiningDate = new DateTime(2019, 4, 11)
            },
            new()
            {
                Id = 10,
                Name = "Alex",
                Department = "Finance",
                Salary = 80_000m,
                JoiningDate = new DateTime(2023, 11, 5)
            }
        };
    }
}
