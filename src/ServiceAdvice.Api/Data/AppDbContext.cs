using Microsoft.EntityFrameworkCore;
using ServiceAdvice.Api.Domain;

namespace ServiceAdvice.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<Engine> Engines => Set<Engine>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Domain.ServiceAdvice> ServiceAdvices => Set<Domain.ServiceAdvice>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dealer>().Property(x => x.Name).HasMaxLength(150);
        modelBuilder.Entity<Engine>().HasIndex(x => x.SerialNumber).IsUnique();
        modelBuilder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<AppUser>().Property(x => x.Role).HasMaxLength(40);
        modelBuilder.Entity<Domain.ServiceAdvice>().Property(x => x.AdviceType).HasMaxLength(30);
        modelBuilder.Entity<Domain.ServiceAdvice>().Property(x => x.Priority).HasMaxLength(20);
        modelBuilder.Entity<Domain.ServiceAdvice>().Property(x => x.Status).HasMaxLength(30);

        modelBuilder.Entity<Domain.ServiceAdvice>()
            .HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Domain.ServiceAdvice>()
            .HasOne(x => x.AssignedTechnician)
            .WithMany()
            .HasForeignKey(x => x.AssignedTechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Domain.ServiceAdvice>()
            .HasOne(x => x.Feedback)
            .WithOne(x => x.ServiceAdvice)
            .HasForeignKey<Feedback>(x => x.ServiceAdviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
