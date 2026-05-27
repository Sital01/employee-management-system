using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface ITransferRepository : IGenericRepository<Transfer>
    {
        Task<IEnumerable<Transfer>> GetAllWithIncludesAsync();
        Task<Transfer?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<Transfer>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task<IEnumerable<Transfer>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<Transfer>> GetPendingReturnsAsync();
    }
}
