using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=TourBookingDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tour>().Property(t => t.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Tour>().Property(t => t.Destination).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Tour>().Property(t => t.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Tour>().Property(t => t.StartDate).HasColumnType("date");

            modelBuilder.Entity<Tour>()
                .HasIndex(t => new { t.Name, t.Destination, t.StartDate })
                .IsUnique();

            modelBuilder.Entity<Booking>().Property(b => b.CustomerName).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Booking>().Property(b => b.TotalPrice).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Tour)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TourId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.TourId, b.CustomerName })
                .IsUnique()
                .HasFilter("[Status] = 1");

            modelBuilder.Entity<User>().Property(u => u.FullName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<User>().Property(u => u.Email).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<User>().Property(u => u.PasswordHash).IsRequired().HasMaxLength(64);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
