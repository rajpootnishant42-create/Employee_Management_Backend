using Empolyment_Management.Entities;

namespace Empolyment_Management.Respositories
{
    public interface IEmployeeRespository
    {
        Task<(IEnumerable<Employee> items, int totalCount)>
         GetAsync(string? search, int page, int pageSize);

        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> GetByEmailAsync(string email);
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(Employee employee);
        Task SaveChangesAsync();

    }
}
