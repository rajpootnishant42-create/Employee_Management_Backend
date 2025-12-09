using Empolyment_Management.DTOs;

namespace Empolyment_Management.Services
{
    public interface IEmployeeService
    {
        Task<(IEnumerable<EmployeeDto> items, int totalCount)>
    GetAsync(string? search, int page, int pageSize);

        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeDto?> UpdateAsync(int id, CreateEmployeeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
