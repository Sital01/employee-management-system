using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeTypeService
    {
        Task<IEnumerable<EmployeeType>> GetAllAsync();
        Task<EmployeeType?> GetByIdAsync(Guid id);
        Task<IEnumerable<EmployeeType>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task CreateAsync(EmployeeType employeeType);
        Task UpdateAsync(EmployeeType employeeType);
        Task SoftDeleteAsync(Guid id);
    }

    public class EmployeeTypeService : IEmployeeTypeService
    {
        private readonly IEmployeeTypeRepository _repo;

        public EmployeeTypeService(IEmployeeTypeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<EmployeeType>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<EmployeeType?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);

        public async Task<IEnumerable<EmployeeType>> SearchAsync(string? searchTerm, int page, int pageSize)
            => await _repo.SearchAsync(searchTerm, page, pageSize);

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
            => await _repo.GetTotalCountAsync(searchTerm);

        public async Task CreateAsync(EmployeeType employeeType)
        {
            await _repo.AddAsync(employeeType);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateAsync(EmployeeType employeeType)
        {
            _repo.Update(employeeType);
            await _repo.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
                _repo.Update(entity);
                await _repo.SaveChangesAsync();
            }
        }
    }
}
