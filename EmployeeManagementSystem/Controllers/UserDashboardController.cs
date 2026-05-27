using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "User")]
    public class UserDashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmployeeService _employeeService;

        public UserDashboardController(IDashboardService dashboardService,
            UserManager<ApplicationUser> userManager, IEmployeeService employeeService)
        {
            _dashboardService = dashboardService;
            _userManager = userManager;
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var data = await _dashboardService.GetUserDashboardDataAsync(user.Id);
            var employee = await _employeeService.GetByUserIdAsync(user.Id);

            ViewBag.EmployeeName = employee?.FullName ?? user.FullName;
            ViewBag.ProfilePicture = employee?.ProfilePicture ?? user.ProfilePicture;
            return View(data);
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var employee = await _employeeService.GetByUserIdAsync(user.Id);
            ViewBag.User = user;
            return View(employee);
        }

        public async Task<IActionResult> AvailableItems([FromServices] IStockRepository stockRepo)
        {
            var availableStock = await stockRepo.GetAllWithItemAsync();
            return View(availableStock.Where(s => s.AvailableQuantity > 0).ToList());
        }
    }
}
