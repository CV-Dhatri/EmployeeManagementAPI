namespace EmployeeManagement.Application.DTOs;

public class DepartmentStatsDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal AverageSalary { get; set; }
    public decimal TotalSalary { get; set; }
    public decimal HighestSalary { get; set; }
}