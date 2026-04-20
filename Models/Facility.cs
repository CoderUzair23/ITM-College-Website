using System.ComponentModel.DataAnnotations;

namespace ITMCollege.Models
{
    /// <summary>College facility entity (e.g., Library, Hostel, Canteen).</summary>
    public class Facility
    {
        [Key]
        public int FacilityId { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Facility Name")]
        public string FacilityName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [MaxLength(300)]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
