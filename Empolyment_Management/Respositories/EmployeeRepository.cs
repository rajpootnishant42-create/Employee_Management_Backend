using Empolyment_Management.Data;
using Empolyment_Management.Entities;
using Empolyment_Management.Respositories;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Repositories
{
    public class EmployeeRepository : IEmployeeRespository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Employee> items, int totalCount)>
            GetAsync(string? search, int page, int pageSize)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(e =>
                    e.Name.ToLower().Contains(search) ||
                    e.Email.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public Task<Employee?> GetByIdAsync(int id) =>
            _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

        public Task<Employee?> GetByEmailAsync(string email) =>
            _context.Employees.FirstOrDefaultAsync(e => e.Email == email);

        public async Task AddAsync(Employee employee) =>
            await _context.Employees.AddAsync(employee);

        public Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
