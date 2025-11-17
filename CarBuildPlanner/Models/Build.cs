using System.ComponentModel.DataAnnotations;

namespace CarBuildPlanner.Models
{
    /// <summary>
    /// Represents a custom build that links a car with selected parts.
    /// </summary>
    public class Build
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Car")]
        public int CarId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        public decimal TotalPrice { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public Car? Car { get; set; }
        public ICollection<BuildPart>? BuildParts { get; set; }
    }
}
