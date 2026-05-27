using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels.Employee;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _service;
        private readonly IEmployeeTypeService _typeService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(IEmployeeService service, IEmployeeTypeService typeService,
            UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _service = service;
            _typeService = typeService;
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
        {
            var employees = await _service.SearchAsync(search ?? "", page, pageSize);
            var total = await _service.GetTotalCountAsync(search);

            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            var list = employees.Select(e => new EmployeeListViewModel
            {
                EmployeeId = e.EmployeeId,
                FullName = e.FullName,
                Email = e.Email,
                Phone = e.Phone,
                CompanyId = e.CompanyId,
                Department = e.Department,
                Position = e.Position,
                EmployeeTypeName = e.EmployeeType?.TypeName,
                Status = e.Status,
                ProfilePicture = e.ProfilePicture,
                JoiningDate = e.JoiningDate
            }).ToList();

            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new EmployeeCreateViewModel();
            await PopulateDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model);
                return View(model);
            }

            var employee = new Employee
            {
                EmployeeTypeId = model.EmployeeTypeId,
                UserId = string.IsNullOrEmpty(model.UserId) ? null : model.UserId,
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                CompanyId = model.CompanyId,
                Address = model.Address,
                Department = model.Department,
                Position = model.Position,
                Salary = model.Salary,
                JoiningDate = model.JoiningDate,
                Status = model.Status
            };

            if (model.ProfilePictureFile != null && model.ProfilePictureFile.Length > 0)
            {
                employee.ProfilePicture = await SaveImage(model.ProfilePictureFile);
            }

            await _service.CreateAsync(employee);

            TempData["Success"] = "Employee created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var employee = await _service.GetByIdWithIncludesAsync(id);
            if (employee == null) return NotFound();

            var model = new EmployeeEditViewModel
            {
                EmployeeId = employee.EmployeeId,
                EmployeeTypeId = employee.EmployeeTypeId,
                UserId = employee.UserId,
                FullName = employee.FullName,
                Email = employee.Email,
                Phone = employee.Phone,
                CompanyId = employee.CompanyId,
                Address = employee.Address,
                Department = employee.Department,
                Position = employee.Position,
                Salary = employee.Salary,
                JoiningDate = employee.JoiningDate,
                Status = employee.Status,
                ExistingProfilePicture = employee.ProfilePicture
            };

            await PopulateDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model);
                return View(model);
            }

            var employee = await _service.GetByIdAsync(model.EmployeeId);
            if (employee == null) return NotFound();

            employee.EmployeeTypeId = model.EmployeeTypeId;
            employee.UserId = string.IsNullOrEmpty(model.UserId) ? null : model.UserId;
            employee.FullName = model.FullName;
            employee.Email = model.Email;
            employee.Phone = model.Phone;
            employee.CompanyId = model.CompanyId;
            employee.Address = model.Address;
            employee.Department = model.Department;
            employee.Position = model.Position;
            employee.Salary = model.Salary;
            employee.JoiningDate = model.JoiningDate;
            employee.Status = model.Status;

            if (model.ProfilePictureFile != null && model.ProfilePictureFile.Length > 0)
            {
                employee.ProfilePicture = await SaveImage(model.ProfilePictureFile);
            }

            await _service.UpdateAsync(employee);

            TempData["Success"] = "Employee updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var employee = await _service.GetByIdWithIncludesAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.SoftDeleteAsync(id);

            TempData["Success"] = "Employee deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(EmployeeCreateViewModel model)
        {
            var types = await _typeService.GetAllAsync();
            model.EmployeeTypes = types.Select(t => new SelectListItem
            {
                Value = t.EmployeeTypeId.ToString(),
                Text = t.TypeName
            }).ToList();

            var users = _userManager.Users.Where(u => u.IsActive).ToList();
            model.Users = users.Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = $"{u.FullName} ({u.Email})"
            }).ToList();
            model.Users.Insert(0, new SelectListItem { Value = "", Text = "-- Select User (Optional) --" });
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "employees");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return "/images/employees/" + uniqueName;
        }
    }
}
