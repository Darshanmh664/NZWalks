using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTOs
{
    public class UpdateWalkDto
    {
        [Required]
        [MaxLength(100, ErrorMessage = "Code has to be minimum of 3")]
        public string Name { get; set; }
        [Required]
        [MaxLength(1000, ErrorMessage = "Code has to be minimum of 3")]
        public string Description { get; set; }
        [Required]
        [Range(0, 50, ErrorMessage = "Lenghth should be in range 0 to 50")]
        public double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }
        [Required]
        public Guid RegionId { get; set; }
        [Required]
        public Guid DifficultyId { get; set; }
    }
}
