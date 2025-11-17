using System.ComponentModel.DataAnnotations;

namespace CarBuildPlanner.Models
{
    /// <summary>
    /// Represents an individual part that can be added to builds.
    /// </summary>
    public class Part
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(0, 1000000)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required, StringLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        [Url]
        public string? ImageUrl { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public ICollection<BuildPart>? BuildParts { get; set; }
    }
}
