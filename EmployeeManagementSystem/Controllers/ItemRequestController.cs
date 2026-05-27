using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels.ItemRequest;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class ItemRequestController : Controller
    {
        private readonly IItemRequestService _service;
        private readonly IItemService _itemService;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeTypeService _employeeTypeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ItemRequestController(IItemRequestService service, IItemService itemService,
            IEmployeeService employeeService, IEmployeeTypeService employeeTypeService,
            UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _itemService = itemService;
            _employeeService = employeeService;
            _employeeTypeService = employeeTypeService;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var requests = await _service.GetAllWithIncludesAsync();
            return View(requests);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Pending()
        {
            var requests = await _service.GetPendingRequestsAsync();
            return View(requests);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(Guid id, string? adminRemarks)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _service.ApproveRequestAsync(id, user!.Id, adminRemarks);

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Pending));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(Guid id, string? adminRemarks)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _service.RejectRequestAsync(id, user!.Id, adminRemarks);

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Pending));
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> MyRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var employee = await GetOrCreateEmployeeAsync(user!);

            var requests = await _service.GetByEmployeeIdAsync(employee.EmployeeId);
            return View(requests);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ItemRequestCreateViewModel();
            var items = await _itemService.GetAllAsync();
            model.Items = items.Where(i => i.AvailableQuantity > 0).Select(i => new SelectListItem
            {
                Value = i.ItemId.ToString(),
                Text = $"{i.ItemName} (Available: {i.AvailableQuantity})"
            }).ToList();

            return View(model);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemRequestCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var item = await _itemService.GetByIdAsync(model.ItemId);
                if (item != null && model.Quantity > item.AvailableQuantity)
                {
                    ModelState.AddModelError("Quantity", $"Requested quantity ({model.Quantity}) exceeds available stock ({item.AvailableQuantity}).");
                }
            }

            if (!ModelState.IsValid)
            {
                var items = await _itemService.GetAllAsync();
                model.Items = items.Where(i => i.AvailableQuantity > 0).Select(i => new SelectListItem
                {
                    Value = i.ItemId.ToString(),
                    Text = $"{i.ItemName} (Available: {i.AvailableQuantity})"
                }).ToList();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            var employee = await GetOrCreateEmployeeAsync(user!);

            var request = new ItemRequest
            {
                EmployeeId = employee.EmployeeId,
                ItemId = model.ItemId,
                Quantity = model.Quantity,
                Reason = model.Reason,
                RequiredDate = model.RequiredDate
            };

            await _service.CreateRequestAsync(request);
            TempData["Success"] = "Request submitted successfully!";
            return RedirectToAction(nameof(MyRequests));
        }

        private async Task<Employee> GetOrCreateEmployeeAsync(ApplicationUser user)
        {
            var employee = await _employeeService.GetByUserIdAsync(user.Id);
            if (employee != null)
                return employee;

            var types = await _employeeTypeService.GetAllAsync();
            var defaultTypeId = types.FirstOrDefault()?.EmployeeTypeId ?? Guid.Empty;

            employee = new Employee
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Department = "TBD",
                Position = "TBD",
                Status = "Active",
                EmployeeTypeId = defaultTypeId
            };

            if (defaultTypeId != Guid.Empty)
            {
                await _employeeService.CreateAsync(employee);
            }

            return employee;
        }
    }
}
