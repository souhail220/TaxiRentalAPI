using TaxiRentalAPI.Models;
using Microsoft.EntityFrameworkCore;
using TaxiRentalAPI.Models.CarModels;
using TaxiRentalAPI.DTO;

namespace TaxiRentalAPI.DataContext
{
    public class APIContext : DbContext
    {
        public APIContext(DbContextOptions<APIContext> options) : base(options){}

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<CarModel> CarModels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .Property(u => u.RoleName)
                .HasConversion<string>();

            // Seed roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = RoleName.Admin },
                new Role { RoleId = 2, RoleName = RoleName.Customer },
                new Role { RoleId = 3, RoleName = RoleName.Owner }
            );

            modelBuilder.Entity<CarModel>()
                .HasIndex(u => u.Name)
                .IsUnique();
        }

    }
}
