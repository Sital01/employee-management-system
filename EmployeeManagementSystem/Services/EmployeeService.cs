using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<IEnumerable<Employee>> GetAllWithIncludesAsync();
        Task<Employee?> GetByIdAsync(Guid id);
        Task<Employee?> GetByIdWithIncludesAsync(Guid id);
        Task<Employee?> GetByUserIdAsync(string userId);
        Task<IEnumerable<Employee>> SearchAsync(string searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task CreateAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task SoftDeleteAsync(Guid id);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<IEnumerable<Employee>> GetAllWithIncludesAsync() => await _repo.GetAllWithIncludesAsync();
        public async Task<Employee?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);
        public async Task<Employee?> GetByIdWithIncludesAsync(Guid id) => await _repo.GetByIdWithIncludesAsync(id);
        public async Task<Employee?> GetByUserIdAsync(string userId) => await _repo.GetByUserIdAsync(userId);

        public async Task<IEnumerable<Employee>> SearchAsync(string searchTerm, int page, int pageSize)
            => await _repo.SearchAsync(searchTerm, page, pageSize);

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
            => await _repo.GetTotalCountAsync(searchTerm);

        public async Task CreateAsync(Employee employee)
        {
            employee.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(employee);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            employee.UpdatedAt = DateTime.UtcNow;
            _repo.Update(employee);
            await _repo.SaveChangesAsync();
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
