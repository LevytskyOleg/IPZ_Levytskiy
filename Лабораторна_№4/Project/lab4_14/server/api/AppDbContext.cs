using lab4_14.Server.api.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_14.Server.api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Bonus> Bonuses => Set<Bonus>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Service>(e => e.HasIndex(s => s.Name).IsUnique());
        b.Entity<Booking>(e => e.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId));
        b.Entity<Review>(e => e.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId));
        b.Entity<Bonus>(e => e.HasIndex(x => x.ClientName).IsUnique());
    }
}
