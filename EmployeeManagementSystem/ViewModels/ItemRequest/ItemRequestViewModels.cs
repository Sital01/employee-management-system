using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels.ItemRequest
{
    public class ItemRequestCreateViewModel
    {
        [Required(ErrorMessage = "Item is required")]
        [Display(Name = "Item")]
        public Guid ItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        [StringLength(500)]
        public string? Reason { get; set; }

        [Required(ErrorMessage = "Required date is required")]
        [Display(Name = "Required Date")]
        [DataType(DataType.Date)]
        public DateTime RequiredDate { get; set; } = DateTime.Today.AddDays(1);

        public List<SelectListItem> Items { get; set; } = new();
    }

    public class ItemRequestProcessViewModel
    {
        public Guid RequestId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ItemName { get; set; }
        public int Quantity { get; set; }
        public string? Reason { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? RequiredDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Admin Remarks")]
        public string? AdminRemarks { get; set; }
    }
}
