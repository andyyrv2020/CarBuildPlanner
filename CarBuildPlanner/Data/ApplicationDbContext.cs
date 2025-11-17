using CarBuildPlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace CarBuildPlanner.Data
{
    /// <summary>
    /// EF Core database context for the CarBuildPlanner application.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Part> Parts => Set<Part>();
        public DbSet<Build> Builds => Set<Build>();
        public DbSet<BuildPart> BuildParts => Set<BuildPart>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BuildPart>()
                .HasOne(bp => bp.Build)
                .WithMany(b => b.BuildParts!)
                .HasForeignKey(bp => bp.BuildId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BuildPart>()
                .HasOne(bp => bp.Part)
                .WithMany(p => p.BuildParts!)
                .HasForeignKey(bp => bp.PartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed demo data so the UI has content on first run.
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    Id = 1,
                    Make = "Nissan",
                    Model = "Skyline GT-R",
                    Year = 1999,
                    Engine = "RB26DETT",
                    ImageUrl = "https://images.unsplash.com/photo-1503736334956-4c8f8e92946d",
                    Description = "Legendary Japanese sports car with twin-turbo inline-six."
                },
                new Car
                {
                    Id = 2,
                    Make = "Ford",
                    Model = "Mustang",
                    Year = 2020,
                    Engine = "5.0L V8",
                    ImageUrl = "https://images.unsplash.com/photo-1503736334956-4c8f8e92946d",
                    Description = "Modern muscle car with iconic styling and performance."
                });

            modelBuilder.Entity<Part>().HasData(
                new Part
                {
                    Id = 1,
                    Name = "Performance Exhaust",
                    Category = "Exhaust",
                    Price = 1299.99m,
                    Manufacturer = "HKS",
                    ImageUrl = "https://images.unsplash.com/photo-1503736334956-4c8f8e92946d",
                    Description = "Stainless steel cat-back exhaust system."
                },
                new Part
                {
                    Id = 2,
                    Name = "Coilover Suspension",
                    Category = "Suspension",
                    Price = 1899.00m,
                    Manufacturer = "KW",
                    ImageUrl = "https://images.unsplash.com/photo-1503736334956-4c8f8e92946d",
                    Description = "Adjustable coilovers for street and track."
                },
                new Part
                {
                    Id = 3,
                    Name = "Cold Air Intake",
                    Category = "Engine",
                    Price = 399.99m,
                    Manufacturer = "AEM",
                    ImageUrl = "https://images.unsplash.com/photo-1503736334956-4c8f8e92946d",
                    Description = "High-flow intake kit for improved throttle response."
                },
                new Part
                {
                    Id = 4,
                    Name = "Big Brake Kit",
                    Category = "Brakes",
                    Price = 2499.50m,
                    Manufacturer = "Brembo",
                    ImageUrl = "https://images.unsplash.com/photo-1503736334956-4c8f8e92946d",
                    Description = "Front and rear brake upgrade with drilled rotors."
                });

            modelBuilder.Entity<Build>().HasData(
                new Build
                {
                    Id = 1,
                    CarId = 1,
                    Name = "Track Day GT-R",
                    TotalPrice = 5698.49m,
                    Notes = "A balanced setup focused on grip and reliability."
                });

            modelBuilder.Entity<BuildPart>().HasData(
                new BuildPart { Id = 1, BuildId = 1, PartId = 1 },
                new BuildPart { Id = 2, BuildId = 1, PartId = 2 },
                new BuildPart { Id = 3, BuildId = 1, PartId = 4 });
        }
    }
}
