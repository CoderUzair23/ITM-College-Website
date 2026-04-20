using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>Student admission application entity.</summary>
    public class Student
    {
        [Key]
        public string StudentId { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Display(Name = "Father's Name")]
        public string FatherName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Display(Name = "Mother's Name")]
        public string MotherName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required, MaxLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        [Display(Name = "Residential Address")]
        public string ResidentialAddress { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        [Display(Name = "Permanent Address")]
        public string PermanentAddress { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Display(Name = "Admission For (Stream/Field)")]
        public string AdmissionFor { get; set; } = string.Empty;

        [Required]
        public AdmissionStatus Status { get; set; } = AdmissionStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public AcademicRecord? AcademicRecord { get; set; }
        public SportsDetail? SportsDetail { get; set; }
        public SubjectSelection? SubjectSelection { get; set; }
    }

    public enum AdmissionStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}
