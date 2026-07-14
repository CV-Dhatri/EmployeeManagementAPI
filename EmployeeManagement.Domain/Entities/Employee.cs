namespace EmployeeManagement.Domain.Entities;
public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public decimal Salary { get; set; }
    public DateTime JoiningDate { get; set; }
    public bool IsActive { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; }
}