using CarBuildPlanner.Data;
using CarBuildPlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace CarBuildPlanner.Services
{
    /// <summary>
    /// Encapsulates build-related domain logic like managing build parts and pricing.
    /// </summary>
    public class BuildService
    {
        private readonly ApplicationDbContext _context;

        public BuildService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a part to a build and recalculates the total price.
        /// </summary>
        public async Task AddPartToBuildAsync(int buildId, int partId)
        {
            var buildExists = await _context.Builds.AnyAsync(b => b.Id == buildId);
            if (!buildExists)
            {
                throw new InvalidOperationException("Build not found.");
            }

            var partExists = await _context.Parts.AnyAsync(p => p.Id == partId);
            if (!partExists)
            {
                throw new InvalidOperationException("Part not found.");
            }

            var buildPart = new BuildPart
            {
                BuildId = buildId,
                PartId = partId
            };

            _context.BuildParts.Add(buildPart);
            await _context.SaveChangesAsync();
            await RecalculatePriceAsync(buildId);
        }

        /// <summary>
        /// Removes the specified build part and recalculates the total price.
        /// </summary>
        public async Task RemovePartFromBuildAsync(int buildPartId)
        {
            var buildPart = await _context.BuildParts.FindAsync(buildPartId);
            if (buildPart == null)
            {
                return;
            }

            var buildId = buildPart.BuildId;
            _context.BuildParts.Remove(buildPart);
            await _context.SaveChangesAsync();
            await RecalculatePriceAsync(buildId);
        }

        /// <summary>
        /// Updates the total price of a build based on the sum of its parts.
        /// </summary>
        public async Task RecalculatePriceAsync(int buildId)
        {
            var build = await _context.Builds
                .Include(b => b.BuildParts)!
                .ThenInclude(bp => bp.Part)
                .FirstOrDefaultAsync(b => b.Id == buildId);

            if (build == null)
            {
                return;
            }

            build.TotalPrice = build.BuildParts?.Sum(bp => bp.Part?.Price ?? 0) ?? 0;
            _context.Builds.Update(build);
            await _context.SaveChangesAsync();
        }
    }
}
