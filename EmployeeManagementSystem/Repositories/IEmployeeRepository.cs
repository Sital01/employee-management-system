using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetAllWithIncludesAsync();
        Task<Employee?> GetByIdWithIncludesAsync(Guid id);
        Task<Employee?> GetByUserIdAsync(string userId);
        Task<IEnumerable<Employee>> SearchAsync(string searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
    }
}
