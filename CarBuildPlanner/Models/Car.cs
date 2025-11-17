using System.ComponentModel.DataAnnotations;

namespace CarBuildPlanner.Models
{
    /// <summary>
    /// Represents a car that can be used as the base for a custom build.
    /// </summary>
    public class Car
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Make { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100)]
        public int Year { get; set; }

        [Required, StringLength(100)]
        public string Engine { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        [Url]
        public string? ImageUrl { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public ICollection<Build>? Builds { get; set; }
    }
}
