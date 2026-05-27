using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class VendorRepository : GenericRepository<Vendor>, IVendorRepository
    {
        public VendorRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Vendor>> GetAllWithItemsAsync()
        {
            return await _dbSet.Include(v => v.Items).OrderBy(v => v.VendorName).ToListAsync();
        }

        public async Task<Vendor?> GetByIdWithItemsAsync(Guid id)
        {
            return await _dbSet.Include(v => v.Items).FirstOrDefaultAsync(v => v.VendorId == id);
        }

        public async Task<IEnumerable<Vendor>> SearchAsync(string? searchTerm, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(v =>
                    v.VendorName.ToLower().Contains(searchTerm) ||
                    (v.ContactPerson != null && v.ContactPerson.ToLower().Contains(searchTerm)) ||
                    (v.Email != null && v.Email.ToLower().Contains(searchTerm)));
            }

            return await query.OrderBy(v => v.VendorName)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(string? searchTerm = null)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(v =>
                    v.VendorName.ToLower().Contains(searchTerm) ||
                    (v.ContactPerson != null && v.ContactPerson.ToLower().Contains(searchTerm)));
            }

            return await query.CountAsync();
        }
    }
}
