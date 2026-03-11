using Microsoft.EntityFrameworkCore;
using static A4_Full_Crud_App.Models.CarItem;

namespace A4_Full_Crud_App.Models
{
    public class CarDbContext : DbContext
    {
        public CarDbContext(DbContextOptions<CarDbContext> options)
            : base(options)
        {
        }

        public DbSet<CarItem> Cars => Set<CarItem>();
        public DbSet<CarUser> Users => Set<CarUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CarItem>().ToTable("CarItem");
            modelBuilder.Entity<CarUser>().ToTable("CarUser");
        }
    }
    
}
