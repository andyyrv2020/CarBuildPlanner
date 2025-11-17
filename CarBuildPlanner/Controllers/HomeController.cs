using CarBuildPlanner.Data;
using CarBuildPlanner.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarBuildPlanner.Controllers
{
    /// <summary>
    /// Provides the dashboard landing page.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Shows a dashboard with quick metrics and recent builds.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                CarCount = await _context.Cars.CountAsync(),
                PartCount = await _context.Parts.CountAsync(),
                BuildCount = await _context.Builds.CountAsync(),
                RecentBuilds = await _context.Builds
                    .Include(b => b.Car)
                    .OrderByDescending(b => b.Id)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}
