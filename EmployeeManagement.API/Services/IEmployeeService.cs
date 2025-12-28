using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
    Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
    Task<EmployeeDto> CreateEmployeeAsync(EmployeeDto employeeDto);
    Task<EmployeeDto?> UpdateEmployeeAsync(int id, EmployeeDto employeeDto);
    Task<bool> DeleteEmployeeAsync(int id);
}

