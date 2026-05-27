using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels.EmployeeType;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeTypesController : Controller
    {
        private readonly IEmployeeTypeService _service;
        public EmployeeTypesController(IEmployeeTypeService service)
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
        public async Task<IActionResult> Create(EmployeeTypeCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var entity = new Models.Entities.EmployeeType
            {
                TypeName = model.TypeName,
                Description = model.Description
            };

            await _service.CreateAsync(entity);

            TempData["Success"] = "Employee Type created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var model = new EmployeeTypeEditViewModel
            {
                EmployeeTypeId = entity.EmployeeTypeId,
                TypeName = entity.TypeName,
                Description = entity.Description
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeTypeEditViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var entity = await _service.GetByIdAsync(model.EmployeeTypeId);
            if (entity == null) return NotFound();

            entity.TypeName = model.TypeName;
            entity.Description = model.Description;
            await _service.UpdateAsync(entity);


            TempData["Success"] = "Employee Type updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.SoftDeleteAsync(id);

            TempData["Success"] = "Employee Type deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
