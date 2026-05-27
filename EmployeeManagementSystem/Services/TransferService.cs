using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface ITransferService
    {
        Task<IEnumerable<Transfer>> GetAllWithIncludesAsync();
        Task<Transfer?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<Transfer>> SearchAsync(string? searchTerm, int page, int pageSize);
        Task<int> GetTotalCountAsync(string? searchTerm = null);
        Task<IEnumerable<Transfer>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<Transfer>> GetPendingReturnsAsync();
        Task<(bool Success, string Message)> CreateTransferAsync(Transfer transfer);
        Task<(bool Success, string Message)> ReturnItemAsync(Guid transferId, string conditionReturned, string? remarks);
        Task<(bool Success, string Message)> ReportDamagedAsync(Guid transferId, string? remarks);
    }

    public class TransferService : ITransferService
    {
        private readonly ITransferRepository _transferRepo;
        private readonly IItemRepository _itemRepo;
        private readonly IStockRepository _stockRepo;

        public TransferService(ITransferRepository transferRepo, IItemRepository itemRepo,
            IStockRepository stockRepo)
        {
            _transferRepo = transferRepo;
            _itemRepo = itemRepo;
            _stockRepo = stockRepo;
        }

        public async Task<IEnumerable<Transfer>> GetAllWithIncludesAsync() => await _transferRepo.GetAllWithIncludesAsync();
        public async Task<Transfer?> GetByIdWithIncludesAsync(Guid id) => await _transferRepo.GetByIdWithIncludesAsync(id);
        public async Task<IEnumerable<Transfer>> SearchAsync(string? searchTerm, int page, int pageSize)
            => await _transferRepo.SearchAsync(searchTerm, page, pageSize);
        public async Task<int> GetTotalCountAsync(string? searchTerm = null) => await _transferRepo.GetTotalCountAsync(searchTerm);
        public async Task<IEnumerable<Transfer>> GetByEmployeeIdAsync(Guid employeeId) => await _transferRepo.GetByEmployeeIdAsync(employeeId);
        public async Task<IEnumerable<Transfer>> GetPendingReturnsAsync() => await _transferRepo.GetPendingReturnsAsync();

        public async Task<(bool Success, string Message)> CreateTransferAsync(Transfer transfer)
        {
            var item = await _itemRepo.GetByIdAsync(transfer.ItemId);
            if (item == null) return (false, "Item not found.");

            if (transfer.Quantity > item.AvailableQuantity)
                return (false, $"Insufficient stock. Available: {item.AvailableQuantity}");

            item.AvailableQuantity -= transfer.Quantity;
            item.UpdatedAt = DateTime.UtcNow;
            _itemRepo.Update(item);

            // Update stock
            var stock = await _stockRepo.GetByItemIdAsync(item.ItemId);
            if (stock != null)
            {
                stock.AvailableQuantity -= transfer.Quantity;
                stock.AssignedQuantity += transfer.Quantity;
                stock.RestockNeeded = stock.AvailableQuantity <= stock.MinimumThreshold;
                stock.LastUpdated = DateTime.UtcNow;
                _stockRepo.Update(stock);
            }

            if (transfer.TransferDate == default)
                transfer.TransferDate = DateTime.UtcNow;
                
            transfer.CreatedAt = DateTime.UtcNow;
            await _transferRepo.AddAsync(transfer);
            await _transferRepo.SaveChangesAsync();
            await _stockRepo.SaveChangesAsync();

            return (true, "Transfer created successfully.");
        }

        public async Task<(bool Success, string Message)> ReturnItemAsync(Guid transferId, string conditionReturned, string? remarks)
        {
            var transfer = await _transferRepo.GetByIdWithIncludesAsync(transferId);
            if (transfer == null) return (false, "Transfer not found.");
            if (transfer.Status != "Assigned") return (false, "This item has already been returned.");

            transfer.Status = "Returned";
            transfer.ReturnedDate = DateTime.UtcNow;
            transfer.ConditionReturned = conditionReturned;
            transfer.Remarks = remarks;
            _transferRepo.Update(transfer);

            // Restore the stock
            var item = await _itemRepo.GetByIdAsync(transfer.ItemId);
            if (item != null)
            {
                item.AvailableQuantity += transfer.Quantity;
                item.UpdatedAt = DateTime.UtcNow;
                _itemRepo.Update(item);
            }

            var stock = await _stockRepo.GetByItemIdAsync(transfer.ItemId);
            if (stock != null)
            {
                stock.AvailableQuantity += transfer.Quantity;
                stock.AssignedQuantity -= transfer.Quantity;
                stock.UsedQuantity += transfer.Quantity;
                stock.RestockNeeded = stock.AvailableQuantity <= stock.MinimumThreshold;
                stock.LastUpdated = DateTime.UtcNow;
                _stockRepo.Update(stock);
            }

            await _transferRepo.SaveChangesAsync();
            return (true, "Item returned successfully");
        }

        public async Task<(bool Success, string Message)> ReportDamagedAsync(Guid transferId, string? remarks)
        {
            var transfer = await _transferRepo.GetByIdWithIncludesAsync(transferId);
            if (transfer == null) return (false, "Transfer not found.");
            if (transfer.Status != "Assigned") return (false, "This item is not currently assigned.");

            transfer.Status = "Damaged";
            transfer.ReturnedDate = DateTime.UtcNow;
            transfer.ConditionReturned = "Damaged";
            transfer.Remarks = remarks;
            _transferRepo.Update(transfer);

            var stock = await _stockRepo.GetByItemIdAsync(transfer.ItemId);
            if (stock != null)
            {
                stock.AssignedQuantity -= transfer.Quantity;
                stock.BrokenQuantity += transfer.Quantity;
                stock.RestockNeeded = stock.AvailableQuantity <= stock.MinimumThreshold;
                stock.LastUpdated = DateTime.UtcNow;
                _stockRepo.Update(stock);
            }

            await _transferRepo.SaveChangesAsync();
            return (true, "Damage reported successfully.");
        }
    }
}

