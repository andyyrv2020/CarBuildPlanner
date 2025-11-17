using CarBuildPlanner.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarBuildPlanner.ViewModels
{
    public class PartIndexViewModel
    {
        public IEnumerable<Part> Parts { get; set; } = Enumerable.Empty<Part>();
        public IEnumerable<string> Categories { get; set; } = Enumerable.Empty<string>();
        public string? SelectedCategory { get; set; }
        public string? SortOrder { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
    }

    public class BuildDetailsViewModel
    {
        public Build Build { get; set; } = new Build();
        public IEnumerable<BuildPart> BuildParts { get; set; } = Enumerable.Empty<BuildPart>();
        public SelectList PartOptions { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());
    }

    public class DashboardViewModel
    {
        public int CarCount { get; set; }
        public int PartCount { get; set; }
        public int BuildCount { get; set; }
        public IEnumerable<Build> RecentBuilds { get; set; } = Enumerable.Empty<Build>();
    }
}
