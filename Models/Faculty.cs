using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITMCollege.Models
{
    /// <summary>Faculty member entity belonging to a Department.</summary>
    public class Faculty
    {
        [Key]
        public int FacultyId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Designation { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Qualification { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [MaxLength(300)]
        [Display(Name = "Profile Image")]
        public string ProfileImage { get; set; } = "/images/faculty/default.png";

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
    }
}
