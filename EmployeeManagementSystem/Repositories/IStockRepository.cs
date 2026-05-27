using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface IStockRepository : IGenericRepository<Stock>
    {
        Task<IEnumerable<Stock>> GetAllWithItemAsync();
        Task<Stock?> GetByItemIdAsync(Guid itemId);
        Task<IEnumerable<Stock>> GetLowStockAsync();
    }
}
