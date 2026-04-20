using System.ComponentModel.DataAnnotations;

namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel for student portal registration.</summary>
    public class RegisteredStudentViewModel
    {
        [Required, MaxLength(50), Display(Name = "Student Registration ID")]
        public string RegistrationId { get; set; } = string.Empty;

        [Required, MaxLength(100), Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(150), EmailAddress, Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(15), Phone, Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;
    }
}
