using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>User feedback submission entity.</summary>
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}
