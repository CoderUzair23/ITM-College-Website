using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>College achievement or milestone entity.</summary>
    public class Achievement
    {
        [Key]
        public int AchievementId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
    }
}
