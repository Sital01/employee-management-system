using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels.Transfer;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TransferController : Controller
    {
        private readonly ITransferService _service;
        private readonly IEmployeeService _employeeService;
        private readonly IItemService _itemService;

        public TransferController(ITransferService service, IEmployeeService employeeService,
            IItemService itemService)
        {
            _service = service;
            _employeeService = employeeService;
            _itemService = itemService;
        }

        public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
        {
            var transfers = await _service.SearchAsync(search, page, pageSize);
            var total = await _service.GetTotalCountAsync(search);

            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            return View(transfers);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new TransferCreateViewModel();
            await PopulateDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransferCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model);
                return View(model);
            }

            var transfer = new Transfer
            {
                EmployeeId = model.EmployeeId,
                ItemId = model.ItemId,
                Quantity = model.Quantity,
                ConditionGiven = model.ConditionGiven,
                TransferDate = model.TransferDate,
                ExpectedReturnDate = model.ExpectedReturnDate,
                Remarks = model.Remarks
            };

            var result = await _service.CreateTransferAsync(transfer);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                await PopulateDropdowns(model);
                return View(model);
            }
            TempData["Success"] = "Transfer created successfully! Stock updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Return(Guid id)
        {
            var transfer = await _service.GetByIdWithIncludesAsync(id);
            if (transfer == null) return NotFound();
            if (transfer.Status != "Assigned")
            {
                TempData["Error"] = "This item is not currently assigned.";
                return RedirectToAction(nameof(Index));
            }

            return View(new TransferReturnViewModel
            {
                TransferId = transfer.TransferId,
                EmployeeName = transfer.Employee?.FullName,
                ItemName = transfer.Item?.ItemName,
                Quantity = transfer.Quantity
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(TransferReturnViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _service.ReturnItemAsync(model.TransferId, model.ConditionReturned, model.Remarks);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }
            TempData["Success"] = "Item returned successfully! Stock updated";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportDamage(Guid id, string? remarks)
        {
            var result = await _service.ReportDamagedAsync(id, remarks);
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Damage reported. Item moved to broken stock.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var transfer = await _service.GetByIdWithIncludesAsync(id);
            if (transfer == null) return NotFound();
            return View(transfer);
        }

        private async Task PopulateDropdowns(TransferCreateViewModel model)
        {
            var employees = await _employeeService.GetAllAsync();
            model.Employees = employees.Select(e => new SelectListItem
            {
                Value = e.EmployeeId.ToString(),
                Text = e.FullName
            }).ToList();

            var items = await _itemService.GetAllAsync();
            model.Items = items.Where(i => i.AvailableQuantity > 0).Select(i => new SelectListItem
            {
                Value = i.ItemId.ToString(),
                Text = $"{i.ItemName} (Avail: {i.AvailableQuantity})"
            }).ToList();
        }
    }
}

