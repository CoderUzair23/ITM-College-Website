using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITMCollege.Models
{
    /// <summary>Academic record linked to a Student admission application.</summary>
    public class AcademicRecord
    {
        [Key]
        public int AcademicRecordId { get; set; }

        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string University { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [Display(Name = "Enrollment Number")]
        public string EnrollmentNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Center { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Stream { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Field { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Marks Secured")]
        public decimal MarksSecured { get; set; }

        [Required]
        [Display(Name = "Out Of")]
        public decimal OutOf { get; set; }

        [Required, MaxLength(50)]
        [Display(Name = "Class Obtained")]
        public string ClassObtained { get; set; } = string.Empty;

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
    }
}
