using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface IVendorRepository : IGenericRepository<Vendor>
    {
        Task<IEnumerable<Vendor>> GetAllWithItemsAsync();
        Task<Vendor?> GetByIdWithItemsAsync(Guid id);
        Task<IEnumerable<Vendor>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
    }
}
