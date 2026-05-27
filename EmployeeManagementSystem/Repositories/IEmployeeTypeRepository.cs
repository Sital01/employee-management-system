using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeTypeRepository : IGenericRepository<EmployeeType>
    {
        Task<IEnumerable<EmployeeType>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
    }
}
