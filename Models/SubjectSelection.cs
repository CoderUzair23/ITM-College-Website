using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITMCollege.Models
{
    /// <summary>Subject selection filled by Student after admission is accepted.</summary>
    public class SubjectSelection
    {
        [Key]
        public int SubjectSelectionId { get; set; }

        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Display(Name = "Specialized Subject")]
        public string SpecializedSubject { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Display(Name = "Optional Subject")]
        public string OptionalSubject { get; set; } = string.Empty;

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
    }
}
