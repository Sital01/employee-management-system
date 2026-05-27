using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models.Entities
{
    public class Transfer
    {
        [Key]
        public Guid TransferId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public Guid ItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Transfer Date")]
        [DataType(DataType.Date)]
        public DateTime TransferDate { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        [Display(Name = "Condition Given")]
        public string ConditionGiven { get; set; } = "New"; // New, Good, Fair

        [Display(Name = "Expected Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ExpectedReturnDate { get; set; }

        [Display(Name = "Returned Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnedDate { get; set; }

        [StringLength(50)]
        [Display(Name = "Condition Returned")]
        public string? ConditionReturned { get; set; } // Good, Fair, Damaged, Broken

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Assigned"; // Assigned, Returned, Damaged

        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        [ForeignKey("ItemId")]
        public Item? Item { get; set; }
    }
}
