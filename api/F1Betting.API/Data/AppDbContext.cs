using F1Betting.API.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Betting.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Race> Races => Set<Race>();
    public DbSet<RaceDriver> RaceDrivers => Set<RaceDriver>();
    public DbSet<Bet> Bets => Set<Bet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RaceDriver>()
            .HasKey(rd => new { rd.RaceId, rd.DriverId });

        modelBuilder.Entity<RaceDriver>()
            .HasOne(rd => rd.Race)
            .WithMany(r => r.RaceDrivers)
            .HasForeignKey(rd => rd.RaceId);

        modelBuilder.Entity<RaceDriver>()
            .HasOne(rd => rd.Driver)
            .WithMany(d => d.RaceDrivers)
            .HasForeignKey(rd => rd.DriverId);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bet>()
            .Property(b => b.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bet>()
            .Property(b => b.Odds)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Bet>()
            .Property(b => b.PotentialPayout)
            .HasPrecision(18, 2);

        modelBuilder.Entity<RaceDriver>()
            .Property(rd => rd.Odds)
            .HasPrecision(10, 2);
    }
}
