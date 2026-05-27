using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models.Entities
{
    public class Stock
    {
        [Key]
        public Guid StockId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ItemId { get; set; }

        [Display(Name = "Total Quantity")]
        public int TotalQuantity { get; set; }

        [Display(Name = "Available Quantity")]
        public int AvailableQuantity { get; set; }

        [Display(Name = "Used Quantity")]
        public int UsedQuantity { get; set; }

        [Display(Name = "Broken Quantity")]
        public int BrokenQuantity { get; set; }

        [Display(Name = "Assigned Quantity")]
        public int AssignedQuantity { get; set; }

        [Display(Name = "Minimum Threshold")]
        public int MinimumThreshold { get; set; } = 5;

        [Display(Name = "Restock Needed")]
        public bool RestockNeeded { get; set; } = false;

        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("ItemId")]
        public Item? Item { get; set; }
    }
}
