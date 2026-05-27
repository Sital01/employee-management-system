using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IItemService
    {
        Task<IEnumerable<Item>> GetAllAsync();
        Task<IEnumerable<Item>> GetAllWithVendorAsync();
        Task<Item?> GetByIdAsync(Guid id);
        Task<Item?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<Item>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task<IEnumerable<Item>> GetLowStockItemsAsync();
        Task CreateAsync(Item item);
        Task UpdateAsync(Item item);
        Task SoftDeleteAsync(Guid id);
    }

    public class ItemService : IItemService
    {
        private readonly IItemRepository _repo;
        private readonly IStockRepository _stockRepo;

        public ItemService(IItemRepository repo, IStockRepository stockRepo)
        {
            _repo = repo;
            _stockRepo = stockRepo;
        }

        public async Task<IEnumerable<Item>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<IEnumerable<Item>> GetAllWithVendorAsync() => await _repo.GetAllWithVendorAsync();
        public async Task<Item?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);
        public async Task<Item?> GetByIdWithIncludesAsync(Guid id) => await _repo.GetByIdWithIncludesAsync(id);

        public async Task<IEnumerable<Item>> SearchAsync(string? searchTerm, int page, int pageSize)
            => await _repo.SearchAsync(searchTerm, page, pageSize);

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
            => await _repo.GetTotalCountAsync(searchTerm);

        public async Task<IEnumerable<Item>> GetLowStockItemsAsync()
            => await _repo.GetLowStockItemsAsync();

        public async Task CreateAsync(Item item)
        {
            item.AvailableQuantity = item.TotalQuantity;
            item.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(item);
            await _repo.SaveChangesAsync();

            var stock = new Stock
            {
                ItemId = item.ItemId,
                TotalQuantity = item.TotalQuantity,
                AvailableQuantity = item.TotalQuantity,
                UsedQuantity = 0,
                BrokenQuantity = 0,
                AssignedQuantity = 0,
                MinimumThreshold = item.ReorderLevel,
                RestockNeeded = item.TotalQuantity <= item.ReorderLevel,
                LastUpdated = DateTime.UtcNow
            };
            await _stockRepo.AddAsync(stock);
            await _stockRepo.SaveChangesAsync();
        }

        public async Task UpdateAsync(Item item)
        {
            item.UpdatedAt = DateTime.UtcNow;
            _repo.Update(item);
            await _repo.SaveChangesAsync();

            var stock = await _stockRepo.GetByItemIdAsync(item.ItemId);
            if (stock != null)
            {
                stock.TotalQuantity = item.TotalQuantity;
                stock.AvailableQuantity = item.AvailableQuantity;
                stock.MinimumThreshold = item.ReorderLevel;
                stock.RestockNeeded = item.AvailableQuantity <= item.ReorderLevel;
                stock.LastUpdated = DateTime.UtcNow;
                _stockRepo.Update(stock);
                await _stockRepo.SaveChangesAsync();
            }
        }

        public async Task SoftDeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
                entity.UpdatedAt = DateTime.UtcNow;
                _repo.Update(entity);
                await _repo.SaveChangesAsync();
            }
        }
    }
}
