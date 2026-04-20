using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>Academic course offered by the college.</summary>
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Duration { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Eligibility { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
