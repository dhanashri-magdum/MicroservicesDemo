using Microsoft.EntityFrameworkCore;
using PaymentService.Models;

namespace PaymentService.Data;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(
        DbContextOptions<PaymentDbContext> options)
        : base(options)
    {
    }

    public DbSet<ProcessedPayment> ProcessedPayments
        => Set<ProcessedPayment>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProcessedPayment>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.OrderId)
                .IsUnique();

            entity.Property(x => x.MessageId)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasMaxLength(30)
                .IsRequired();
        });
    }
}