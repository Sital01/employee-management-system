using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels.Employee
{
    public class EmployeeCreateViewModel
    {
        [Required(ErrorMessage = "Employee Type is required")]
        [Display(Name = "Employee Type")]
        public Guid EmployeeTypeId { get; set; }

        public string? UserId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(50)]
        [Display(Name = "Company ID")]
        public string? CompanyId { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required")]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "Salary")]
        public decimal Salary { get; set; }

        [Required]
        [Display(Name = "Joining Date")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; } = DateTime.Today;

        [Display(Name = "Profile Picture")]
        public IFormFile? ProfilePictureFile { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Active";

        // Dropdown lists
        public List<SelectListItem> EmployeeTypes { get; set; } = new();
        public List<SelectListItem> Users { get; set; } = new();
    }

    public class EmployeeEditViewModel : EmployeeCreateViewModel
    {
        public Guid EmployeeId { get; set; }
        public string? ExistingProfilePicture { get; set; }
    }

    public class EmployeeListViewModel
    {
        public Guid EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? CompanyId { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? EmployeeTypeName { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; }
        public DateTime JoiningDate { get; set; }
    }
}
