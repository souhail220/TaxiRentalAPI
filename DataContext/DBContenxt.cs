using TaxiRentalAPI.Models;
using Microsoft.EntityFrameworkCore;
using TaxiRentalAPI.Models.CarModels;
using TaxiRentalAPI.DTO;
using TaxiRentalAPI.Models.BookingModels;

namespace TaxiRentalAPI.DataContext
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options){}

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<CarRegion> CarRegions { get; set; }
        public DbSet<CarModel> CarModels { get; set; }
        public DbSet<Booking> bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureUser(modelBuilder);
            ConfigureRole(modelBuilder);
            ConfigureCar(modelBuilder);
            ConfigureRegion(modelBuilder);
            ConfigureCarModel(modelBuilder);
            ConfigureBookingModel(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.UserRole)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
        .       OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.OwnedCars)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureRole(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>()
                .Property(u => u.RoleName)
                .HasConversion<string>();

            // Seed roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = RoleName.Admin },
                new Role { RoleId = 2, RoleName = RoleName.Customer },
                new Role { RoleId = 3, RoleName = RoleName.Owner }
            );
        }

        private void ConfigureCar(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>()
                .HasIndex(c => c.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .HasOne(c => c.User)
                .WithMany(u => u.OwnedCars)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Model)
                .WithMany()
                .HasForeignKey(c => c.ModelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Car>()
                .HasMany(c => c.Bookings)
                .WithOne(b => b.Car)
                .HasForeignKey(b => b.CarId);
        }

        private void ConfigureRegion(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Region>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<CarRegion>()
                .HasKey(cr => new { cr.CarId, cr.RegionId });

            modelBuilder.Entity<CarRegion>()
                .HasOne(cr => cr.Car)
                .WithMany(cr => cr.CarRegions)
                .HasForeignKey(cr => cr.CarId);

            modelBuilder.Entity<CarRegion>()
                .HasOne(cr => cr.Region)
                .WithMany()
                .HasForeignKey(cr => cr.RegionId);

            modelBuilder.Entity<Region>().HasData(
                new Region { Id = 1, Name = "Tunis" },
                new Region { Id = 2, Name = "Grand Tunis" },
                new Region { Id = 3, Name = "Sousse" }
            );
        }

        private void ConfigureCarModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CarModel>()
                .HasIndex(u => u.Name)
                .IsUnique();
        }

        private void ConfigureBookingModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>()
                .Property(u => u.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasOne(b => b.Car)
                      .WithMany(c => c.Bookings)
                      .HasForeignKey(b => b.CarId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.User)
                        .WithMany()
                        .HasForeignKey(b => b.UserId)
                        .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
