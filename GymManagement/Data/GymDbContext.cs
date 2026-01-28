using Microsoft.EntityFrameworkCore;
using GymManagement.Models;

namespace GymManagement.Data
{
    /// <summary>
    /// Entity Framework Core database context for the Gym Management System.
    /// </summary>
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        // Entity sets for all models
        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<MembershipPlan> MembershipPlans { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; } = null!;
        public DbSet<SaleItem> SaleItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Member entity
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasIndex(m => m.Email);
                entity.HasIndex(m => m.Phone);
                
                entity.HasOne(m => m.MembershipPlan)
                    .WithMany(p => p.Members)
                    .HasForeignKey(m => m.MembershipPlanId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure MembershipPlan entity
            modelBuilder.Entity<MembershipPlan>(entity =>
            {
                entity.HasIndex(p => p.Name);
            });

            // Configure Payment entity
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasIndex(p => p.PaymentDate);
                
                entity.HasOne(p => p.Member)
                    .WithMany(m => m.Payments)
                    .HasForeignKey(p => p.MemberId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Attendance entity
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasIndex(a => a.CheckInTime);
                
                entity.HasOne(a => a.Member)
                    .WithMany(m => m.Attendances)
                    .HasForeignKey(a => a.MemberId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Admin entity
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasIndex(a => a.Username).IsUnique();
            });

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.Name);
                entity.Property(p => p.Price).HasPrecision(18, 2);
            });

            // Configure Sale entity
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasIndex(s => s.SaleDate);
                entity.Property(s => s.TotalAmount).HasPrecision(18, 2);

                entity.HasOne(s => s.Member)
                    .WithMany()
                    .HasForeignKey(s => s.MemberId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure SaleItem entity
            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.Property(si => si.UnitPrice).HasPrecision(18, 2);

                entity.HasOne(si => si.Sale)
                    .WithMany(s => s.SaleItems)
                    .HasForeignKey(si => si.SaleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(si => si.Product)
                    .WithMany(p => p.SaleItems)
                    .HasForeignKey(si => si.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
