using ITMCollege.Models;
using System.ComponentModel.DataAnnotations;

namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel for Step 1 of online admission: personal + academic + sports details.</summary>
    public class AdmissionViewModel
    {
        // ── Personal Details ───────────────────────────────────────────────────
        [Required, MaxLength(100), Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100), Display(Name = "Father's Name")]
        public string FatherName { get; set; } = string.Empty;

        [Required, MaxLength(100), Display(Name = "Mother's Name")]
        public string MotherName { get; set; } = string.Empty;

        [Required, Display(Name = "Date of Birth"), DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required, MaxLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required, MaxLength(300), Display(Name = "Residential Address")]
        public string ResidentialAddress { get; set; } = string.Empty;

        [Required, MaxLength(300), Display(Name = "Permanent Address")]
        public string PermanentAddress { get; set; } = string.Empty;

        [Required, MaxLength(100), Display(Name = "Admission For (Stream/Field)")]
        public string AdmissionFor { get; set; } = string.Empty;

        // ── Academic Record ────────────────────────────────────────────────────
        [Required, MaxLength(150), Display(Name = "University")]
        public string University { get; set; } = string.Empty;

        [Required, MaxLength(50), Display(Name = "Enrollment Number")]
        public string EnrollmentNumber { get; set; } = string.Empty;

        [MaxLength(100), Display(Name = "Center")]
        public string Center { get; set; } = string.Empty;

        [Required, MaxLength(100), Display(Name = "Stream")]
        public string Stream { get; set; } = string.Empty;

        [Required, MaxLength(100), Display(Name = "Field")]
        public string Field { get; set; } = string.Empty;

        [Required, Range(0, 10000), Display(Name = "Marks Secured")]
        public decimal MarksSecured { get; set; }

        [Required, Range(1, 10000), Display(Name = "Out Of")]
        public decimal OutOf { get; set; }

        [Required, MaxLength(50), Display(Name = "Class Obtained")]
        public string ClassObtained { get; set; } = string.Empty;

        // ── Sports Details (Optional) ──────────────────────────────────────────
        [MaxLength(100), Display(Name = "Sport Name")]
        public string? SportName { get; set; }

        [MaxLength(300), Display(Name = "Achievement")]
        public string? SportAchievement { get; set; }
    }
}
