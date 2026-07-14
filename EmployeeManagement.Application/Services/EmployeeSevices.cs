using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Application.Data;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(
        int page, int pageSize, string? search, string? sortBy)
    {
        var query = _context.Employees
            .Include(e => e.Department)
            .Where(e => e.IsActive)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(e => 
                e.FirstName.ToLower().Contains(search) ||
                e.LastName.ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync();

        query = sortBy?.ToLower() switch
        {
            "name" => query.OrderBy(e => e.FirstName).ThenBy(e => e.LastName),
            "salary" => query.OrderBy(e => e.Salary),
            "joindate" => query.OrderBy(e => e.JoiningDate),
            _ => query.OrderBy(e => e.Id)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Salary = e.Salary,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive,
                DepartmentName = e.Department != null ? e.Department.Name : string.Empty
            })
            .ToListAsync();

        return new PagedResult<EmployeeDto>
        {
            Items = items,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize
        };
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
    {
        var employee = await _context.Employees
            .Include(e => e.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {id} not found");

        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Salary = employee.Salary,
            JoiningDate = employee.JoiningDate,
            IsActive = employee.IsActive,
            DepartmentName = employee.Department?.Name ?? string.Empty
        };
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId && d.IsActive);
        
        if (department == null)
            throw new ArgumentException($"Department with ID {dto.DepartmentId} not found");

        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Salary = dto.Salary,
            JoiningDate = DateTime.UtcNow,
            IsActive = true,
            DepartmentId = dto.DepartmentId
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return await GetEmployeeByIdAsync(employee.Id);
    }

    public async Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {id} not found");

        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId && d.IsActive);
        
        if (department == null)
            throw new ArgumentException($"Department with ID {dto.DepartmentId} not found");

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Salary = dto.Salary;
        employee.DepartmentId = dto.DepartmentId;
        employee.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Salary = employee.Salary,
            JoiningDate = employee.JoiningDate,
            IsActive = employee.IsActive,
            DepartmentName = employee.Department?.Name ?? string.Empty
        };
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return false;

        employee.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<EmployeeDto>> GetEmployeesByDepartmentAsync(int departmentId)
    {
        var employees = await _context.Employees
            .Include(e => e.Department)
            .AsNoTracking()
            .Where(e => e.DepartmentId == departmentId && e.IsActive)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Salary = e.Salary,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive,
                DepartmentName = e.Department != null ? e.Department.Name : string.Empty
            })
            .ToListAsync();

        return employees;
    }

    public async Task<List<DepartmentStatsDto>> GetDepartmentStatsAsync()
    {
        var stats = await _context.Employees
            .Include(e => e.Department)
            .AsNoTracking()
            .Where(e => e.IsActive && e.Department != null && e.Department.IsActive)
            .GroupBy(e => e.Department)
            .Select(g => new DepartmentStatsDto
            {
                DepartmentName = g.Key.Name,
                EmployeeCount = g.Count(),
                AverageSalary = g.Average(e => e.Salary),
                TotalSalary = g.Sum(e => e.Salary),
                HighestSalary = g.Max(e => e.Salary)
            })
            .OrderBy(s => s.DepartmentName)
            .ToListAsync();

        return stats;
    }
}