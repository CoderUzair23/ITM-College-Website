using System.ComponentModel.DataAnnotations;

namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel for the user feedback form.</summary>
    public class FeedbackViewModel
    {
        [Required, MaxLength(100), Display(Name = "Your Name")]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(150), EmailAddress, Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required, Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;
    }
}
