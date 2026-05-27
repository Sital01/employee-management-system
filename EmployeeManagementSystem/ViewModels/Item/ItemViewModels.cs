using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels.Item
{
    public class ItemCreateViewModel
    {
        [Required(ErrorMessage = "Vendor is required")]
        [Display(Name = "Vendor")]
        public Guid VendorId { get; set; }

        [Required(ErrorMessage = "Item Name is required")]
        [StringLength(200)]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Total Quantity must be at least 1")]
        [Display(Name = "Total Quantity")]
        public int TotalQuantity { get; set; }

        [Display(Name = "Reorder Level")]
        public int ReorderLevel { get; set; } = 5;

        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        public DateTime? PurchaseDate { get; set; }

        [Display(Name = "Warranty Expiry")]
        [DataType(DataType.Date)]
        public DateTime? WarrantyExpiry { get; set; }

        [Display(Name = "Image")]
        public IFormFile? ImageFile { get; set; }

        public string Status { get; set; } = "Available";

        public List<SelectListItem> Vendors { get; set; } = new();
    }

    public class ItemEditViewModel : ItemCreateViewModel
    {
        public Guid ItemId { get; set; }
        public string? ExistingImagePath { get; set; }
        public int AvailableQuantity { get; set; }
    }
}
