using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels.Vendor
{
    public class VendorCreateViewModel
    {
        [Required(ErrorMessage = "Vendor Name is required")]
        [StringLength(200)]
        [Display(Name = "Vendor Name")]
        public string VendorName { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Contact Person")]
        public string? ContactPerson { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(100)]
        [Display(Name = "Registration No")]
        public string? RegistrationNo { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Active";
    }

    public class VendorEditViewModel : VendorCreateViewModel
    {
        public Guid VendorId { get; set; }
    }
}
