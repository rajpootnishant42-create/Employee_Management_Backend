using EmployeeApi.Repositories;
using Empolyment_Management.DTOs;
using Empolyment_Management.Entities;
using Empolyment_Management.Respositories;

namespace Empolyment_Management.Services
{
    public class EmployeeService : IEmployeeService
    {
       private readonly IEmployeeRespository _repo;

        public EmployeeService(IEmployeeRespository repo)
        {
            _repo = repo;
        }

        public async Task<(IEnumerable<EmployeeDto> items, int totalCount)>
            GetAsync(string? search, int page, int pageSize)
        {
            var (employees, totalCount) = await _repo.GetAsync(search, page, pageSize);

            var result = employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary
            });

            return (result, totalCount);
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary
            };
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
        {
            // Email unique check
            var existing = await _repo.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new InvalidOperationException("Email already exists.");

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            await _repo.AddAsync(employee);
            await _repo.SaveChangesAsync();

            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }

        public async Task<EmployeeDto?> UpdateAsync(int id, CreateEmployeeDto dto)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return null;

            // email unique for other users
            var existing = await _repo.GetByEmailAsync(dto.Email);
            if (existing != null && existing.Id != id)
                throw new InvalidOperationException("Email already exists.");

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;
            employee.Salary = dto.Salary;

            await _repo.UpdateAsync(employee);
            await _repo.SaveChangesAsync();

            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return false;

            await _repo.DeleteAsync(employee);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}

