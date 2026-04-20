using System.ComponentModel.DataAnnotations;

namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel for subject selection after admission is accepted.</summary>
    public class SubjectSelectionViewModel
    {
        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required, MaxLength(150), Display(Name = "Specialized Subject")]
        public string SpecializedSubject { get; set; } = string.Empty;

        [Required, MaxLength(150), Display(Name = "Optional Subject")]
        public string OptionalSubject { get; set; } = string.Empty;
    }
}
