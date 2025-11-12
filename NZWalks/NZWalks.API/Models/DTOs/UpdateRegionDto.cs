using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTOs
{
    public class UpdateRegionDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Code has to be minimum of 3")]
        [MaxLength(3, ErrorMessage = "Code has to be maximum of 3")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
