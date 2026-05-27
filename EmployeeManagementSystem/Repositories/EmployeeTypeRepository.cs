using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeTypeRepository : GenericRepository<EmployeeType>, IEmployeeTypeRepository
    {
        public EmployeeTypeRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<EmployeeType>> SearchAsync(string? searchTerm, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(et => et.TypeName.ToLower().Contains(searchTerm));
            }

            return await query
                .OrderBy(et => et.TypeName)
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
                query = query.Where(et => et.TypeName.ToLower().Contains(searchTerm));
            }

            return await query.CountAsync();
        }
    }
}
