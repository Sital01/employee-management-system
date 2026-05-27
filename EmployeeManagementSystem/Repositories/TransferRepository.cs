using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class TransferRepository : GenericRepository<Transfer>, ITransferRepository
    {
        public TransferRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Transfer>> GetAllWithIncludesAsync()
        {
            return await _dbSet.Include(t => t.Employee).Include(t => t.Item)
                .OrderByDescending(t => t.TransferDate).ToListAsync();
        }

        public async Task<Transfer?> GetByIdWithIncludesAsync(Guid id)
        {
            return await _dbSet.Include(t => t.Employee).Include(t => t.Item)
                .FirstOrDefaultAsync(t => t.TransferId == id);
        }

        public async Task<IEnumerable<Transfer>> SearchAsync(string? searchTerm, int page, int pageSize)
        {
            var query = _dbSet.Include(t => t.Employee).Include(t => t.Item).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(t =>
                    t.Employee!.FullName.ToLower().Contains(searchTerm) ||
                    t.Item!.ItemName.ToLower().Contains(searchTerm) ||
                    t.Status.ToLower().Contains(searchTerm));
            }

            return await query.OrderByDescending(t => t.TransferDate)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
        {
            var query = _dbSet.Include(t => t.Employee).Include(t => t.Item).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(t =>
                    t.Employee!.FullName.ToLower().Contains(searchTerm) ||
                    t.Item!.ItemName.ToLower().Contains(searchTerm));
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Transfer>> GetByEmployeeIdAsync(Guid employeeId)
        {
            return await _dbSet.Include(t => t.Item)
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.TransferDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transfer>> GetPendingReturnsAsync()
        {
            return await _dbSet.Include(t => t.Employee).Include(t => t.Item)
                .Where(t => t.Status == "Assigned" && t.ExpectedReturnDate != null && t.ExpectedReturnDate <= DateTime.UtcNow)
                .OrderBy(t => t.ExpectedReturnDate)
                .ToListAsync();
        }
    }
}
