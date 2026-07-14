using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Application.Data;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _context;

    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .Where(d => d.IsActive)
            .Include(d => d.Employees)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                IsActive = d.IsActive,
                EmployeeCount = d.Employees.Count(e => e.IsActive)
            })
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<DepartmentDto> GetByIdAsync(int id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);

        if (department == null)
            throw new KeyNotFoundException($"Department with ID {id} not found");

        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            IsActive = department.IsActive,
            EmployeeCount = department.Employees.Count(e => e.IsActive)
        };
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        // Check if department code already exists
        var existing = await _context.Departments
            .FirstOrDefaultAsync(d => d.Code == dto.Code);

        if (existing != null)
            throw new ArgumentException($"Department with code '{dto.Code}' already exists");

        var department = new Department
        {
            Name = dto.Name,
            Code = dto.Code.ToUpper(),
            IsActive = true
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            IsActive = department.IsActive,
            EmployeeCount = 0
        };
    }
}