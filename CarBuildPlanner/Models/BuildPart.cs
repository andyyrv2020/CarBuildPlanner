using System.ComponentModel.DataAnnotations;

namespace CarBuildPlanner.Models
{
    /// <summary>
    /// Join entity connecting builds and parts.
    /// </summary>
    public class BuildPart
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Build")]
        public int BuildId { get; set; }

        [Required]
        [Display(Name = "Part")]
        public int PartId { get; set; }

        public Build? Build { get; set; }
        public Part? Part { get; set; }
    }
}
