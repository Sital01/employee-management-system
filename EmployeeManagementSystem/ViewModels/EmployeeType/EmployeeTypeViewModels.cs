using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels.EmployeeType
{
    public class EmployeeTypeCreateViewModel
    {
        [Required(ErrorMessage = "Type Name is required")]
        [StringLength(100)]
        [Display(Name = "Type Name")]
        public string TypeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }

    public class EmployeeTypeEditViewModel : EmployeeTypeCreateViewModel
    {
        public Guid EmployeeTypeId { get; set; }
    }
}
