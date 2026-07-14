using EmployeeManagement.Application.DTOs;

namespace EmployeeManagement.Application.Interfaces;
public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> GetEmployeesAsync(int pageNumber, int pageSize, string search, string sortBy);
    Task<EmployeeDto> GetEmployeeByIdAsync(int id);
    Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto);
    Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteEmployeeAsync(int id);
    
    Task<List<EmployeeDto>> GetEmployeesByDepartmentAsync(int departmentId);
    Task<List<DepartmentStatsDto>> GetDepartmentStatsAsync();

}