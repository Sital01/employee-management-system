using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IStockService
    {
        Task<IEnumerable<Stock>> GetAllWithItemAsync();
        Task<Stock?> GetByItemIdAsync(Guid itemId);
        Task<IEnumerable<Stock>> GetLowStockAsync();
        Task UpdateAsync(Stock stock);
    }

    public class StockService : IStockService
    {
        private readonly IStockRepository _repo;

        public StockService(IStockRepository repo) { _repo = repo; }

        public async Task<IEnumerable<Stock>> GetAllWithItemAsync() => await _repo.GetAllWithItemAsync();
        public async Task<Stock?> GetByItemIdAsync(Guid itemId) => await _repo.GetByItemIdAsync(itemId);
        public async Task<IEnumerable<Stock>> GetLowStockAsync() => await _repo.GetLowStockAsync();

        public async Task UpdateAsync(Stock stock)
        {
            stock.LastUpdated = DateTime.UtcNow;
            stock.RestockNeeded = stock.AvailableQuantity <= stock.MinimumThreshold;
            _repo.Update(stock);
            await _repo.SaveChangesAsync();
        }
    }
}
