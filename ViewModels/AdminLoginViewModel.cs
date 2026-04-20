using System.ComponentModel.DataAnnotations;

namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel used for Admin login form.</summary>
    public class AdminLoginViewModel
    {
        [Required, EmailAddress, Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
