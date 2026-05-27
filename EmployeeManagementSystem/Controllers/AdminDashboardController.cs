using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public AdminDashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _dashboardService.GetAdminDashboardDataAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            var data = await _dashboardService.GetAdminDashboardDataAsync();
            return Json(new
            {
                stockChart = data.StockChartData,
                vendorChart = data.VendorSupplyData,
                transferChart = data.MonthlyTransferData
            });
        }
    }
}
