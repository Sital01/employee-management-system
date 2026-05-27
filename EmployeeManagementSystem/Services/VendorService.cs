using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IVendorService
    {
        Task<IEnumerable<Vendor>> GetAllAsync();
        Task<Vendor?> GetByIdAsync(Guid id);
        Task<Vendor?> GetByIdWithItemsAsync(Guid id);
        Task<IEnumerable<Vendor>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task CreateAsync(Vendor vendor);
        Task UpdateAsync(Vendor vendor);
        Task SoftDeleteAsync(Guid id);
    }

    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repo;

        public VendorService(IVendorRepository repo) { _repo = repo; }

        public async Task<IEnumerable<Vendor>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Vendor?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);
        public async Task<Vendor?> GetByIdWithItemsAsync(Guid id) => await _repo.GetByIdWithItemsAsync(id);

        public async Task<IEnumerable<Vendor>> SearchAsync(string? searchTerm, int page, int pageSize)
            => await _repo.SearchAsync(searchTerm, page, pageSize);

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
            => await _repo.GetTotalCountAsync(searchTerm);

        public async Task CreateAsync(Vendor vendor)
        {
            vendor.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(vendor);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateAsync(Vendor vendor)
        {
            vendor.UpdatedAt = DateTime.UtcNow;
            _repo.Update(vendor);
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
