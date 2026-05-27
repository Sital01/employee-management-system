using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StockController : Controller
    {
        private readonly IStockService _service;

        public StockController(IStockService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var stocks = await _service.GetAllWithItemAsync();
            return View(stocks);
        }

        public async Task<IActionResult> LowStock()
        {
            var lowStocks = await _service.GetLowStockAsync();
            return View(lowStocks);
        }
    }
}
