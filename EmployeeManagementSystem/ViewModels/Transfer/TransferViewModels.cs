using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels.Transfer
{
    public class TransferCreateViewModel
    {
        [Required(ErrorMessage = "Employee is required")]
        [Display(Name = "Employee")]
        public Guid EmployeeId { get; set; }

        [Required(ErrorMessage = "Item is required")]
        [Display(Name = "Item")]
        public Guid ItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Condition")]
        public string ConditionGiven { get; set; } = "New";

        [Display(Name = "Expected Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ExpectedReturnDate { get; set; }

        [Required]
        [Display(Name = "Transfer Date")]
        [DataType(DataType.Date)]
        public DateTime TransferDate { get; set; } = DateTime.Today;

        [StringLength(500)]
        public string? Remarks { get; set; }

        public List<SelectListItem> Employees { get; set; } = new();
        public List<SelectListItem> Items { get; set; } = new();
    }

    public class TransferReturnViewModel
    {
        public Guid TransferId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ItemName { get; set; }
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Condition is required")]
        [Display(Name = "Condition Returned")]
        public string ConditionReturned { get; set; } = "Good";

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}
