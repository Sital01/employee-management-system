using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models.Entities
{
    public class Vendor
    {
        [Key]
        public Guid VendorId { get; set; } = Guid.NewGuid();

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

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Inactive

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
