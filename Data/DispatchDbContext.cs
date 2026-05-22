using EmergencyDispatch.Models;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatch.Data
{
    public class DispatchDbContext : DbContext
    {
        public DbSet<DispatchCenter> Centers  { get; set; } = null!;
        public DbSet<Vehicle>        Vehicles { get; set; } = null!;
        public DbSet<Hospital>       Hospitals { get; set; } = null!;

        public DispatchDbContext(DbContextOptions<DispatchDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<DispatchCenter>(e =>
            {
                e.HasKey(c => c.Id);
                e.OwnsOne(c => c.Location);
                e.HasMany(c => c.Vehicles)
                 .WithOne()
                 .HasForeignKey(v => v.CenterId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            model.Entity<Vehicle>(e =>
            {
                e.HasKey(v => v.Id);
                e.Property(v => v.Type).HasConversion<string>();
            });

            model.Entity<Hospital>(e =>
            {
                e.HasKey(h => h.Id);
                e.OwnsOne(h => h.Location);
                e.Property(h => h.PrimarySpecialty).HasConversion<string>();
            });
        }
    }
}
