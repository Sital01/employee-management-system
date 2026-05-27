using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IItemRequestService
    {
        Task<IEnumerable<ItemRequest>> GetAllWithIncludesAsync();
        Task<ItemRequest?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<ItemRequest>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<ItemRequest>> GetPendingRequestsAsync();
        Task<int> GetPendingCountAsync();
        Task CreateRequestAsync(ItemRequest request);
        Task<(bool Success, string Message)> ApproveRequestAsync(Guid requestId, string adminUserId, string? remarks);
        Task<(bool Success, string Message)> RejectRequestAsync(Guid requestId, string adminUserId, string? remarks);
    }

    public class ItemRequestService : IItemRequestService
    {
        private readonly IItemRequestRepository _repo;
        private readonly ITransferService _transferService;
        private readonly IEmployeeRepository _employeeRepo;

        public ItemRequestService(IItemRequestRepository repo, ITransferService transferService, IEmployeeRepository employeeRepo)
        {
            _repo = repo;
            _transferService = transferService;
            _employeeRepo = employeeRepo;
        }

        public async Task<IEnumerable<ItemRequest>> GetAllWithIncludesAsync() => await _repo.GetAllWithIncludesAsync();
        public async Task<ItemRequest?> GetByIdWithIncludesAsync(Guid id) => await _repo.GetByIdWithIncludesAsync(id);
        public async Task<IEnumerable<ItemRequest>> GetByEmployeeIdAsync(Guid employeeId) => await _repo.GetByEmployeeIdAsync(employeeId);
        public async Task<IEnumerable<ItemRequest>> GetPendingRequestsAsync() => await _repo.GetPendingRequestsAsync();
        public async Task<int> GetPendingCountAsync() => await _repo.GetPendingCountAsync();

        public async Task CreateRequestAsync(ItemRequest request)
        {
            request.RequestDate = DateTime.UtcNow;
            request.CreatedAt = DateTime.UtcNow;
            request.Status = "Pending";
            await _repo.AddAsync(request);
            await _repo.SaveChangesAsync();
        }

        public async Task<(bool Success, string Message)> ApproveRequestAsync(Guid requestId, string adminUserId, string? remarks)
        {
            var request = await _repo.GetByIdWithIncludesAsync(requestId);
            if (request == null) return (false, "Request not found.");
            if (request.Status != "Pending") return (false, "Request is already processed.");

            // Create a transfer
            var transfer = new Transfer
            {
                EmployeeId = request.EmployeeId,
                ItemId = request.ItemId,
                Quantity = request.Quantity,
                ConditionGiven = "New",
                Status = "Assigned"
            };

            var result = await _transferService.CreateTransferAsync(transfer);
            if (!result.Success)
                return (false, result.Message);

            request.Status = "Approved";
            request.ProcessedDate = DateTime.UtcNow;
            request.ProcessedBy = adminUserId;
            request.AdminRemarks = remarks;
            _repo.Update(request);
            await _repo.SaveChangesAsync();

            // Notify employee
            var employee = await _employeeRepo.GetByIdAsync(request.EmployeeId);
            if (employee?.UserId != null)
            {            }

            return (true, "Request approved and item assigned.");
        }

        public async Task<(bool Success, string Message)> RejectRequestAsync(Guid requestId, string adminUserId, string? remarks)
        {
            var request = await _repo.GetByIdWithIncludesAsync(requestId);
            if (request == null) return (false, "Request not found.");
            if (request.Status != "Pending") return (false, "Request is already processed.");

            request.Status = "Rejected";
            request.ProcessedDate = DateTime.UtcNow;
            request.ProcessedBy = adminUserId;
            request.AdminRemarks = remarks;
            _repo.Update(request);
            await _repo.SaveChangesAsync();

            // Notify employee
            var employee = await _employeeRepo.GetByIdAsync(request.EmployeeId);
            if (employee?.UserId != null)
            {            }

            return (true, "Request rejected.");
        }
    }
}

