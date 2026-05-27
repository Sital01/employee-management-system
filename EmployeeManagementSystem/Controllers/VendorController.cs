using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels.Vendor;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VendorController : Controller
    {
        private readonly IVendorService _service;

        public VendorController(IVendorService service)
        {
            _service = service;
        }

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
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VendorCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var vendor = new Vendor
            {
                VendorName = model.VendorName,
                ContactPerson = model.ContactPerson,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                RegistrationNo = model.RegistrationNo,
                Status = model.Status
            };

            await _service.CreateAsync(vendor);
            TempData["Success"] = "Vendor created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var vendor = await _service.GetByIdAsync(id);
            if (vendor == null) return NotFound();

            return View(new VendorEditViewModel
            {
                VendorId = vendor.VendorId,
                VendorName = vendor.VendorName,
                ContactPerson = vendor.ContactPerson,
                Email = vendor.Email,
                Phone = vendor.Phone,
                Address = vendor.Address,
                RegistrationNo = vendor.RegistrationNo,
                Status = vendor.Status
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VendorEditViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var vendor = await _service.GetByIdAsync(model.VendorId);
            if (vendor == null) return NotFound();

            vendor.VendorName = model.VendorName;
            vendor.ContactPerson = model.ContactPerson;
            vendor.Email = model.Email;
            vendor.Phone = model.Phone;
            vendor.Address = model.Address;
            vendor.RegistrationNo = model.RegistrationNo;
            vendor.Status = model.Status;

            await _service.UpdateAsync(vendor);
            TempData["Success"] = "Vendor updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.SoftDeleteAsync(id);
            TempData["Success"] = "Vendor deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}

