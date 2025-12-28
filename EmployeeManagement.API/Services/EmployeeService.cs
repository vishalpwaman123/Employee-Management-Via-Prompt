using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;

namespace EmployeeManagement.API.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
    {
        var employees = await _repository.GetAllAsync();
        return employees.Select(MapToDto);
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        return employee == null ? null : MapToDto(employee);
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(EmployeeDto employeeDto)
    {
        // Check if email already exists
        var existingEmployee = await _repository.GetByEmailAsync(employeeDto.Email);
        if (existingEmployee != null)
        {
            throw new InvalidOperationException($"Employee with email '{employeeDto.Email}' already exists.");
        }

        var employee = MapToEntity(employeeDto);
        var createdEmployee = await _repository.CreateAsync(employee);
        return MapToDto(createdEmployee);
    }

    public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, EmployeeDto employeeDto)
    {
        var existingEmployee = await _repository.GetByIdAsync(id);
        if (existingEmployee == null)
            return null;

        // Check if email is being changed and already exists for another employee
        if (existingEmployee.Email != employeeDto.Email)
        {
            var emailExists = await _repository.GetByEmailAsync(employeeDto.Email);
            if (emailExists != null && emailExists.Id != id)
            {
                throw new InvalidOperationException($"Employee with email '{employeeDto.Email}' already exists.");
            }
        }

        existingEmployee.Name = employeeDto.Name;
        existingEmployee.Email = employeeDto.Email;
        existingEmployee.Department = employeeDto.Department;

        var updatedEmployee = await _repository.UpdateAsync(existingEmployee);
        return MapToDto(updatedEmployee);
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            CreatedDate = employee.CreatedDate
        };
    }

    private static Employee MapToEntity(EmployeeDto employeeDto)
    {
        return new Employee
        {
            Id = employeeDto.Id,
            Name = employeeDto.Name,
            Email = employeeDto.Email,
            Department = employeeDto.Department,
            CreatedDate = employeeDto.CreatedDate != default ? employeeDto.CreatedDate : DateTime.UtcNow
        };
    }
}

