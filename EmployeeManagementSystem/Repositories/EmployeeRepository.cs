using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Employee>> GetAllWithIncludesAsync()
        {
            return await _dbSet
                .Include(e => e.EmployeeType)
                .Include(e => e.User)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<Employee?> GetByIdWithIncludesAsync(Guid id)
        {
            return await _dbSet
                .Include(e => e.EmployeeType)
                .Include(e => e.User)
                .Include(e => e.Transfers).ThenInclude(t => t.Item)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        public async Task<Employee?> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(e => e.EmployeeType)
                .Include(e => e.Transfers).ThenInclude(t => t.Item)
                .Include(e => e.ItemRequests).ThenInclude(ir => ir.Item)
                .FirstOrDefaultAsync(e => e.UserId == userId);
        }

        public async Task<IEnumerable<Employee>> SearchAsync(string searchTerm, int page, int pageSize)
        {
            var query = _dbSet.Include(e => e.EmployeeType).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(e =>
                    e.FullName.ToLower().Contains(searchTerm) ||
                    e.Email.ToLower().Contains(searchTerm) ||
                    e.Department.ToLower().Contains(searchTerm) ||
                    e.Position.ToLower().Contains(searchTerm));
            }

            return await query
                .OrderByDescending(e => e.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(e =>
                    e.FullName.ToLower().Contains(searchTerm) ||
                    e.Email.ToLower().Contains(searchTerm) ||
                    e.Department.ToLower().Contains(searchTerm) ||
                    e.Position.ToLower().Contains(searchTerm));
            }

            return await query.CountAsync();
        }
    }
}
