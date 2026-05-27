using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class ItemRequestRepository : GenericRepository<ItemRequest>, IItemRequestRepository
    {
        public ItemRequestRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<ItemRequest>> GetAllWithIncludesAsync()
        {
            return await _dbSet.Include(ir => ir.Employee).Include(ir => ir.Item)
                .OrderByDescending(ir => ir.RequestDate).ToListAsync();
        }

        public async Task<ItemRequest?> GetByIdWithIncludesAsync(Guid id)
        {
            return await _dbSet.Include(ir => ir.Employee).Include(ir => ir.Item)
                .FirstOrDefaultAsync(ir => ir.RequestId == id);
        }

        public async Task<IEnumerable<ItemRequest>> GetByEmployeeIdAsync(Guid employeeId)
        {
            return await _dbSet.Include(ir => ir.Item)
                .Where(ir => ir.EmployeeId == employeeId)
                .OrderByDescending(ir => ir.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<ItemRequest>> GetPendingRequestsAsync()
        {
            return await _dbSet.Include(ir => ir.Employee).Include(ir => ir.Item)
                .Where(ir => ir.Status == "Pending")
                .OrderBy(ir => ir.RequestDate)
                .ToListAsync();
        }

        public async Task<int> GetPendingCountAsync()
        {
            return await _dbSet.CountAsync(ir => ir.Status == "Pending");
        }
    }
}
