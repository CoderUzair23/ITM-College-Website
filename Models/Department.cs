using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>College department entity.</summary>
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        // Navigation
        public ICollection<Faculty> Faculties { get; set; } = new List<Faculty>();
    }
}
