using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITMCollege.Models
{
    /// <summary>Sports achievement details linked to a Student application.</summary>
    public class SportsDetail
    {
        [Key]
        public int SportsDetailId { get; set; }

        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Display(Name = "Sport Name")]
        public string SportName { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        [Display(Name = "Achievement")]
        public string Achievement { get; set; } = string.Empty;

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
    }
}
