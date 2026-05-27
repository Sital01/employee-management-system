using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public interface IDashboardService
    {
        Task<AdminDashboardData> GetAdminDashboardDataAsync();
        Task<UserDashboardData> GetUserDashboardDataAsync(string userId);
    }

    public class AdminDashboardData
    {
        public int TotalEmployees { get; set; }
        public int TotalVendors { get; set; }
        public int TotalItems { get; set; }
        public int TotalAssignedAssets { get; set; }
        public int LowStockCount { get; set; }
        public int PendingRequests { get; set; }
        public int BrokenItems { get; set; }
        public List<ChartData> StockChartData { get; set; } = new();
        public List<ChartData> VendorSupplyData { get; set; } = new();
        public List<ChartData> MonthlyTransferData { get; set; } = new();
    }

    public class UserDashboardData
    {
        public int MyAssets { get; set; }
        public int PendingRequests { get; set; }
        public int ReturnDue { get; set; }
    }

    public class ChartData
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    public class DashboardService : IDashboardService
    {
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IVendorRepository _vendorRepo;
        private readonly IItemRepository _itemRepo;
        private readonly ITransferRepository _transferRepo;
        private readonly IStockRepository _stockRepo;
        private readonly IItemRequestRepository _requestRepo;

        public DashboardService(IEmployeeRepository employeeRepo, IVendorRepository vendorRepo,
            IItemRepository itemRepo, ITransferRepository transferRepo, IStockRepository stockRepo,
            IItemRequestRepository requestRepo)
        {
            _employeeRepo = employeeRepo;
            _vendorRepo = vendorRepo;
            _itemRepo = itemRepo;
            _transferRepo = transferRepo;
            _stockRepo = stockRepo;
            _requestRepo = requestRepo;
        }

        public async Task<AdminDashboardData> GetAdminDashboardDataAsync()
        {
            var data = new AdminDashboardData
            {
                TotalEmployees = await _employeeRepo.CountAsync(),
                TotalVendors = await _vendorRepo.CountAsync(),
                TotalItems = await _itemRepo.CountAsync(),
                TotalAssignedAssets = await _transferRepo.CountAsync(t => t.Status == "Assigned"),
                PendingRequests = await _requestRepo.GetPendingCountAsync(),
            };

            var lowStock = await _stockRepo.GetLowStockAsync();
            data.LowStockCount = lowStock.Count();

            var allStock = await _stockRepo.GetAllWithItemAsync();
            data.BrokenItems = allStock.Sum(s => s.BrokenQuantity);

            // Stock chart data (top 10 items by quantity)
            data.StockChartData = allStock.Take(10).Select(s => new ChartData
            {
                Label = s.Item?.ItemName ?? "Unknown",
                Value = s.AvailableQuantity
            }).ToList();

            // Vendor supply chart
            var vendors = await _vendorRepo.GetAllWithItemsAsync();
            data.VendorSupplyData = vendors.Take(10).Select(v => new ChartData
            {
                Label = v.VendorName,
                Value = v.Items.Count
            }).ToList();

            // Monthly transfer data (last 6 months)
            var transfers = await _transferRepo.GetAllWithIncludesAsync();
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            data.MonthlyTransferData = transfers
                .Where(t => t.TransferDate >= sixMonthsAgo)
                .GroupBy(t => t.TransferDate.ToString("MMM yyyy"))
                .Select(g => new ChartData { Label = g.Key, Value = g.Count() })
                .ToList();

            return data;
        }

        public async Task<UserDashboardData> GetUserDashboardDataAsync(string userId)
        {
            var employee = await _employeeRepo.GetByUserIdAsync(userId);
            var data = new UserDashboardData();

            if (employee != null)
            {
                data.MyAssets = employee.Transfers.Count(t => t.Status == "Assigned");
                data.PendingRequests = employee.ItemRequests.Count(ir => ir.Status == "Pending");
                data.ReturnDue = employee.Transfers.Count(t =>
                    t.Status == "Assigned" && t.ExpectedReturnDate != null && t.ExpectedReturnDate <= DateTime.UtcNow.AddDays(7));
            }

            return data;
        }
    }
}
