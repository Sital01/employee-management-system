using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models.Entities
{
    public class EmployeeType
    {
        [Key]
        public Guid EmployeeTypeId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Type Name is required")]
        [StringLength(100)]
        [Display(Name = "Type Name")]
        public string TypeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
