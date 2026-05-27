using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface IItemRequestRepository : IGenericRepository<ItemRequest>
    {
        Task<IEnumerable<ItemRequest>> GetAllWithIncludesAsync();
        Task<ItemRequest?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<ItemRequest>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<ItemRequest>> GetPendingRequestsAsync();
        Task<int> GetPendingCountAsync();
    }
}
