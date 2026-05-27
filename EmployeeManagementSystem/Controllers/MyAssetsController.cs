using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "User")]
    public class MyAssetsController : Controller
    {
        private readonly ITransferService _transferService;
        private readonly IEmployeeService _employeeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public MyAssetsController(ITransferService transferService, IEmployeeService employeeService, UserManager<ApplicationUser> userManager)
        {
            _transferService = transferService;
            _employeeService = employeeService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var employee = await _employeeService.GetByUserIdAsync(user!.Id);
            if (employee == null)
            {
                ViewBag.EmployeeStatus = "Not Linked";
                return View(new List<Transfer>());
            }

            var transfers = await _transferService.GetByEmployeeIdAsync(employee.EmployeeId);
            ViewBag.EmployeeStatus = employee.Status;
            return View(transfers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnItem(Guid transferId, string? remarks)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _transferService.ReturnItemAsync(transferId, "Good", remarks);

            if (result.Success)
            {                TempData["Success"] = result.Message;
            }
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportDamage(Guid transferId, string? remarks)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _transferService.ReportDamagedAsync(transferId, remarks);

            if (result.Success)
            {                TempData["Success"] = result.Message;
            }
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }
    }
}

