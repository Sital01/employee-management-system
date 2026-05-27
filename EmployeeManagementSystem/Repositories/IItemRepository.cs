using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface IItemRepository : IGenericRepository<Item>
    {
        Task<IEnumerable<Item>> GetAllWithVendorAsync();
        Task<Item?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<Item>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task<IEnumerable<Item>> GetLowStockItemsAsync();
    }
}
