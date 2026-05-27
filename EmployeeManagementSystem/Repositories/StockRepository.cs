using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class StockRepository : GenericRepository<Stock>, IStockRepository
    {
        public StockRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Stock>> GetAllWithItemAsync()
        {
            return await _dbSet.Include(s => s.Item).ThenInclude(i => i!.Vendor)
                .OrderBy(s => s.Item!.ItemName).ToListAsync();
        }

        public async Task<Stock?> GetByItemIdAsync(Guid itemId)
        {
            return await _dbSet.Include(s => s.Item)
                .FirstOrDefaultAsync(s => s.ItemId == itemId);
        }

        public async Task<IEnumerable<Stock>> GetLowStockAsync()
        {
            return await _dbSet.Include(s => s.Item)
                .Where(s => s.AvailableQuantity <= s.MinimumThreshold)
                .OrderBy(s => s.AvailableQuantity)
                .ToListAsync();
        }
    }
}
