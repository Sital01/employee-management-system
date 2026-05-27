using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class ItemRepository : GenericRepository<Item>, IItemRepository
    {
        public ItemRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Item>> GetAllWithVendorAsync()
        {
            return await _dbSet.Include(i => i.Vendor).Include(i => i.Stock)
                .OrderByDescending(i => i.CreatedAt).ToListAsync();
        }

        public async Task<Item?> GetByIdWithIncludesAsync(Guid id)
        {
            return await _dbSet.Include(i => i.Vendor).Include(i => i.Stock)
                .Include(i => i.Transfers).ThenInclude(t => t.Employee)
                .FirstOrDefaultAsync(i => i.ItemId == id);
        }

        public async Task<IEnumerable<Item>> SearchAsync(string? searchTerm, int page, int pageSize)
        {
            var query = _dbSet.Include(i => i.Vendor).Include(i => i.Stock).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(i =>
                    i.ItemName.ToLower().Contains(searchTerm) ||
                    (i.Category != null && i.Category.ToLower().Contains(searchTerm)) ||
                    (i.Description != null && i.Description.ToLower().Contains(searchTerm)));
            }

            return await query.OrderByDescending(i => i.CreatedAt)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(i =>
                    i.ItemName.ToLower().Contains(searchTerm) ||
                    (i.Category != null && i.Category.ToLower().Contains(searchTerm)));
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Item>> GetLowStockItemsAsync()
        {
            return await _dbSet.Include(i => i.Stock)
                .Where(i => i.AvailableQuantity <= i.ReorderLevel)
                .OrderBy(i => i.AvailableQuantity)
                .ToListAsync();
        }
    }
}
