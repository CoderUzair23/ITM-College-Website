using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>Registered student portal account entity.</summary>
    public class RegisteredStudent
    {
        [Key]
        [MaxLength(50)]
        [Display(Name = "Registration ID")]
        public string RegistrationId { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        public bool IsRegistered { get; set; } = true;

        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}
