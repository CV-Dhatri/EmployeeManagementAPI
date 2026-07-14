using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Departments.AnyAsync())
            return; 

        var departments = new List<Department>
        {
            new() { Name = "Engineering", Code = "ENG", IsActive = true },
            new() { Name = "Human Resources", Code = "HR", IsActive = true },
            new() { Name = "Finance", Code = "FIN", IsActive = true },
            new() { Name = "Marketing", Code = "MKT", IsActive = true },
            new() { Name = "Operations", Code = "OPS", IsActive = true }
        };

        await context.Departments.AddRangeAsync(departments);
        await context.SaveChangesAsync();

        var engId = departments[0].Id;
        var hrId = departments[1].Id;
        var finId = departments[2].Id;
        var mktId = departments[3].Id;
        var opsId = departments[4].Id;

        var random = new Random();
        var firstNames = new[] { "John", "Jane", "Michael", "Sarah", "David", "Emma", "Robert", "Lisa", "William", "Emily" };
        var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };

        var employees = new List<Employee>();
        var departmentIds = new[] { engId, hrId, finId, mktId, opsId };

        for (int i = 0; i < 25; i++)
        {
            var deptId = departmentIds[random.Next(departmentIds.Length)];
            var salary = 40000 + random.Next(60) * 1000; // 40k - 100k

            var employee = new Employee
            {
                FirstName = firstNames[random.Next(firstNames.Length)],
                LastName = lastNames[random.Next(lastNames.Length)],
                Email = $"employee{i + 1}@company.com",
                Salary = salary,
                JoiningDate = DateTime.UtcNow.AddDays(-random.Next(365 * 5)), // Up to 5 years ago
                IsActive = true,
                DepartmentId = deptId
            };

            employees.Add(employee);
        }

        await context.Employees.AddRangeAsync(employees);
        await context.SaveChangesAsync();
    }
}