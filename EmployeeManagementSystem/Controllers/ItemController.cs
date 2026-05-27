using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels.Item;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ItemController : Controller
    {
        private readonly IItemService _service;
        private readonly IVendorService _vendorService;
        private readonly IWebHostEnvironment _env;

        public ItemController(IItemService service, IVendorService vendorService, IWebHostEnvironment env)
        {
            _service = service;
            _vendorService = vendorService;
            _env = env;
        }

        [AllowAnonymous]
        [Authorize]
        public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
        {
            var items = await _service.SearchAsync(search, page, pageSize);
            var total = await _service.GetTotalCountAsync(search);

            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ItemCreateViewModel();
            await PopulateVendors(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateVendors(model);
                return View(model);
            }

            var item = new Item
            {
                VendorId = model.VendorId,
                ItemName = model.ItemName,
                Category = model.Category,
                Description = model.Description,
                UnitPrice = model.UnitPrice,
                TotalQuantity = model.TotalQuantity,
                ReorderLevel = model.ReorderLevel,
                PurchaseDate = model.PurchaseDate,
                WarrantyExpiry = model.WarrantyExpiry,
                Status = model.Status
            };

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                item.ImagePath = await SaveImage(model.ImageFile);
            }

            await _service.CreateAsync(item);
            TempData["Success"] = "Item created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            var model = new ItemEditViewModel
            {
                ItemId = item.ItemId,
                VendorId = item.VendorId,
                ItemName = item.ItemName,
                Category = item.Category,
                Description = item.Description,
                UnitPrice = item.UnitPrice,
                TotalQuantity = item.TotalQuantity,
                AvailableQuantity = item.AvailableQuantity,
                ReorderLevel = item.ReorderLevel,
                PurchaseDate = item.PurchaseDate,
                WarrantyExpiry = item.WarrantyExpiry,
                Status = item.Status,
                ExistingImagePath = item.ImagePath
            };

            await PopulateVendors(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ItemEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateVendors(model);
                return View(model);
            }

            var item = await _service.GetByIdAsync(model.ItemId);
            if (item == null) return NotFound();

            item.VendorId = model.VendorId;
            item.ItemName = model.ItemName;
            item.Category = model.Category;
            item.Description = model.Description;
            item.UnitPrice = model.UnitPrice;
            item.TotalQuantity = model.TotalQuantity;
            item.ReorderLevel = model.ReorderLevel;
            item.PurchaseDate = model.PurchaseDate;
            item.WarrantyExpiry = model.WarrantyExpiry;
            item.Status = model.Status;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                item.ImagePath = await SaveImage(model.ImageFile);
            }

            await _service.UpdateAsync(item);
            TempData["Success"] = "Item updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var item = await _service.GetByIdWithIncludesAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.SoftDeleteAsync(id);
            TempData["Success"] = "Item deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateVendors(ItemCreateViewModel model)
        {
            var vendors = await _vendorService.GetAllAsync();
            model.Vendors = vendors.Select(v => new SelectListItem
            {
                Value = v.VendorId.ToString(),
                Text = v.VendorName
            }).ToList();
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "items");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return "/images/items/" + uniqueName;
        }
    }
}
