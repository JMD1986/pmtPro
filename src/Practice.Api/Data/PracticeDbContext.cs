using Microsoft.EntityFrameworkCore;
using Practice.Api.Entities;

namespace Practice.Api.Data;

public class PracticeDbContext(DbContextOptions<PracticeDbContext> options) : DbContext(options)
{
    public DbSet<Policyholder> Policyholders => Set<Policyholder>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Policyholder>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.PolicyNumber).HasMaxLength(64).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.Note).HasMaxLength(500);
            e.HasOne(x => x.Policyholder)
                .WithMany(p => p.Payments)
                .HasForeignKey(x => x.PolicyholderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
