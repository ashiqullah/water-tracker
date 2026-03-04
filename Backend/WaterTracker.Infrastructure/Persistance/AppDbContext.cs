using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WaterTracker.Domain.Entities;
using WaterTracker.Infrastructure.Identity;

namespace WaterTracker.Infrastructure.Persistance
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<WaterIntakeRecord> WaterIntakeRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<WaterIntakeRecord>(e => {
                e.HasKey(w => w.Id);
                e.Property(w => w.AmountMl).IsRequired();

                e.HasIndex(w => new { w.UserId, w.Date });
            });
        }
    }
}
