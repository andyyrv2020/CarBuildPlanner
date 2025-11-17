using CarBuildPlanner.Data;
using CarBuildPlanner.Models;
using CarBuildPlanner.Services;
using CarBuildPlanner.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarBuildPlanner.Controllers
{
    /// <summary>
    /// Manages CRUD operations for builds and orchestrates part assignments.
    /// </summary>
    public class BuildController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BuildService _buildService;

        public BuildController(ApplicationDbContext context, BuildService buildService)
        {
            _context = context;
            _buildService = buildService;
        }

        /// <summary>
        /// Lists all builds with their associated cars.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var builds = await _context.Builds.Include(b => b.Car).ToListAsync();
            return View(builds);
        }

        /// <summary>
        /// Shows details for a build including parts and pricing.
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var build = await _context.Builds
                .Include(b => b.Car)
                .Include(b => b.BuildParts)!
                .ThenInclude(bp => bp.Part)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (build == null)
            {
                return NotFound();
            }

            var availableParts = await _context.Parts
                .OrderBy(p => p.Name)
                .ToListAsync();

            var viewModel = new BuildDetailsViewModel
            {
                Build = build,
                BuildParts = build.BuildParts ?? Enumerable.Empty<BuildPart>(),
                PartOptions = new SelectList(availableParts, "Id", "Name")
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateCarsDropDown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CarId,Name,TotalPrice,Notes")] Build build)
        {
            if (ModelState.IsValid)
            {
                build.TotalPrice = 0;
                _context.Add(build);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await PopulateCarsDropDown(build.CarId);
            return View(build);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var build = await _context.Builds.FindAsync(id);
            if (build == null)
            {
                return NotFound();
            }
            await PopulateCarsDropDown(build.CarId);
            return View(build);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CarId,Name,TotalPrice,Notes")] Build build)
        {
            if (id != build.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(build);
                    await _context.SaveChangesAsync();
                    await _buildService.RecalculatePriceAsync(build.Id);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BuildExists(build.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateCarsDropDown(build.CarId);
            return View(build);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var build = await _context.Builds
                .Include(b => b.Car)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (build == null)
            {
                return NotFound();
            }

            return View(build);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var build = await _context.Builds.FindAsync(id);
            if (build != null)
            {
                _context.Builds.Remove(build);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPart(int buildId, int partId)
        {
            await _buildService.AddPartToBuildAsync(buildId, partId);
            return RedirectToAction(nameof(Details), new { id = buildId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePart(int buildPartId, int buildId)
        {
            await _buildService.RemovePartFromBuildAsync(buildPartId);
            return RedirectToAction(nameof(Details), new { id = buildId });
        }

        private async Task PopulateCarsDropDown(int? selectedId = null)
        {
            var cars = await _context.Cars
                .OrderBy(c => c.Make)
                .ThenBy(c => c.Model)
                .ToListAsync();
            ViewBag.CarId = new SelectList(cars, "Id", "Model", selectedId);
        }

        private bool BuildExists(int id)
        {
            return _context.Builds.Any(e => e.Id == id);
        }
    }
}
